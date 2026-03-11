using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Project.Controllers.Api;
using Project.Data;
using Project.Models;
using Xunit;
using Project.Hubs;
using Microsoft.AspNetCore.SignalR;

public class DonationApiControllerTests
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

    // ✅ เพิ่มตัวนี้
    private IHubContext<DonationHub> GetMockHubContext()
    {
        var mockClients = new Mock<IHubClients>();
        var mockClientProxy = new Mock<IClientProxy>();

        mockClients.Setup(c => c.All).Returns(mockClientProxy.Object);

        var mockHubContext = new Mock<IHubContext<DonationHub>>();
        mockHubContext.Setup(h => h.Clients).Returns(mockClients.Object);

        return mockHubContext.Object;
    }

    [Fact]
    public async Task GetActivities_ShouldReturnOk()
    {
        var context = GetDbContext();

        context.Activities.Add(new ActivityModel
        {
            ActivityId = 1,
            ActivityName = "Test Activity",
            ActivityDetail = "Helping community",
            ActivityLocation = "Bangkok",
            DonationDetail = "Support fund",
            DonationType = "Money"
        });

        await context.SaveChangesAsync();

        var controller = new DonationApiController(
            context,
            GetMockEnv(),
            GetMockHubContext()   // ✅ เพิ่มตรงนี้
        );

        var result = await controller.GetActivities();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetDonationDetail_WhenNotFound_ShouldReturnNotFound()
    {
        var context = GetDbContext();

        var controller = new DonationApiController(
            context,
            GetMockEnv(),
            GetMockHubContext()
        );

        var result = await controller.GetDonationDetail(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetDonationDetail_WhenFound_ShouldReturnOk()
    {
        var context = GetDbContext();

        var donator = new DonatorModel
        {
            DonatorId = 1,
            Name = "John",
            Surname = "Doe",
            Address = "Bangkok",
            Email = "john@test.com",
            Phone = "0999999999",
            TaxId = "1234567890123"
        };

        context.Donators.Add(donator);

        context.Donations.Add(new DonationModel
        {
            DonationId = 1,
            DonatorId = 1,
            DonationAmount = 500,
            TaxCertificate = "ยังไม่ออก"
        });

        await context.SaveChangesAsync();

        var controller = new DonationApiController(
            context,
            GetMockEnv(),
            GetMockHubContext()
        );

        var result = await controller.GetDonationDetail(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteCertificate_WhenNoCertificate_ShouldReturnBadRequest()
    {
        var context = GetDbContext();

        context.Donations.Add(new DonationModel
        {
            DonationId = 1,
            DonatorId = 1,
            DonationAmount = 500,
            TaxCertificate = "ยังไม่ออก"
        });

        await context.SaveChangesAsync();

        var controller = new DonationApiController(
            context,
            GetMockEnv(),
            GetMockHubContext()
        );

        var result = await controller.DeleteCertificate(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}