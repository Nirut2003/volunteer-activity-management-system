using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/activity-info")]
    [Authorize(Roles = "Manager")]
    public class ActivityInfoApiController : ControllerBase
    {
        private readonly IActivityRepository _activityRepo;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ActivityInfoApiController> _logger;

        public ActivityInfoApiController(
            IActivityRepository activityRepo,
            IWebHostEnvironment webHostEnvironment,
            ILogger<ActivityInfoApiController> logger)
        {
            _activityRepo = activityRepo;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: api/activity-info/activities
        [HttpGet("activities")]
        public async Task<IActionResult> GetActivities()
        {
            try
            {
                var activities = await _activityRepo.GetAllAsync(); 

                var response = activities.Select(a => new
                {
                    activityId = a.ActivityId,
                    activityName = a.ActivityName
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting activities");
                return StatusCode(500, "เกิดข้อผิดพลาดในการดึงข้อมูลกิจกรรม");
            }
        }

        // POST: api/activity-info/save
        [HttpPost("save")]
        public async Task<IActionResult> Save(
            [FromForm] int activityId,
            [FromForm] string detail,
            [FromForm] IFormFile? file)
        {
            try
            {
                // ตรวจสอบข้อมูล
                if (activityId <= 0)
                {
                    return BadRequest("กรุณาเลือกกิจกรรม");
                }

                if (string.IsNullOrWhiteSpace(detail))
                {
                    return BadRequest("กรุณากรอกรายละเอียดข้อมูล");
                }

                // จัดการไฟล์
                string filePath = "no-file";    

                if (file != null && file.Length > 0)
                {
                    // ตรวจสอบนามสกุลไฟล์
                    var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png" };
                    var fileExtension = Path.GetExtension(file.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return BadRequest("ไฟล์ไม่ถูกต้อง รองรับเฉพาะ PDF, DOC, DOCX, XLS, XLSX, JPG, PNG");
                    }

                    // ตรวจสอบขนาดไฟล์ (max 10MB)
                    if (file.Length > 10 * 1024 * 1024)
                    {
                        return BadRequest("ขนาดไฟล์เกิน 10 MB");
                    }

                    // สร้างโฟลเดอร์
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "activity-info");
                    Directory.CreateDirectory(uploadsFolder);

                    // สร้างชื่อไฟล์ไม่ซ้ำ
                    var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                    var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

                    // บันทึกไฟล์
                    using (var fileStream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }

                    // เก็บ path
                    filePath = $"/uploads/activity-info/{uniqueFileName}";

                    _logger.LogInformation("File uploaded: {FilePath}", filePath);
                }

                // สร้าง Model
                var activityInfo = new ActivityInfoModel
                {
                    ActivityId = activityId,
                    InfoDetail = detail,
                    InfoFile = filePath
                };

                // บันทึกลงฐานข้อมูล
                await _activityRepo.AddActivityInfoAsync(activityInfo);

                _logger.LogInformation("Activity info added successfully: ActivityId={ActivityId}", activityId);

                return Ok(new
                {
                    success = true,
                    message = "เพิ่มข้อมูลกิจกรรมสำเร็จ",
                    data = new
                    {
                        infoId = activityInfo.InfoId,
                        activityId = activityInfo.ActivityId,
                        detail = activityInfo.InfoDetail,
                        filePath = activityInfo.InfoFile
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving activity info");
                return StatusCode(500, $"เกิดข้อผิดพลาด: {ex.Message}");
            }
        }

        // GET: api/activity-info/by-activity/{activityId}
        [HttpGet("by-activity/{activityId}")]
        public async Task<IActionResult> GetByActivityId(int activityId)
        {
            try
            {
                var activityInfos = await _activityRepo.GetActivityInfosByActivityIdAsync(activityId);

                var response = activityInfos.Select(ai => new
                {
                    infoId = ai.InfoId,
                    activityId = ai.ActivityId,
                    detail = ai.InfoDetail,
                    filePath = ai.InfoFile,
                    activityName = ai.Activity?.ActivityName
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting activity info");
                return StatusCode(500, "เกิดข้อผิดพลาดในการดึงข้อมูล");
            }
        }

        // DELETE: api/activity-info/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var activityInfo = await _activityRepo.GetActivityInfoByIdAsync(id);

                if (activityInfo == null)
                {
                    return NotFound("ไม่พบข้อมูลที่ต้องการลบ");
                }

                // ลบไฟล์ถ้ามี
                if (!string.IsNullOrEmpty(activityInfo.InfoFile) && activityInfo.InfoFile != "no-file")
                {
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, activityInfo.InfoFile.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                await _activityRepo.DeleteActivityInfoAsync(id);

                return Ok(new
                {
                    success = true,
                    message = "ลบข้อมูลสำเร็จ"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting activity info");
                return StatusCode(500, "เกิดข้อผิดพลาดในการลบข้อมูล");
            }
        }
    }
}