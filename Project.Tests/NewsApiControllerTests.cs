using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Project.Controllers;
using Project.Controllers.Api;
using Project.Data;
using Project.Models;
using Xunit;

public class NewsApiControllerTests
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
        var mock = new Mock<IWebHostEnvironment>();
        mock.Setup(e => e.WebRootPath)
            .Returns(Directory.GetCurrentDirectory());

        return mock.Object;
    }

    private IMemoryCache GetMemoryCache()
    {
        return new MemoryCache(new MemoryCacheOptions());
    }

    private NewsApiController GetController(ApplicationDbContext context)
    {
        var cache = GetMemoryCache();

        var newsLogger = new Mock<ILogger<NewsApiController>>();
        var homeLogger = new Mock<ILogger<HomeApiController>>();

        var homeApi = new HomeApiController(
            context,
            homeLogger.Object,
            cache
        );

        return new NewsApiController(
            context,
            GetMockEnv(),
            cache,
            newsLogger.Object,
            homeApi
        );
    }

    [Fact]
    public async Task GetAll_ShouldReturnOk()
    {
        var context = GetDbContext();

        context.News.Add(new NewsModel
        {
            NewsId = 1,
            NewsTitle = "Test",
            NewsContent = "Content",
            NewsDate = DateTime.Now,
            NewsType = "General"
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
    public async Task Create_WhenActivityNotFound_ShouldReturnBadRequest()
    {
        var context = GetDbContext();
        var controller = GetController(context);

        var model = new NewsModel
        {
            NewsTitle = "Test",
            NewsContent = "Content",
            ActivityId = 999
        };

        var result = await controller.Create(model, null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Create_WhenValid_ShouldReturnOk()
    {
        var context = GetDbContext();

        context.Activities.Add(new ActivityModel
        {
            ActivityId = 1,
            ActivityName = "Activity",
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

        var model = new NewsModel
        {
            NewsTitle = "Test",
            NewsContent = "Content",
            ActivityId = 1,
            NewsType = "General",
            NewsDate = DateTime.Now
        };

        var result = await controller.Create(model, null);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Update_WhenNotFound_ShouldReturnNotFound()
    {
        var context = GetDbContext();
        var controller = GetController(context);

        var result = await controller.Update(999, new NewsModel(), null);

        Assert.IsType<NotFoundObjectResult>(result);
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