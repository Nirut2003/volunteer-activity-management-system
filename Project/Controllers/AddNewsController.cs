using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    public class NewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public NewsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var news = _context.News
                .Include(n => n.Activity)
                .Include(n => n.NewsImages)
                .ToList();

            return View(news);
        }

        // GET AddNews
        [HttpGet]
        public IActionResult AddNews(int activityId)
        {
            Console.WriteLine($"=== AddNews GET Called ===");
            Console.WriteLine($"ActivityId: {activityId}");

            var activity = _context.Activities
                .FirstOrDefault(a => a.ActivityId == activityId);

            if (activity == null)
            {
                TempData["ErrorMessage"] = "ไม่พบกิจกรรมที่ต้องการเพิ่มข่าว";
                return RedirectToAction("Index", "Activity");
            }

            var model = new NewsModel
            {
                ActivityId = activityId,
                Activity = activity,
                NewsDate = DateTime.Now
            };

            Console.WriteLine($"Activity found: {activity.ActivityName}");
            return View(model);
        }

        // POST AddNews
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNews(NewsModel model, List<IFormFile> newsImages)
        {
            Console.WriteLine($"=== AddNews POST Called ===");
            Console.WriteLine($"ActivityId: {model.ActivityId}");
            Console.WriteLine($"NewsTitle: {model.NewsTitle}");
            Console.WriteLine($"NewsContent: {model.NewsContent}");
            Console.WriteLine($"NewsDate: {model.NewsDate}");
            Console.WriteLine($"NewsType: {model.NewsType}");
            Console.WriteLine($"Files count: {newsImages?.Count ?? 0}");

            model.Activity = await _context.Activities
                .FirstOrDefaultAsync(a => a.ActivityId == model.ActivityId);

            if (model.Activity == null)
            {
                TempData["ErrorMessage"] = "ไม่พบกิจกรรมที่เกี่ยวข้อง";
                return RedirectToAction("Index", "Activity");
            }

            ModelState.Remove("Activity");
            ModelState.Remove("NewsImages");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("=== ModelState Invalid ===");
                foreach (var error in ModelState)
                {
                    if (error.Value.Errors.Count > 0)
                    {
                        Console.WriteLine($"{error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                    }
                }

                TempData["ErrorMessage"] = "กรุณากรอกข้อมูลให้ครบถ้วน";
                return View(model);
            }

            try
            {
                if (model.NewsDate == default)
                    model.NewsDate = DateTime.Now;

                _context.News.Add(model);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ News saved with ID: {model.NewsId}");

                // Upload Images
                if (newsImages != null && newsImages.Count > 0)
                {
                    var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "activities");

                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                        Console.WriteLine($"Created upload directory: {uploadDir}");
                    }

                    int imageCount = 0;
                    foreach (var file in newsImages)
                    {
                        if (file.Length > 0)
                        {
                            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                            var filePath = Path.Combine(uploadDir, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            _context.NewsImages.Add(new NewsImage
                            {
                                NewsId = model.NewsId,
                                ImageUrl = "/uploads/activities/" + fileName
                            });

                            imageCount++;
                            Console.WriteLine($"✅ Image {imageCount} saved: {fileName}");
                        }
                    }

                    await _context.SaveChangesAsync();
                    Console.WriteLine($"✅ Total {imageCount} images saved to database");
                }
                else
                {
                    Console.WriteLine("ℹ️ No images uploaded");
                }

                TempData["SuccessMessage"] = "เพิ่มข่าวสำเร็จ!";
                Console.WriteLine("=== AddNews POST Completed Successfully ===");

                return RedirectToAction("Index", "Activity");
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❌ Database Exception: {dbEx.Message}");
                Console.WriteLine($"Inner Exception: {dbEx.InnerException?.Message}");
                Console.WriteLine($"Stack: {dbEx.StackTrace}");

                TempData["ErrorMessage"] = $"เกิดข้อผิดพลาดในการบันทึกข้อมูล: {dbEx.InnerException?.Message ?? dbEx.Message}";
                return View(model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");

                TempData["ErrorMessage"] = $"เกิดข้อผิดพลาด: {ex.Message}";
                return View(model);
            }
        }

        public IActionResult ViewNews()
        {
            var list = _context.News.Include(n => n.NewsImages).ToList();
            return View(list);
        }

        // GET: News Detail ← เพิ่ม method นี้
        [HttpGet]
        public IActionResult Detail(int id)
        {
            var news = _context.News
                .Include(n => n.Activity)
                .Include(n => n.NewsImages)
                .FirstOrDefault(n => n.NewsId == id);

            if (news == null)
            {
                TempData["ErrorMessage"] = "ไม่พบข่าวที่ต้องการ";
                return RedirectToAction("Index");
            }

            return View(news);
        }

        // GET: Edit News
        [HttpGet]
        public IActionResult EditNews(int id)
        {
            var news = _context.News
                .Include(n => n.Activity)
                .Include(n => n.NewsImages)
                .FirstOrDefault(n => n.NewsId == id);

            if (news == null)
            {
                TempData["ErrorMessage"] = "ไม่พบข่าวที่ต้องการแก้ไข";
                return RedirectToAction("ViewNews");
            }

            return View(news);
        }

        // POST: Edit News
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNews(NewsModel model, List<IFormFile> newsImages)
        {
            ModelState.Remove("Activity");
            ModelState.Remove("NewsImages");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "กรุณากรอกข้อมูลให้ครบถ้วน";
                model.Activity = await _context.Activities.FindAsync(model.ActivityId);
                return View(model);
            }

            try
            {
                var existingNews = await _context.News.FindAsync(model.NewsId);
                if (existingNews == null)
                {
                    TempData["ErrorMessage"] = "ไม่พบข่าวที่ต้องการแก้ไข";
                    return RedirectToAction("ViewNews");
                }

                existingNews.NewsTitle = model.NewsTitle;
                existingNews.NewsContent = model.NewsContent;
                existingNews.NewsDate = model.NewsDate;
                existingNews.NewsType = model.NewsType;

                // Upload รูปภาพใหม่
                if (newsImages != null && newsImages.Count > 0)
                {
                    var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "activities");

                    if (!Directory.Exists(uploadDir))
                        Directory.CreateDirectory(uploadDir);

                    foreach (var file in newsImages)
                    {
                        if (file.Length > 0)
                        {
                            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                            var filePath = Path.Combine(uploadDir, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            _context.NewsImages.Add(new NewsImage
                            {
                                NewsId = model.NewsId,
                                ImageUrl = "/uploads/activities/" + fileName
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "แก้ไขข่าวสำเร็จ!";
                return RedirectToAction("ViewNews");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"เกิดข้อผิดพลาด: {ex.Message}";
                model.Activity = await _context.Activities.FindAsync(model.ActivityId);
                return View(model);
            }
        }

        // POST: Delete News
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNews(int id)
        {
            try
            {
                var news = await _context.News
                    .Include(n => n.NewsImages)
                    .FirstOrDefaultAsync(n => n.NewsId == id);

                if (news == null)
                {
                    TempData["ErrorMessage"] = "ไม่พบข่าวที่ต้องการลบ";
                    return RedirectToAction("ViewNews");
                }

                // ลบรูปภาพจาก folder
                foreach (var image in news.NewsImages)
                {
                    var imagePath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.News.Remove(news);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "ลบข่าวสำเร็จ!";
                return RedirectToAction("ViewNews");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"เกิดข้อผิดพลาด: {ex.Message}";
                return RedirectToAction("ViewNews");
            }
        }
    }
}