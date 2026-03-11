using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Project.Controllers.Api;
using Project.Interfaces;
using Project.Models;

public class ActivityApiTests
{
    [Fact]
    public async Task Delete_WhenSuccess_ShouldReturnOk()
    {
        // Arrange
        var mockService = new Mock<IActivityService>();
        var mockRepo = new Mock<IStudentRepository>();
        var mockCache = new Mock<IMemoryCache>();
        var mockLogger = new Mock<ILogger<ActivityApiController>>();

        mockService.Setup(s => s.GetByIdAsync(1))
                   .ReturnsAsync(new ActivityModel());

        mockService.Setup(s => s.DeleteAsync(1))
                   .ReturnsAsync(new ServiceResult
                   {
                       Success = true
                   });

        var controller = new ActivityApiController(
            mockService.Object,
            mockRepo.Object,
            mockCache.Object,
            mockLogger.Object
        );

        // Act
        var result = await controller.Delete(1);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }
}
