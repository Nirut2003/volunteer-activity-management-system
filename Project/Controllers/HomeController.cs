//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Project.Data;
//using Project.Models;

//namespace Project.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly ILogger<HomeController> _logger;

//        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
//        {
//            _context = context;
//            _logger = logger;
//        }

//        // หน้าแรก แสดงข่าวล่าสุด 3 ข่าว
//        public async Task<IActionResult> Index()
//        {
//            try
//            {
//                var newsList = await _context.News
//                    .Include(n => n.NewsImages)
//                    .Include(n => n.Activity)
//                    .OrderByDescending(n => n.NewsDate)
//                    .Take(3)
//                    .ToListAsync();

//                return View(newsList);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข่าวหน้าแรก");
//                return View(new List<NewsModel>());
//            }
//        }

//        public IActionResult Privacy()
//        {
//            return View();
//        }

//        // แสดงข่าวทั้งหมด
//        [Route("News/ViewNewsUR")]
//        [Route("Home/ViewNewsUR")]
//        public async Task<IActionResult> ViewNewsUR()
//        {
//            try
//            {
//                var newsList = await _context.News
//                    .Include(n => n.NewsImages)
//                    .Include(n => n.Activity)
//                    .OrderByDescending(n => n.NewsDate)
//                    .ToListAsync();

//                return View(newsList);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข่าวทั้งหมด");
//                return View(new List<NewsModel>());
//            }
//        }

//        // รองรับ URL เก่า
//        public async Task<IActionResult> NewsDetail(int newsId)
//        {
//            return await Detail(newsId);
//        }

//        // รายละเอียดข่าว
//        public async Task<IActionResult> Detail(int id)
//        {
//            try
//            {
//                var news = await _context.News
//                    .Include(n => n.NewsImages)
//                    .Include(n => n.Activity)
//                    .FirstOrDefaultAsync(n => n.NewsId == id);

//                if (news == null)
//                {
//                    _logger.LogWarning($"ไม่พบข่าว ID: {id}");
//                    return NotFound();
//                }

//                return View(news);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"เกิดข้อผิดพลาดในการดึงข่าว ID: {id}");
//                return StatusCode(500);
//            }
//        }

//        // ?? ดูรูปภาพกิจกรรมย้อนหลัง (Public)
//        [HttpGet]
//        public async Task<IActionResult> ViewPastActivity()
//        {
//            try
//            {
//                var activities = await _context.Activities
//                    .Include(a => a.ActivityImages)
//                    .OrderByDescending(a => a.StartDate)
//                    .ToListAsync();

//                return View(activities);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงรูปภาพกิจกรรม");
//                return View(new List<ActivityModel>());
//            }
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Project.Models;

namespace Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // ลบ ApplicationDbContext ออกจาก Constructor
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // หน้าแรก: ส่งหน้า View เปล่าไป (JS จะไปดึง API เอง)
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // หน้าข่าวทั้งหมด: ส่งหน้า View เปล่าไป
        [Route("News/ViewNewsUR")]
        public IActionResult ViewNewsUR()
        {
            return View();
        }

        // รองรับ URL เก่า
        public IActionResult NewsDetail(int newsId)
        {
            return RedirectToAction("Detail", new { id = newsId });
        }

        // รายละเอียดข่าว
        public IActionResult Detail(int id)
        {
            ViewData["NewsId"] = id;
            return View();
        }

        [HttpGet]
        public IActionResult ViewPastActivity()
        {
            return View(new List<ActivityModel>());
        }

        // ✨ เพิ่ม Action นี้
        [HttpGet]
        public IActionResult ViewCertificate()
        {
            // ส่ง Model ว่างไปก่อน เพื่อไม่ให้ Error
            return View(new DonationModel());
        }

    }
}
