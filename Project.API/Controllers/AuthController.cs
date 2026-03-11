using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Project.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Project.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ActivityManagerAuthService _managerAuthService;
        private readonly StudentAuthService _studentAuthService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            ActivityManagerAuthService managerAuthService,
            StudentAuthService studentAuthService,
            IConfiguration configuration,
            ILogger<AuthController> logger)
        {
            _managerAuthService = managerAuthService;
            _studentAuthService = studentAuthService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// เข้าสู่ระบบสำหรับ Manager
        /// POST: api/Auth/manager/login
        /// </summary>
        [HttpPost("manager/login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ManagerLogin([FromBody] LoginRequest request)
        {
            try
            {
                _logger.LogInformation("Manager login attempt for username: {Username}", request.Username);

                var manager = await _managerAuthService.ValidateCredentialsAsync(
                    request.Username,
                    request.Password
                );

                if (manager == null)
                {
                    _logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
                    return Unauthorized(new
                    {
                        success = false,
                        message = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง"
                    });
                }

                var token = GenerateJwtToken(
                    manager.ManagerId.ToString(),
                    manager.ManagerName,
                    "Manager"
                );

                _logger.LogInformation("Manager {ManagerName} logged in successfully", manager.ManagerName);

                return Ok(new
                {
                    success = true,
                    message = "เข้าสู่ระบบสำเร็จ",
                    data = new
                    {
                        token = token,
                        user = new
                        {
                            id = manager.ManagerId,
                            name = manager.ManagerName,
                            username = manager.ManagerUsername,
                            role = "Manager"
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during manager login");
                return StatusCode(500, new
                {
                    success = false,
                    message = "เกิดข้อผิดพลาดในการเข้าสู่ระบบ"
                });
            }
        }

        public StudentAuthService Get_studentAuthService()
        {
            return _studentAuthService;
        }

        /// <summary>
        /// เข้าสู่ระบบสำหรับ Student
        /// POST: api/Auth/student/login
        /// </summary>
        [HttpPost("student/login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> StudentLogin([FromBody] StudentLoginRequest request, StudentAuthService _studentAuthService)
        {
            try
            {
                _logger.LogInformation("Student login attempt for student code: {StudentCode}", request.StudentCode);

                // ✅ เปลี่ยนเป็น ValidateCredentialsAsync
                var student = await _studentAuthService.ValidateCredentialsAsync(
                    request.StudentCode,
                    request.Password
                );

                if (student == null)
                {
                    _logger.LogWarning("Failed login attempt for student code: {StudentCode}", request.StudentCode);
                    return Unauthorized(new
                    {
                        success = false,
                        message = "รหัสนักศึกษาหรือรหัสผ่านไม่ถูกต้อง"
                    });
                }

                var token = GenerateJwtToken(
                    student.StudentId.ToString(),
                    student.StudentName,
                    "Student"
                );

                _logger.LogInformation("Student {StudentName} logged in successfully", student.StudentName);

                return Ok(new
                {
                    success = true,
                    message = "เข้าสู่ระบบสำเร็จ",
                    data = new
                    {
                        token = token,
                        user = new
                        {
                            id = student.StudentId,
                            name = student.StudentName,
                            studentCode = student.StudentCode,
                            role = "Student"
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during student login");
                return StatusCode(500, new
                {
                    success = false,
                    message = "เกิดข้อผิดพลาดในการเข้าสู่ระบบ"
                });
            }
        }

        /// <summary>
        /// ทดสอบว่า Token ยังใช้งานได้หรือไม่
        /// GET: api/Auth/verify
        /// </summary>
        [HttpGet("verify")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult VerifyToken()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userName = User.FindFirst(ClaimTypes.Name)?.Value;
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Token ไม่ถูกต้องหรือหมดอายุ"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Token ยังใช้งานได้",
                    data = new
                    {
                        userId = userId,
                        userName = userName,
                        role = userRole
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying token");
                return Unauthorized(new
                {
                    success = false,
                    message = "Token ไม่ถูกต้อง"
                });
            }
        }

        /// <summary>
        /// สร้าง JWT Token
        /// </summary>
        private string GenerateJwtToken(string userId, string userName, string role)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
            );
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.Parse(_configuration["Jwt:ExpiryInMinutes"] ?? "60")
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    /// <summary>
    /// Request Model สำหรับ Manager Login
    /// </summary>
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// Request Model สำหรับ Student Login
    /// </summary>
    public class StudentLoginRequest
    {
        public string StudentCode { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}