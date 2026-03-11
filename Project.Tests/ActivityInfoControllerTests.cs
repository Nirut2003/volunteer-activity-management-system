using Xunit;
using Moq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Project.Controllers.Api;
using Project.Interfaces;
using Project.Models;
using Microsoft.AspNetCore.Mvc;

public class ActivityInfoControllerTests
{
    [Fact]
    public async Task Delete_WhenFileExists_ShouldDeleteFile()
    {
        // Arrange
        var mockRepo = new Mock<IActivityRepository>();
        var mockEnv = new Mock<IWebHostEnvironment>();
        var mockLogger = new Mock<ILogger<ActivityInfoApiController>>();

        var fakeRoot = Path.GetTempPath();
        mockEnv.Setup(e => e.WebRootPath).Returns(fakeRoot);

        var testFilePath = Path.Combine(fakeRoot, "uploads/test.pdf");
        Directory.CreateDirectory(Path.GetDirectoryName(testFilePath));
        File.WriteAllText(testFilePath, "test file");

        var activityInfo = new ActivityInfoModel
        {
            InfoId = 1,
            InfoFile = "/uploads/test.pdf"
        };

        mockRepo.Setup(r => r.GetActivityInfoByIdAsync(1))
                .ReturnsAsync(activityInfo);

        var controller = new ActivityInfoApiController(
            mockRepo.Object,
            mockEnv.Object,
            mockLogger.Object
        );

        // Act
        var result = await controller.Delete(1);

        // Assert
        Assert.False(File.Exists(testFilePath));
        Assert.IsType<OkObjectResult>(result);
    }
}
