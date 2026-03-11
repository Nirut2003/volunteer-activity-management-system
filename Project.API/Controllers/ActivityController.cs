using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;
using System.Security.Claims;

namespace Project.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Manager")]
    public class ActivityController : ControllerBase
    {
        private readonly IActivityService _service;
        private readonly IStudentRepository _repo;
        private readonly ILogger<ActivityController> _logger;

        public ActivityController(
            IActivityService service,
            IStudentRepository repo,
            ILogger<ActivityController> logger)
        {
            _service = service;
            _repo = repo;
            _logger = logger;
        }

        /// <summary>
        /// ดึงกิจกรรมทั้งหมด
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<ActivityModel>>> GetAll()
        {
            try
            {
                var activities = await _service.GetAllAsync();
                return Ok(new { success = true, data = activities });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all activities");
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาดในการดึงข้อมูล" });
            }
        }

        /// <summary>
        /// ดึงกิจกรรมตาม ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActivityModel>> GetById(int id)
        {
            try
            {
                var activity = await _service.GetByIdAsync(id);
                if (activity == null)
                    return NotFound(new { success = false, message = "ไม่พบกิจกรรม" });

                return Ok(new { success = true, data = activity });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting activity {ActivityId}", id);
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาดในการดึงข้อมูล" });
            }
        }

        /// <summary>
        /// สร้างกิจกรรมใหม่
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ActivityModel>> Create([FromForm] ActivityModel model)
        {
            try
            {
                var managerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(managerIdClaim))
                {
                    return Unauthorized(new { success = false, message = "กรุณาเข้าสู่ระบบใหม่" });
                }

                // ตรวจสอบรูปภาพ
                if (model.UploadedImages == null || !model.UploadedImages.Any())
                {
                    return BadRequest(new { success = false, message = "กรุณาเลือกรูปภาพอย่างน้อย 1 รูป" });
                }

                var result = await _service.CreateAsync(model, int.Parse(managerIdClaim));

                if (!result.Success)
                {
                    return BadRequest(new { success = false, message = result.ErrorMessage });
                }

                // ดึงกิจกรรมที่สร้างใหม่
                var createdActivity = await _service.GetByIdAsync(model.ActivityId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = model.ActivityId },
                    new { success = true, message = "เพิ่มกิจกรรมสำเร็จ", data = createdActivity }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating activity");
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาดในการสร้างกิจกรรม" });
            }
        }

        /// <summary>
        /// แก้ไขกิจกรรม
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActivityModel>> Update(int id, [FromForm] ActivityModel model)
        {
            try
            {
                var result = await _service.UpdateAsync(id, model);

                if (!result.Success)
                {
                    return BadRequest(new { success = false, message = result.ErrorMessage });
                }

                // ดึงกิจกรรมที่แก้ไขแล้ว
                var updatedActivity = await _service.GetByIdAsync(id);

                return Ok(new { success = true, message = "แก้ไขกิจกรรมสำเร็จ", data = updatedActivity });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating activity {ActivityId}", id);
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาดในการแก้ไข" });
            }
        }

        /// <summary>
        /// ลบกิจกรรม
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var activity = await _service.GetByIdAsync(id);
                if (activity == null)
                {
                    return NotFound(new { success = false, message = "ไม่พบกิจกรรมที่ต้องการลบ" });
                }

                var result = await _service.DeleteAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { success = false, message = result.ErrorMessage ?? "ไม่สามารถลบกิจกรรมได้" });
                }

                return Ok(new { success = true, message = "ลบกิจกรรมสำเร็จ" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting activity {ActivityId}", id);
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาดในการลบ" });
            }
        }

        /// <summary>
        /// ตรวจสอบสถานะผู้เข้าร่วมกิจกรรม
        /// </summary>
        [HttpGet("checkstatus")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckStatus([FromQuery] int? activityId)
        {
            try
            {
                var activities = await _repo.GetAllActivitiesAsync();
                var orderedActivities = activities.OrderByDescending(a => a.ActivityId).ToList();

                List<AttendeeModel> attendees = new List<AttendeeModel>();

                if (activityId.HasValue)
                {
                    attendees = await _repo.GetAttendeesByActivityIdAsync(activityId.Value);
                }

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        activities = orderedActivities,
                        selectedActivityId = activityId,
                        attendees = attendees
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking status");
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาดในการตรวจสอบสถานะ" });
            }
        }
    }
}