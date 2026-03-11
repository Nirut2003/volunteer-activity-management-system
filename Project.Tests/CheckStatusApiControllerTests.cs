using Microsoft.AspNetCore.Mvc;
using Moq;
using Project.Controllers.Api;
using Project.Interfaces;
using Project.Models;
using Xunit;

public class CheckStatusApiControllerTests
{
    private Mock<IStudentRepository> GetMockRepo()
    {
        return new Mock<IStudentRepository>();
    }

    [Fact]
    public async Task GetActivities_ShouldReturnOk()
    {
        var mockRepo = GetMockRepo();

        mockRepo.Setup(r => r.GetAllActivitiesAsync())
            .ReturnsAsync(new List<ActivityModel>
            {
                new ActivityModel
                {
                    ActivityId = 1,
                    ActivityName = "Test Activity",
                    StartDate = DateTime.Now
                }
            });

        var controller = new CheckStatusApiController(mockRepo.Object);

        var result = await controller.GetActivities();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetAttendees_WhenInvalidActivityId_ShouldReturnBadRequest()
    {
        var mockRepo = GetMockRepo();
        var controller = new CheckStatusApiController(mockRepo.Object);

        var result = await controller.GetAttendees(0);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetAttendees_WhenValid_ShouldReturnOk()
    {
        var mockRepo = GetMockRepo();

        mockRepo.Setup(r => r.GetAttendeesByActivityIdAsync(1))
            .ReturnsAsync(new List<AttendeeModel>
            {
                new AttendeeModel
                {
                    StudentId = 1,
                    AttendeeStatus = "Approved",
                    AttendeeDate = DateTime.Now,
                    Student = new StudentModel
                    {
                        Name = "John",
                        Surname = "Doe",
                        Username = "john01"
                    }
                }
            });

        var controller = new CheckStatusApiController(mockRepo.Object);

        var result = await controller.GetAttendees(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetStatus_WhenNoActivityId_ShouldReturnOk()
    {
        var mockRepo = GetMockRepo();

        mockRepo.Setup(r => r.GetAllActivitiesAsync())
            .ReturnsAsync(new List<ActivityModel>());

        var controller = new CheckStatusApiController(mockRepo.Object);

        var result = await controller.GetStatus(null);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetStatus_WhenActivityIdProvided_ShouldReturnOk()
    {
        var mockRepo = GetMockRepo();

        mockRepo.Setup(r => r.GetAllActivitiesAsync())
            .ReturnsAsync(new List<ActivityModel>());

        mockRepo.Setup(r => r.GetAttendeesByActivityIdAsync(1))
            .ReturnsAsync(new List<AttendeeModel>());

        var controller = new CheckStatusApiController(mockRepo.Object);

        var result = await controller.GetStatus(1);

        Assert.IsType<OkObjectResult>(result);
    }
}