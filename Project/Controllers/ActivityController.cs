using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;
using System.Security.Claims;

namespace Project.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ActivityController : Controller
    {
        private readonly IActivityService _service;
        private readonly IStudentRepository _repo;

        public ActivityController(IActivityService service, IStudentRepository repo)
        {
            _service = service;
            _repo = repo;
        }

        // GET: Activity/Index - แสดงรายการกิจกรรม
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var activities = await _service.GetAllAsync();
            return View(activities);
        }

        //หน้า ImportStudent
        [HttpGet]
        public IActionResult ImportStudent()
        {
            ViewBag.ManagerName = User.Identity?.Name;
            return View();
        }

        // GET: Activity/AddNewActivity - แสดงฟอร์มเพิ่มกิจกรรม
        [HttpGet]
        public IActionResult AddNewActivity()
        {
            return View(new ActivityModel());
        }

        // POST: Activity/AddNewActivity - บันทึกกิจกรรมใหม่
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNewActivity(ActivityModel model)
        {
            ModelState.Remove("ActivityManager");
            ModelState.Remove("ActivityManagerId");
            ModelState.Remove("UploadedImages");
            ModelState.Remove("ActivityImages");
            ModelState.Remove("Attendees");
            ModelState.Remove("NewsList");
            ModelState.Remove("ActivityDonations");

            if (!ModelState.IsValid)
                return View(model);

            var managerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(managerIdClaim))
            {
                ViewBag.ErrorMessage = "กรุณาเข้าสู่ระบบใหม่";
                return View(model);
            }

            // ตรวจสอบว่ามีการอัปโหลดรูปภาพหรือไม่
            if (model.UploadedImages == null || !model.UploadedImages.Any())
            {
                ViewBag.ErrorMessage = "กรุณาเลือกรูปภาพอย่างน้อย 1 รูป";
                return View(model);
            }

            var result = await _service.CreateAsync(model, int.Parse(managerIdClaim));
            if (!result.Success)
            {
                ViewBag.ErrorMessage = result.ErrorMessage;
                return View(model);
            }

            TempData["SuccessMessage"] = "เพิ่มกิจกรรมสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: Activity/Edit/{id} - แสดงฟอร์มแก้ไขกิจกรรม
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var activity = await _service.GetByIdAsync(id);
            if (activity == null)
                return RedirectToAction(nameof(Index));

            return View(activity);
        }

        // POST: Activity/Edit/{id} - บันทึกการแก้ไขกิจกรรม
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ActivityModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _service.UpdateAsync(id, model);
            if (!result.Success)
            {
                ViewBag.ErrorMessage = result.ErrorMessage;
                return View(model);
            }

            TempData["SuccessMessage"] = "แก้ไขกิจกรรมสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: Activity/CheckStatus - ตรวจสอบผู้สมัครเข้าร่วมกิจกรรม
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CheckStatus(int? activityId)
        {
            var activities = await _repo.GetAllActivitiesAsync();
            ViewBag.Activities = activities.OrderByDescending(a => a.ActivityId).ToList();
            ViewBag.SelectedActivityId = activityId;

            List<AttendeeModel> attendees = new List<AttendeeModel>();

            if (activityId.HasValue)
            {
                attendees = await _repo.GetAttendeesByActivityIdAsync(activityId.Value);
            }

            ViewBag.Attendees = attendees;
            return View();
        }
    }
}