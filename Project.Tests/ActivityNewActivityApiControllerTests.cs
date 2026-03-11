using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Project.Controllers.Api;
using Project.Data;
using Project.Models;
using System.Security.Claims;
using Xunit;

public class ActivityNewActivityApiControllerTests
{
    private ApplicationDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private IWebHostEnvironment GetMockEnv()
    {
        var mockEnv = new Mock<IWebHostEnvironment>();
        mockEnv.Setup(e => e.WebRootPath)
               .Returns(Directory.GetCurrentDirectory());

        return mockEnv.Object;
    }

    private ActivityNewActivityApiController GetController(ApplicationDbContext context)
    {
        var controller = new ActivityNewActivityApiController(context, GetMockEnv());

        // Mock User Claim (Manager Id = 1)
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Manager")
        }, "mock"));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        return controller;
    }

    [Fact]
    public async Task GetAll_ShouldReturnOk()
    {
        var context = GetDbContext();

        context.Activities.Add(new ActivityModel
        {
            ActivityId = 1,
            ActivityName = "Test",
            ActivityDetail = "Detail",
            ActivityLocation = "Bangkok",
            DonationType = "Money",
            DonationDetail = "Support",
            StartDate = DateTime.Now.AddDays(5),
            SubmissionDeadline = DateTime.Now.AddDays(1),
            ActivityManagerId = 1
        });

        await context.SaveChangesAsync();

        var controller = GetController(context);

        var result = await controller.GetAll();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetById_WhenNotFound_ShouldReturnNotFound()
    {
        var context = GetDbContext();
        var controller = GetController(context);

        var result = await controller.GetById(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Create_WhenNoImages_ShouldReturnBadRequest()
    {
        var context = GetDbContext();
        var controller = GetController(context);

        var result = await controller.Create(
            "Test",
            "Detail",
            DateTime.Now.AddDays(5),
            DateTime.Now.AddDays(1),
            "Bangkok",
            "Money",
            "Support",
            null
        );

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Create_WhenValid_ShouldReturnCreated()
    {
        var context = GetDbContext();
        var controller = GetController(context);

        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("test.jpg");
        fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), default))
                .Returns(Task.CompletedTask);

        var result = await controller.Create(
            "Test Activity",
            "Detail",
            DateTime.Now.AddDays(5),
            DateTime.Now.AddDays(1),
            "Bangkok",
            "Money",
            "Support",
            new List<IFormFile> { fileMock.Object }
        );

        Assert.IsType<CreatedAtActionResult>(result);
    }  

    [Fact]
    public async Task Delete_WhenNotFound_ShouldReturnNotFound()
    {
        var context = GetDbContext();
        var controller = GetController(context);

        var result = await controller.Delete(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}