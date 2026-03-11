using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Project.Models;
using Project.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace Project.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ActivityNewActivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ActivityNewActivityController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: ActivityNewActivity/EditActivity/5
        [HttpGet]
        public async Task<IActionResult> EditActivity(int id)
        {
            try
            {
                var activity = await _context.Activities
                    .FirstOrDefaultAsync(a => a.ActivityId == id);

                if (activity == null)
                {
                    TempData["ErrorMessage"] = "ไม่พบกิจกรรมที่ต้องการแก้ไข";
                    return RedirectToAction("Index", "Activity");
                }

                // ดึงรูปภาพของกิจกรรมนี้
                var existingImages = await _context.ActivityImages
                    .Where(i => i.ActivityId == id)
                    .ToListAsync();

                ViewBag.ExistingImages = existingImages;

                return View("~/Views/Activity/EditActivity.cshtml", activity);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"เกิดข้อผิดพลาด: {ex.Message}";
                return RedirectToAction("Index", "Activity");
            }
        }

        // POST: ActivityNewActivity/EditActivity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditActivity(ActivityModel model,
            List<IFormFile> ActivityImages,
            string? DeletedImageIds)
        {
            try
            {
                ModelState.Remove("ActivityManager");
                ModelState.Remove("ActivityManagerId");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors)
                                                   .Select(e => e.ErrorMessage)
                                                   .ToList();
                    ViewBag.ErrorMessage = "กรุณากรอกข้อมูลให้ครบถ้วน: " + string.Join(", ", errors);

                    var images = await _context.ActivityImages
                        .Where(i => i.ActivityId == model.ActivityId)
                        .ToListAsync();
                    ViewBag.ExistingImages = images;

                    return View("~/Views/Activity/EditActivity.cshtmlื", model);
                }

                if (model.SubmissionDeadline >= model.StartDate)
                {
                    ViewBag.ErrorMessage = "วันที่หมดเขตการสมัครต้องอยู่ก่อนวันที่เริ่มกิจกรรม";

                    var images = await _context.ActivityImages
                        .Where(i => i.ActivityId == model.ActivityId)
                        .ToListAsync();
                    ViewBag.ExistingImages = images;

                    return View("~/Views/Activity/EditActivity.cshtml", model);
                }

                var existingActivity = await _context.Activities
                    .FirstOrDefaultAsync(a => a.ActivityId == model.ActivityId);

                if (existingActivity == null)
                {
                    ViewBag.ErrorMessage = "ไม่พบกิจกรรมที่ต้องการแก้ไข";
                    return View("~/Views/Activity/EditActivity.cshtml", model);
                }

                // อัปเดตข้อมูล
                existingActivity.ActivityName = model.ActivityName.Trim();
                existingActivity.ActivityDetail = model.ActivityDetail.Trim();
                existingActivity.StartDate = model.StartDate;
                existingActivity.SubmissionDeadline = model.SubmissionDeadline;
                existingActivity.ActivityLocation = model.ActivityLocation.Trim();
                existingActivity.DonationType = model.DonationType.Trim();
                existingActivity.DonationDetail = model.DonationDetail.Trim();
                 
                _context.Update(existingActivity);

                // ลบรูปภาพที่เลือก
                if (!string.IsNullOrEmpty(DeletedImageIds))
                {
                    var imageIds = DeletedImageIds.Split(',')
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Select(int.Parse)
                        .ToList();

                    foreach (var imgId in imageIds)
                    {
                        var img = await _context.ActivityImages.FindAsync(imgId);
                        if (img != null)
                        {
                            var filePath = Path.Combine(_env.WebRootPath,
                                img.ImageUrl.TrimStart('/'));

                            if (System.IO.File.Exists(filePath))
                                System.IO.File.Delete(filePath);

                            _context.ActivityImages.Remove(img);
                        }
                    }
                }

                // อัปโหลดรูปใหม่
                if (ActivityImages != null && ActivityImages.Count > 0)
                {
                    var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "activities");
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    foreach (var file in ActivityImages)
                    {
                        if (file.Length > 0)
                        {
                            var extension = Path.GetExtension(file.FileName).ToLower();
                            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                            {
                                ViewBag.ErrorMessage = "อนุญาตเฉพาะไฟล์ JPG, JPEG และ PNG";
                                return View("~/Views/Activity/EditActivity.cshtml", model);
                            }

                            var fileName = Guid.NewGuid().ToString() + extension;
                            var filePath = Path.Combine(uploadPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            _context.ActivityImages.Add(new ActivityImage
                            {
                                ActivityId = model.ActivityId,
                                ImageUrl = "/uploads/activities/" + fileName
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "แก้ไขกิจกรรมสำเร็จ!";
                return RedirectToAction("Index", "Activity");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"เกิดข้อผิดพลาด: {ex.Message}";

                var existingImages = await _context.ActivityImages
                    .Where(i => i.ActivityId == model.ActivityId)
                    .ToListAsync();
                ViewBag.ExistingImages = existingImages;

                return View("~/Views/Activity/EditActivity.cshtml", model);
            }
        }
    }
}