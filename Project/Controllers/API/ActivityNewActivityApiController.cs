using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Project.Models;
using Project.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/activities/manage")]
    [Authorize(Roles = "Manager")]
    public class ActivityNewActivityApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ActivityNewActivityApiController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/activities/manage
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var activities = await _context.Activities
                .Include(a => a.ActivityManager)
                .OrderByDescending(a => a.StartDate)
                .ToListAsync();

            return Ok(activities);
        }

        // POST: api/activities/manage
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] string ActivityName,
            [FromForm] string ActivityDetail,
            [FromForm] DateTime StartDate,
            [FromForm] DateTime SubmissionDeadline,
            [FromForm] string ActivityLocation,
            [FromForm] string DonationType,
            [FromForm] string DonationDetail,
            [FromForm] List<IFormFile>? UploadedImages)
        {
            try
            {
                // Validate ข้อมูล
                if (string.IsNullOrWhiteSpace(ActivityName))
                    return BadRequest(new { message = "กรุณากรอกชื่อกิจกรรม" });

                if (string.IsNullOrWhiteSpace(ActivityDetail))
                    return BadRequest(new { message = "กรุณากรอกรายละเอียดกิจกรรม" });

                if (string.IsNullOrWhiteSpace(ActivityLocation))
                    return BadRequest(new { message = "กรุณากรอกสถานที่จัดกิจกรรม" });

                if (string.IsNullOrWhiteSpace(DonationType))
                    return BadRequest(new { message = "กรุณากรอกประเภทการบริจาค" });

                if (string.IsNullOrWhiteSpace(DonationDetail))
                    return BadRequest(new { message = "กรุณากรอกรายละเอียดการบริจาค" });

                // ตรวจสอบวันที่
                if (SubmissionDeadline >= StartDate)
                    return BadRequest(new { message = "วันที่หมดเขตการสมัครต้องอยู่ก่อนวันที่เริ่มกิจกรรม" });

                // ตรวจสอบรูปภาพ
                if (UploadedImages == null || UploadedImages.Count == 0)
                    return BadRequest(new { message = "กรุณาเลือกรูปภาพอย่างน้อย 1 รูป" });

                // ตรวจสอบนามสกุลไฟล์
                foreach (var file in UploadedImages)
                {
                    var ext = Path.GetExtension(file.FileName).ToLower();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                        return BadRequest(new { message = "อนุญาตเฉพาะไฟล์ JPG, JPEG และ PNG" });
                }

                // ดึง ActivityManagerId
                var managerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(managerIdClaim))
                    return Unauthorized(new { message = "ไม่พบข้อมูลผู้จัดการ กรุณาเข้าสู่ระบบใหม่" });

                // สร้างกิจกรรมใหม่
                var activity = new ActivityModel
                {
                    ActivityName = ActivityName.Trim(),
                    ActivityDetail = ActivityDetail.Trim(),
                    StartDate = StartDate,
                    SubmissionDeadline = SubmissionDeadline,
                    ActivityLocation = ActivityLocation.Trim(),
                    DonationType = DonationType.Trim(),
                    DonationDetail = DonationDetail.Trim(),
                    ActivityManagerId = int.Parse(managerIdClaim)
                };

                _context.Activities.Add(activity);
                await _context.SaveChangesAsync();

                // อัปโหลดรูปภาพ
                var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "activities");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                foreach (var file in UploadedImages)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLower();
                    var filePath = Path.Combine(uploadPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    _context.ActivityImages.Add(new ActivityImage
                    {
                        ActivityId = activity.ActivityId,
                        ImageUrl = "/uploads/activities/" + fileName
                    });
                }

                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById),
                    new { id = activity.ActivityId },
                    new { message = "เพิ่มกิจกรรมสำเร็จ", activityId = activity.ActivityId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"เกิดข้อผิดพลาด: {ex.Message}" });
            }
        }

        // GET: api/activities/manage/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var activity = await _context.Activities
                .Include(a => a.ActivityManager)
                .Include(a => a.ActivityImages)
                .FirstOrDefaultAsync(a => a.ActivityId == id);

            if (activity == null)
                return NotFound(new { message = "ไม่พบกิจกรรม" });

            return Ok(activity);
        }

        // PUT: api/activities/manage/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] ActivityModel model,
            [FromForm] List<IFormFile>? ActivityImages,
            [FromForm] string? DeletedImageIds)
        {
            try
            {
                // ลบ Validation ของ ActivityManager
                ModelState.Remove("ActivityManager");
                ModelState.Remove("ActivityManagerId");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบถ้วน", errors });
                }

                // ตรวจสอบวันที่
                if (model.SubmissionDeadline >= model.StartDate)
                    return BadRequest(new { message = "วันที่หมดเขตการสมัครต้องอยู่ก่อนวันที่เริ่มกิจกรรม" });

                var existingActivity = await _context.Activities
                    .FirstOrDefaultAsync(a => a.ActivityId == id);

                if (existingActivity == null)
                    return NotFound(new { message = "ไม่พบกิจกรรมที่ต้องการแก้ไข" });

                // อัปเดตข้อมูล
                existingActivity.ActivityName = model.ActivityName.Trim();
                existingActivity.ActivityDetail = model.ActivityDetail.Trim();
                existingActivity.StartDate = model.StartDate;
                existingActivity.SubmissionDeadline = model.SubmissionDeadline;
                existingActivity.ActivityLocation = model.ActivityLocation.Trim();
                existingActivity.DonationType = model.DonationType.Trim();
                existingActivity.DonationDetail = model.DonationDetail.Trim();

                // ลบรูป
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
                            var filePath = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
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
                        var ext = Path.GetExtension(file.FileName).ToLower();
                        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                            return BadRequest(new { message = "อนุญาตเฉพาะไฟล์ JPG, JPEG และ PNG" });

                        var fileName = Guid.NewGuid() + ext;
                        var filePath = Path.Combine(uploadPath, fileName);

                        using var stream = new FileStream(filePath, FileMode.Create);
                        await file.CopyToAsync(stream);

                        _context.ActivityImages.Add(new ActivityImage
                        {
                            ActivityId = id,
                            ImageUrl = "/uploads/activities/" + fileName
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return Ok(new { message = "แก้ไขกิจกรรมสำเร็จ" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"เกิดข้อผิดพลาด: {ex.Message}" });
            }
        }

        // DELETE: api/activities/manage/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var activity = await _context.Activities
                    .Include(a => a.ActivityImages)
                    .FirstOrDefaultAsync(a => a.ActivityId == id);

                if (activity == null)
                    return NotFound(new { message = "ไม่พบกิจกรรมที่ต้องการลบ" });

                // ลบรูปภาพทั้งหมด
                foreach (var img in activity.ActivityImages)
                {
                    var filePath = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                _context.Activities.Remove(activity);
                await _context.SaveChangesAsync();

                return Ok(new { message = "ลบกิจกรรมสำเร็จ" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"เกิดข้อผิดพลาด: {ex.Message}" });
            }
        }
    }
}