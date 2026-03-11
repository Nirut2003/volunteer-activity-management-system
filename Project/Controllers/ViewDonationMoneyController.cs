using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    public class ViewDonationMoneyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ViewDonationMoneyController> _logger;

        public ViewDonationMoneyController(ApplicationDbContext context, ILogger<ViewDonationMoneyController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /ViewDonationMoney/DonationMoney
        [HttpGet]
        public async Task<IActionResult> DonationMoney(int? activityId)
        {
            return await LoadDonationMoney(activityId);
        }

        // GET: /ViewDonationMoney/DonationItems
        [HttpGet]
        public async Task<IActionResult> DonationItems(int? activityId)
        {
            return await LoadDonationItem(activityId);
        }

        // ตัวโหลดข้อมูลการบริจาคเงิน
        private async Task<IActionResult> LoadDonationMoney(int? activityId)
        {
            var viewModel = new DonationItemViewModel();
            try
            {
                viewModel.Activities = await _context.Activities
                    .OrderByDescending(a => a.StartDate)
                    .ToListAsync();

                viewModel.SelectedActivityId = activityId;

                if (activityId.HasValue)
                {
                    viewModel.Donations = await _context.Donations
                        .Include(d => d.Donator)
                        .Include(d => d.DonationImages)
                        .Include(d => d.Activity)
                        .Where(d => d.ActivityId == activityId &&
                                   (d.DonationItem == "เงิน" || d.DonationAmount.HasValue))
                        .OrderByDescending(d => d.DonationDate)
                        .ToListAsync();
                }

                ViewBag.ManagerName = User.Identity?.Name ?? "ผู้จัดการกิจกรรม";

                return View("~/Views/Activity/ViewDonationMoney.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข้อมูลการบริจาคเงิน");
                ViewBag.ManagerName = "ผู้จัดการกิจกรรม";
                return View("~/Views/Activity/ViewDonationMoney.cshtml", viewModel);
            }
        }

        // ตัวโหลดข้อมูลการบริจาคสิ่งของ
        private async Task<IActionResult> LoadDonationItem(int? activityId)
        {
            var viewModel = new DonationItemViewModel();
            try
            {
                viewModel.Activities = await _context.Activities
                    .OrderByDescending(a => a.StartDate)
                    .ToListAsync();

                viewModel.SelectedActivityId = activityId;

                if (activityId.HasValue)
                {
                    viewModel.Donations = await _context.Donations
                        .Include(d => d.Donator)
                        .Include(d => d.DonationImages)
                        .Include(d => d.Activity)
                        .Where(d => d.ActivityId == activityId &&
                                   !string.IsNullOrEmpty(d.DonationItem) &&
                                   d.DonationItem != "เงิน")
                        .OrderByDescending(d => d.DonationDate)
                        .ToListAsync();
                }

                ViewBag.ManagerName = User.Identity?.Name ?? "ผู้จัดการกิจกรรม";

                return View("~/Views/Activity/ViewDonationItem.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข้อมูลการบริจาคสิ่งของ");
                ViewBag.ManagerName = "ผู้จัดการกิจกรรม";
                return View("~/Views/Activity/ViewDonationItem.cshtml", viewModel);
            }
        }

        // GET: /ViewDonationMoney/ViewDonationImages?donationId=5
        [HttpGet]
        public async Task<IActionResult> ViewDonationImages(int donationId)
        {
            try
            {
                var donation = await _context.Donations
                    .Include(d => d.DonationImages)
                    .Include(d => d.Donator)
                    .FirstOrDefaultAsync(d => d.DonationId == donationId);

                if (donation == null)
                    return NotFound();

                return View("~/Views/Activity/ViewDonationImages.cshtml", donation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"เกิดข้อผิดพลาดในการดึงรูปภาพการบริจาค ID: {donationId}");
                return NotFound();
            }
        }
    }
}
