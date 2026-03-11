using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Project.Data;
using Project.Models;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/news")]
    public class NewsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IMemoryCache _cache;
        private readonly ILogger<NewsApiController> _logger;
        private readonly HomeApiController _homeApi; // สำหรับลบ cache ของ Home
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        // Cache Keys
        private const string CACHE_KEY_ALL_NEWS = "news_all";
        private const string CACHE_KEY_NEWS_PREFIX = "news_";

        public NewsApiController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IMemoryCache cache,
            ILogger<NewsApiController> logger,
            HomeApiController homeApi)
        {
            _context = context;
            _env = env;
            _cache = cache;
            _logger = logger;
            _homeApi = homeApi;
        }

        // GET: api/news
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                // ลองดึงจาก cache ก่อน
                if (_cache.TryGetValue(CACHE_KEY_ALL_NEWS, out object cachedNews))
                {
                    return Ok(cachedNews);
                }

                // ใช้ Semaphore ป้องกัน Cache Stampede
                await _semaphore.WaitAsync();
                try
                {
                    // Double-check pattern
                    if (_cache.TryGetValue(CACHE_KEY_ALL_NEWS, out cachedNews))
                    {
                        return Ok(cachedNews);
                    }

                    var news = await _context.News
                        .Include(n => n.Activity)
                        .Include(n => n.NewsImages)
                        .OrderByDescending(n => n.NewsDate)
                        .ToListAsync();

                    // เก็บลง cache (10 นาที)
                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(10));

                    _cache.Set(CACHE_KEY_ALL_NEWS, news, cacheOptions);

                    return Ok(news);
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAll news");
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการดึงข้อมูล",
                    error = ex.Message
                });
            }
        }

        // GET: api/news/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                string cacheKey = $"{CACHE_KEY_NEWS_PREFIX}{id}";

                // ลองดึงจาก cache
                if (_cache.TryGetValue(cacheKey, out object cachedNews))
                {
                    return Ok(cachedNews);
                }

                var news = await _context.News
                    .Include(n => n.Activity)
                    .Include(n => n.NewsImages)
                    .FirstOrDefaultAsync(n => n.NewsId == id);

                if (news == null)
                    return NotFound(new { message = "ไม่พบข่าว" });

                // เก็บลง cache (15 นาที)
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(15));

                _cache.Set(cacheKey, news, cacheOptions);

                return Ok(news);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetById: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการดึงข้อมูล",
                    error = ex.Message
                });
            }
        }

        // POST: api/news
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] NewsModel model,
            [FromForm] List<IFormFile>? newsImages)
        {
            try
            {
                _logger.LogInformation("Creating new news: {NewsTitle}", model.NewsTitle);

                ModelState.Remove("Activity");
                ModelState.Remove("NewsImages");

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState invalid");
                    return BadRequest(ModelState);
                }

                var activity = await _context.Activities.FindAsync(model.ActivityId);
                if (activity == null)
                    return BadRequest(new { message = "ไม่พบกิจกรรม" });

                model.NewsDate = model.NewsDate == default ? DateTime.Now : model.NewsDate;

                await _semaphore.WaitAsync();
                try
                {
                    _context.News.Add(model);
                    await _context.SaveChangesAsync();

                    // Upload Images
                    if (newsImages != null && newsImages.Count > 0)
                    {
                        var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "activities");
                        if (!Directory.Exists(uploadDir))
                            Directory.CreateDirectory(uploadDir);

                        foreach (var file in newsImages)
                        {
                            if (file.Length == 0) continue;

                            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                            var path = Path.Combine(uploadDir, fileName);

                            using var stream = new FileStream(path, FileMode.Create);
                            await file.CopyToAsync(stream);

                            _context.NewsImages.Add(new NewsImage
                            {
                                NewsId = model.NewsId,
                                ImageUrl = "/uploads/activities/" + fileName
                            });
                        }

                        await _context.SaveChangesAsync();
                    }

                    // ลบ cache ทั้งหมดที่เกี่ยวข้อง
                    _cache.Remove(CACHE_KEY_ALL_NEWS);
                    _homeApi.InvalidateNewsCache(); // ลบ cache ของ Home ด้วย

                    _logger.LogInformation("News created successfully: {NewsId}", model.NewsId);

                    return Ok(new
                    {
                        message = "เพิ่มข่าวสำเร็จ",
                        newsId = model.NewsId
                    });
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating news: {NewsTitle}", model?.NewsTitle);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการบันทึกข้อมูล",
                    error = ex.Message
                });
            }
        }

        // PUT: api/news/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] NewsModel model,
            [FromForm] List<IFormFile>? newsImages)
        {
            try
            {
                var news = await _context.News
                    .Include(n => n.NewsImages)
                    .FirstOrDefaultAsync(n => n.NewsId == id);

                if (news == null)
                    return NotFound(new { message = "ไม่พบข่าว" });

                await _semaphore.WaitAsync();
                try
                {
                    news.NewsTitle = model.NewsTitle;
                    news.NewsContent = model.NewsContent;
                    news.NewsDate = model.NewsDate;
                    news.NewsType = model.NewsType;

                    // Upload Images
                    if (newsImages != null && newsImages.Count > 0)
                    {
                        var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "activities");
                        if (!Directory.Exists(uploadDir))
                            Directory.CreateDirectory(uploadDir);

                        foreach (var file in newsImages)
                        {
                            if (file.Length == 0) continue;

                            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                            var path = Path.Combine(uploadDir, fileName);

                            using var stream = new FileStream(path, FileMode.Create);
                            await file.CopyToAsync(stream);

                            _context.NewsImages.Add(new NewsImage
                            {
                                NewsId = news.NewsId,
                                ImageUrl = "/uploads/activities/" + fileName
                            });
                        }
                    }

                    await _context.SaveChangesAsync();

                    // ลบ cache
                    _cache.Remove($"{CACHE_KEY_NEWS_PREFIX}{id}");
                    _cache.Remove(CACHE_KEY_ALL_NEWS);
                    _homeApi.InvalidateNewsCache(id);

                    return Ok(new { message = "แก้ไขข่าวสำเร็จ" });
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating news: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการแก้ไขข้อมูล",
                    error = ex.Message
                });
            }
        }

        // DELETE: api/news/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var news = await _context.News
                    .Include(n => n.NewsImages)
                    .FirstOrDefaultAsync(n => n.NewsId == id);

                if (news == null)
                    return NotFound(new { message = "ไม่พบข่าว" });

                await _semaphore.WaitAsync();
                try
                {
                    // ลบรูป
                    foreach (var img in news.NewsImages)
                    {
                        var path = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(path))
                            System.IO.File.Delete(path);
                    }

                    _context.News.Remove(news);
                    await _context.SaveChangesAsync();

                    // ลบ cache
                    _cache.Remove($"{CACHE_KEY_NEWS_PREFIX}{id}");
                    _cache.Remove(CACHE_KEY_ALL_NEWS);
                    _homeApi.InvalidateNewsCache(id);

                    return Ok(new { message = "ลบข่าวสำเร็จ" });
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting news: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการลบข้อมูล",
                    error = ex.Message
                });
            }
        }
    }
}