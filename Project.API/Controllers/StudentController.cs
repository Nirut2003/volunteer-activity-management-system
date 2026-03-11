using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;

namespace Project.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repo;
        private readonly ILogger<StudentController> _logger;

        public StudentController(
            IStudentRepository repo,
            ILogger<StudentController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        /// <summary>
        /// ดึงข้อมูลนักศึกษาทั้งหมด
        /// GET: api/Student
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var students = await _repo.GetAllStudentsAsync();
                return Ok(new { success = true, data = students });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all students");
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาด" });
            }
        }

        /// <summary>
        /// ดึงข้อมูลนักศึกษาตาม ID
        /// GET: api/Student/{id}
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var student = await _repo.GetStudentByIdAsync(id);
                if (student == null)
                {
                    return NotFound(new { success = false, message = "ไม่พบข้อมูลนักศึกษา" });
                }

                return Ok(new { success = true, data = student });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting student {StudentId}", id);
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาด" });
            }
        }

        /// <summary>
        /// สมัครเข้าร่วมกิจกรรม
        /// POST: api/Student/register-activity
        /// </summary>
        [HttpPost("register-activity")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> RegisterActivity([FromBody] RegisterActivityRequest request)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "กรุณาเข้าสู่ระบบ" });
                }

                // เรียก method สมัครกิจกรรม
                var result = await _repo.RegisterActivityAsync(int.Parse(userId), request.ActivityId);

                if (result)
                {
                    return Ok(new { success = true, message = "สมัครเข้าร่วมกิจกรรมสำเร็จ" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "ไม่สามารถสมัครได้" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering activity");
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาด" });
            }
        }
    }

    public class RegisterActivityRequest
    {
        public int ActivityId { get; set; }
    }
}