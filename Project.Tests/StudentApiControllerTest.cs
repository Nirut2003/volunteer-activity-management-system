using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.SignalR;
using Moq;
using Project.Controllers;
using Project.Interfaces;
using Project.Models;
using Project.Hubs;
using Xunit;

public class StudentApiControllerTest
{
    private IHubContext<NotificationHub> GetMockHubContext()
    {
        var mockClients = new Mock<IHubClients>();
        var mockClientProxy = new Mock<IClientProxy>();

        mockClients.Setup(c => c.All).Returns(mockClientProxy.Object);

        var mockHubContext = new Mock<IHubContext<NotificationHub>>();
        mockHubContext.Setup(h => h.Clients).Returns(mockClients.Object);

        return mockHubContext.Object;
    }

    [Fact]
    public async Task Login_WhenSuccess_ShouldReturnOk()
    {
        // Arrange
        var mockAuth = new Mock<IStudentAuthService>();
        var mockRepo = new Mock<IStudentRepository>();
        var mockActivityRepo = new Mock<IActivityRepository>();
        var mockEnv = new Mock<IWebHostEnvironment>();

        mockEnv.Setup(e => e.EnvironmentName)
               .Returns(Environments.Development);

        mockAuth.Setup(a => a.LoginAsync(It.IsAny<StudentModel>()))
                .ReturnsAsync((true, "John Doe"));

        var controller = new StudentApiController(
            mockAuth.Object,
            mockRepo.Object,
            mockActivityRepo.Object,
            mockEnv.Object,
            GetMockHubContext()   // ✅ เพิ่มตรงนี้
        );

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        var model = new StudentModel
        {
            Username = "test",
            Password = "1234"
        };

        // Act
        var result = await controller.Login(model);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }
}