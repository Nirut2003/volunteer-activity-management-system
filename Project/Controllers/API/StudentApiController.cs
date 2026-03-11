using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Project.Hubs;
using Project.Interfaces;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    [ApiController]
    [Route("api/Student")]
    public class StudentApiController : ControllerBase
    {
        private readonly IStudentAuthService _authService;
        private readonly IStudentRepository _repo;
        private readonly IActivityRepository _activityRepo;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<NotificationHub> _hubContext;

        public StudentApiController(
        IStudentAuthService authService,
        IStudentRepository repo,
        IActivityRepository activityRepo,
        IWebHostEnvironment env,
        IHubContext<NotificationHub> hubContext)
        {
            _authService = authService;
            _repo = repo;
            _activityRepo = activityRepo;
            _env = env;
            _hubContext = hubContext;
        }

        // 1. Login นักศึกษา - สร้าง Cookie
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] StudentModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "รูปแบบข้อมูลไม่ถูกต้อง" });
            }

            var result = await _authService.LoginAsync(model);

            if (!result.success)
            {
                return Unauthorized(new { message = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง" });
            }

            //Cookie 
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = _env.IsProduction(),
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddHours(8)
            };

            Response.Cookies.Append("Username", model.Username, cookieOptions);
            Response.Cookies.Append("FullName", result.fullName, cookieOptions);

            return Ok(new
            {
                message = "เข้าสู่ระบบสำเร็จ",
                username = model.Username,
                fullName = result.fullName
            });
        }

        // 2. Logout Cookie
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("Username");
            Response.Cookies.Delete("FullName");

            return Ok(new { message = "ออกจากระบบเรียบร้อยแล้ว" });
        }

        // 3. ดึงรายชื่อกิจกรรมทั้งหมด
        [HttpGet("activities")]
        public async Task<IActionResult> GetActivities()
        {
            try
            {
                var activities = await _repo.GetAllActivitiesAsync();

                var result = activities
                    .OrderByDescending(a => a.StartDate)
                    .Select(a => new {
                        a.ActivityId,
                        a.ActivityName
                    })
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการดึงข้อมูลกิจกรรม" });
            }
        }

        // 4. ดึงรายละเอียดกิจกรรม (Detail + Images + Status)
        [HttpGet("activities/{activityId}")]
        public async Task<IActionResult> GetActivityDetail(int activityId)
        {
            try
            {
                var activity = await _repo.GetActivityByIdAsync(activityId);
                if (activity == null)
                {
                    return NotFound(new { message = "ไม่พบกิจกรรมที่ต้องการ" });
                }

                var images = await _repo.GetActivityImagesAsync(activityId);

                //Username Cookie
                var username = Request.Cookies["Username"];
                bool isRegistered = false;

                if (!string.IsNullOrEmpty(username))
                {
                    isRegistered = await _repo.IsStudentRegisteredAsync(username, activityId);
                }

                return Ok(new
                {
                    activity,
                    images,
                    isRegistered
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Server Error",
                    errorDetail = ex.ToString(),
                    innerError = ex.InnerException?.Message
                });
            }
        }

        // 5. ลงทะเบียนเข้าร่วมกิจกรรม
        [HttpPost("register")]
        public async Task<IActionResult> RegisterActivity([FromBody] RegisterActivityRequest request)
        {
            //อ่าน Username Cookie
            var username = Request.Cookies["Username"];

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized(new { message = "กรุณาเข้าสู่ระบบใหม่อีกครั้ง" });
            }

            try
            {
                // ตรวจสอบว่าเคยลงทะเบียนไปหรือยัง
                if (await _repo.IsStudentRegisteredAsync(username, request.ActivityId))
                {
                    return Conflict(new { message = "คุณได้เข้าร่วมกิจกรรมนี้แล้ว" });
                }

                // บันทึกการลงทะเบียน
                var success = await _repo.RegisterStudentAsync(username, request.ActivityId);

                if (!success)
                {
                    return StatusCode(500, new { message = "ไม่สามารถบันทึกการลงทะเบียนได้" });

                }
                // 🔥 ยิง SignalR บอกว่ามีคนสมัครใหม่
                await _hubContext.Clients.All.SendAsync(
                    "AttendeeUpdated",
                    request.ActivityId
                );

                return Ok(new { message = "เข้าร่วมกิจกรรมเรียบร้อยแล้ว" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดภายในระบบ" });
            }
        }

        [HttpGet("activity-info/{activityId}")]
        public async Task<IActionResult> GetActivityInfo(int activityId)
        {
            try
            {
                var activityInfos = await _activityRepo.GetActivityInfosByActivityIdAsync(activityId);

                var response = activityInfos.Select(ai => new
                {
                    infoId = ai.InfoId,
                    activityId = ai.ActivityId,
                    detail = ai.InfoDetail,
                    filePath = ai.InfoFile
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการดึงข้อมูล" });
            }
        }
    }

    // DTO สำหรับรับข้อมูลลงทะเบียน
    public class RegisterActivityRequest
    {
        public int ActivityId { get; set; }
    }
}