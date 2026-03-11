using Microsoft.AspNetCore.Mvc;
using Project.Models;
using Project.Services;
using Project.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/activity-manager/auth")]
    public class ActivityManagerAuthApiController : ControllerBase
    {
        private readonly IActivityManagerAuthService _authService;

        public ActivityManagerAuthApiController(IActivityManagerAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/activity-manager/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] ActivityManagerModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new
                {
                    message = "ข้อมูลไม่ถูกต้อง",
                    errors
                });
            }

            var success = await _authService.LoginAsync(HttpContext, model);

            if (!success)   
            {
                return Unauthorized(new
                {
                    message = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง"
                });
            }

            return Ok(new
            {
                message = "เข้าสู่ระบบผู้จัดการกิจกรรมสำเร็จ"
            });
        }

        //Cookie
        // POST: api/activity-manager/auth/logout
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return Ok(new
            {
                message = "ออกจากระบบเรียบร้อยแล้ว"
            });
        }
    }
}
    