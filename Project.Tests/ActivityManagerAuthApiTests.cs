using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Project.Controllers.Api;
using Project.Interfaces;
using Project.Models;
using Xunit;

namespace Project.Tests
{
    public class ActivityManagerAuthApiTests
    {
        [Fact]
        public async Task Login_WhenSuccess_ShouldReturnOk()
        {
            var mockService = new Mock<IActivityManagerAuthService>();

            mockService
                .Setup(s => s.LoginAsync(
                    It.IsAny<HttpContext>(),
                    It.IsAny<ActivityManagerModel>()))
                .ReturnsAsync(true);

            var controller = new ActivityManagerAuthApiController(mockService.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var model = new ActivityManagerModel
            {
                Username = "admin",
                Password = "1234"
            };

            var result = await controller.Login(model);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Login_WhenFail_ShouldReturnUnauthorized()
        {
            var mockService = new Mock<IActivityManagerAuthService>();

            mockService
                .Setup(s => s.LoginAsync(
                    It.IsAny<HttpContext>(),
                    It.IsAny<ActivityManagerModel>()))
                .ReturnsAsync(false);

            var controller = new ActivityManagerAuthApiController(mockService.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var model = new ActivityManagerModel
            {
                Username = "wrong",
                Password = "wrong"
            };

            var result = await controller.Login(model);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Login_WhenModelInvalid_ShouldReturnBadRequest()
        {
            var mockService = new Mock<IActivityManagerAuthService>();

            var controller = new ActivityManagerAuthApiController(mockService.Object);

            controller.ModelState.AddModelError("Username", "Required");

            var result = await controller.Login(new ActivityManagerModel());

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Logout_ShouldReturnOk()
        {
            var mockService = new Mock<IActivityManagerAuthService>();

            var controller = new ActivityManagerAuthApiController(mockService.Object);

            var httpContext = new DefaultHttpContext();

            // 🔥 เพิ่มส่วนนี้
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie();

            httpContext.RequestServices = services.BuildServiceProvider();

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            var result = await controller.Logout();

            Assert.IsType<OkObjectResult>(result);
        }
    }
}
