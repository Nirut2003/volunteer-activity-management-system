using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Project.Data;

namespace Project.Controllers
{
    [ApiController]
    [Route("api/home")]
    public class HomeApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeApiController> _logger;
        private readonly IMemoryCache _cache;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        // Cache Keys
        private const string CACHE_KEY_LATEST_NEWS = "home_latest_news";
        private const string CACHE_KEY_ALL_NEWS = "home_all_news";
        private const string CACHE_KEY_NEWS_PREFIX = "home_news_";
        private const string CACHE_KEY_PAST_ACTIVITIES = "home_past_activities";

        public HomeApiController(ApplicationDbContext context,
            ILogger<HomeApiController> logger,
            IMemoryCache cache)
        {
            _context = context;
            _logger = logger;
            _cache = cache;
        }

        // GET: api/home 
        [HttpGet]
        public async Task<IActionResult> GetLatestNews()
        {
            try
            {
                // ลองดึงจาก cache ก่อน
                if (_cache.TryGetValue(CACHE_KEY_LATEST_NEWS, out object cachedNews))
                {
                    return Ok(cachedNews);
                }

                // ใช้ Semaphore ป้องกัน Cache Stampede
                await _semaphore.WaitAsync();
                try
                {
                    // Double-check pattern
                    if (_cache.TryGetValue(CACHE_KEY_LATEST_NEWS, out cachedNews))
                    {
                        return Ok(cachedNews);
                    }

                    var newsList = await _context.News
                        .Include(n => n.NewsImages)
                        .Include(n => n.Activity)
                        .OrderByDescending(n => n.NewsDate)
                        .Take(3)
                        .ToListAsync();

                    var result = newsList.Select(n => new
                    {
                        n.NewsId,
                        n.NewsTitle,
                        n.NewsContent,
                        n.NewsDate,
                        n.NewsType,
                        NewsImages = n.NewsImages.Select(img => new
                        {
                            ImageId = img.NewsImageId,
                            img.ImageUrl
                        }).ToList(),
                        ActivityName = (string?)(n.Activity != null ? n.Activity.ActivityName : null)
                    }).ToList();

                    // เก็บลง cache 
                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(5)); //(5 นาที)

                    _cache.Set(CACHE_KEY_LATEST_NEWS, result, cacheOptions);

                    return Ok(result);
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข่าวหน้าแรก");
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดภายในระบบ",
                    error = ex.Message
                });
            }
        }

        // GET: api/home/news - ข่าวทั้งหมด
        [HttpGet("news")]
        public async Task<IActionResult> GetAllNews()
        {
            try
            {
                if (_cache.TryGetValue(CACHE_KEY_ALL_NEWS, out object cachedNews))
                {
                    return Ok(cachedNews);
                }

                await _semaphore.WaitAsync();
                try
                {
                    if (_cache.TryGetValue(CACHE_KEY_ALL_NEWS, out cachedNews))
                    {
                        return Ok(cachedNews);
                    }

                    var newsList = await _context.News
                        .Include(n => n.NewsImages)
                        .Include(n => n.Activity)
                        .OrderByDescending(n => n.NewsDate)
                        .ToListAsync();

                    var result = newsList.Select(n => new
                    {
                        n.NewsId,
                        n.NewsTitle,
                        n.NewsContent,
                        n.NewsDate,
                        n.NewsType,
                        NewsImages = n.NewsImages.Select(img => new
                        {
                            ImageId = img.NewsImageId,
                            img.ImageUrl
                        }).ToList(),
                        ActivityName = (string?)(n.Activity != null ? n.Activity.ActivityName : null)
                    }).ToList();

                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(10));

                    _cache.Set(CACHE_KEY_ALL_NEWS, result, cacheOptions);

                    return Ok(result);
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข่าวทั้งหมด");
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดภายในระบบ",
                    error = ex.Message
                });
            }
        }

        // GET: api/home/news/{id} - รายละเอียดข่าว
        [HttpGet("news/{id}")]
        public async Task<IActionResult> GetNewsDetail(int id)
        {
            try
            {
                string cacheKey = $"{CACHE_KEY_NEWS_PREFIX}{id}";

                if (_cache.TryGetValue(cacheKey, out object cachedNews))
                {
                    return Ok(cachedNews);
                }

                var news = await _context.News
                    .Include(n => n.NewsImages)
                    .Include(n => n.Activity)
                    .FirstOrDefaultAsync(n => n.NewsId == id);

                if (news == null)
                    return NotFound(new { message = "ไม่พบข่าวที่ต้องการ" });

                var result = new
                {
                    news.NewsId,
                    news.NewsTitle,
                    news.NewsContent,
                    news.NewsDate,
                    news.NewsType,
                    NewsImages = news.NewsImages.Select(img => new
                    {
                        ImageId = img.NewsImageId,
                        img.ImageUrl
                    }).ToList(),
                    ActivityName = (string?)(news.Activity != null ? news.Activity.ActivityName : null)
                };

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(15));

                _cache.Set(cacheKey, result, cacheOptions);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข่าว ID: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดภายในระบบ",
                    error = ex.Message
                });
            }
        }

        // GET: api/home/past-activities - กิจกรรมย้อนหลัง
        [HttpGet("past-activities")]
        public async Task<IActionResult> GetPastActivities()
        {
            try
            {
                if (_cache.TryGetValue(CACHE_KEY_PAST_ACTIVITIES, out object cachedActivities))
                {
                    return Ok(cachedActivities);
                }

                await _semaphore.WaitAsync();
                try
                {
                    if (_cache.TryGetValue(CACHE_KEY_PAST_ACTIVITIES, out cachedActivities))
                    {
                        return Ok(cachedActivities);
                    }

                    var activities = await _context.Activities
                        .Include(a => a.ActivityImages)
                        .OrderByDescending(a => a.StartDate)
                        .ToListAsync();

                    var result = activities.Select(a => new
                    {
                        a.ActivityId,
                        a.ActivityName,
                        a.ActivityDetail,
                        a.StartDate,
                        a.ActivityLocation,
                        ActivityImages = a.ActivityImages.Select(img => new
                        {
                            ImageId = img.Id,
                            img.ImageUrl
                        }).ToList()
                    }).ToList();

                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(10));

                    _cache.Set(CACHE_KEY_PAST_ACTIVITIES, result, cacheOptions);

                    return Ok(result);
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงกิจกรรมย้อนหลัง");
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดภายในระบบ",
                    error = ex.Message
                });
            }
        }

        // Helper method: ลบ cache เมื่อมีการอัพเดทข้อมูล
        public void InvalidateNewsCache()
        {
            _cache.Remove(CACHE_KEY_LATEST_NEWS);
            _cache.Remove(CACHE_KEY_ALL_NEWS);
        }

        public void InvalidateNewsCache(int newsId)
        {
            _cache.Remove($"{CACHE_KEY_NEWS_PREFIX}{newsId}");
            InvalidateNewsCache();
        }

        public void InvalidateActivitiesCache()
        {
            _cache.Remove(CACHE_KEY_PAST_ACTIVITIES);
        }
    }
}