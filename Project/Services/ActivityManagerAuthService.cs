using Project.Interfaces;
using Project.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Project.Services
{
    public class ActivityManagerAuthService : IActivityManagerAuthService

    {
        private readonly IActivityManagerRepository _repo;
        private readonly ILogger<ActivityManagerAuthService> _logger;

        public ActivityManagerAuthService(
            IActivityManagerRepository repo,
            ILogger<ActivityManagerAuthService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<bool> LoginAsync(
            HttpContext httpContext,
            ActivityManagerModel model)
        {
            _logger.LogInformation("Service: Manager Login {Username}", model.Username);

            var manager = await _repo.GetByUsernameAsync(model.Username);

            if (manager == null)
            {
                _logger.LogWarning("Service: ไม่พบ Username {Username}", model.Username);
                return false;
            }

            if (manager.Password != model.Password)
            {
                _logger.LogWarning("Service: Password ผิด {Username}", model.Username);
                return false;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, manager.ActivityManagerId.ToString()),
                new Claim(ClaimTypes.Name, manager.Username),
                new Claim(ClaimTypes.Role, "Manager"),
            };

            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                });

            _logger.LogInformation("Service: Login สำเร็จ {Username}", model.Username);
            return true;
        }
    }
}
