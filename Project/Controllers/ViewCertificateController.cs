using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    public class ViewCertificateController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ViewCertificateController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ViewCertificate/Index
        public async Task<IActionResult> Index(int? activityId)
        {
            var viewModel = new DonationItemViewModel();

            // ดึงข้อมูลกิจกรรมทั้งหมด
            viewModel.Activities = await _context.Activities
                .OrderByDescending(a => a.ActivityId)
                .ToListAsync();

            // ถ้ามี activityId ให้ดึงข้อมูลการบริจาคของกิจกรรมนั้น
            if (activityId.HasValue)
            {
                viewModel.SelectedActivityId = activityId.Value;
                viewModel.Donations = await _context.Donations
                    .Include(d => d.Donator)
                    .Include(d => d.Activity)
                    .Include(d => d.DonationImages)
                    .Where(d => d.ActivityId == activityId.Value)
                    .OrderByDescending(d => d.DonationDate)
                    .ToListAsync();
            }
            else if (viewModel.Activities.Any())
            {
                var firstActivityId = viewModel.Activities.First().ActivityId;
                viewModel.SelectedActivityId = firstActivityId;
                viewModel.Donations = await _context.Donations
                    .Include(d => d.Donator)
                    .Include(d => d.Activity)
                    .Include(d => d.DonationImages)
                    .Where(d => d.ActivityId == firstActivityId)
                    .OrderByDescending(d => d.DonationDate)
                    .ToListAsync();
            }

            ViewBag.ManagerName = HttpContext.Session.GetString("ManagerName");

            return View("~/Views/ViewDonationMoney/DonationMoney.cshtml", viewModel);
        }
    }
}