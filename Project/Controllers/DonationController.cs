using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DonationController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult DonationMoney()
        {
            var viewModel = new DonationViewModel
            {
                Donation = new DonationModel(),
                Donator = new DonatorModel(),
                ActivityList = GetActivityList()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DonationMoney(DonationViewModel viewModel, List<IFormFile> ProofOfTransfer)
        {
            Console.WriteLine("=== DonationMoney POST Called ===");
            Console.WriteLine($"Donator Name: {viewModel.Donator?.Name}");
            Console.WriteLine($"Donation Amount: {viewModel.Donation?.DonationAmount}");
            Console.WriteLine($"Files count: {ProofOfTransfer?.Count ?? 0}");

            // ลบ validation errors ที่ไม่จำเป็น
            ModelState.Remove("Donation.DonationItem");
            ModelState.Remove("Donation.ProofOfTransfer");
            ModelState.Remove("Donation.TaxCertificate");
            ModelState.Remove("Donation.Activity");
            ModelState.Remove("Donation.Donator");
            ModelState.Remove("Donation.DonationImages");
            ModelState.Remove("ProofOfTransfer");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("=== ModelState Invalid ===");
                foreach (var error in ModelState)
                {
                    if (error.Value.Errors.Count > 0)
                    {
                        Console.WriteLine($"{error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                    }
                }

                viewModel.ActivityList = GetActivityList();
                TempData["ErrorMessage"] = "กรุณากรอกข้อมูลให้ครบถ้วน";
                return View(viewModel);
            }

            try
            {
                // กำหนดค่า default สำหรับ field ที่เป็น nullable
                viewModel.Donation.DonationItem = "เงิน";
                viewModel.Donation.ProofOfTransfer = ProofOfTransfer?.Count > 0 ? "มีหลักฐานการโอน" : "ไม่มีหลักฐาน";
                viewModel.Donation.TaxCertificate = "ยังไม่ออก";
                viewModel.Donation.DonationDate = DateTime.Now;

                // บันทึก Donator ก่อน
                _context.Donators.Add(viewModel.Donator);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Donator saved with ID: {viewModel.Donator.DonatorId}");

                // ตั้งค่า Donation
                viewModel.Donation.DonatorId = viewModel.Donator.DonatorId;

                if (viewModel.ActivityId.HasValue)
                    viewModel.Donation.ActivityId = viewModel.ActivityId;

                // บันทึก Donation
                _context.Donations.Add(viewModel.Donation);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Donation saved with ID: {viewModel.Donation.DonationId}");

                // อัปโหลดรูปสลิป (ถ้ามี)
                if (ProofOfTransfer != null && ProofOfTransfer.Any())
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "slips");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                        Console.WriteLine($"Created directory: {uploadsFolder}");
                    }

                    int imageCount = 0;
                    foreach (var file in ProofOfTransfer)
                    {
                        if (file != null && file.Length > 0)
                        {
                            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                            if (!allowedExtensions.Contains(extension))
                            {
                                Console.WriteLine($"Skipped file with invalid extension: {file.FileName}");
                                continue;
                            }

                            string uniqueFileName = $"slip_{viewModel.Donation.DonationId}_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString().Substring(0, 8)}{extension}";
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }

                            var donationImage = new DonationImageModel
                            {
                                DonationId = viewModel.Donation.DonationId,
                                ImageUrl = $"/uploads/slips/{uniqueFileName}"
                            };

                            _context.DonationImages.Add(donationImage);
                            imageCount++;

                            Console.WriteLine($"Image {imageCount} prepared: {uniqueFileName}");
                        }
                    }

                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Total {imageCount} images saved to database");
                }
                else
                {
                    Console.WriteLine("No images uploaded");
                }

                TempData["SuccessMessage"] = "บริจาคสำเร็จ! ขอบคุณสำหรับความกรุณาของท่าน";
                Console.WriteLine("=== Donation completed successfully ===");

                return RedirectToAction("DonationSuccess");
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❌ Database Exception: {dbEx.Message}");
                Console.WriteLine($"Inner Exception: {dbEx.InnerException?.Message}");

                TempData["ErrorMessage"] = $"เกิดข้อผิดพลาดในการบันทึกข้อมูล: {dbEx.InnerException?.Message ?? dbEx.Message}";
                viewModel.ActivityList = GetActivityList();
                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");

                TempData["ErrorMessage"] = $"เกิดข้อผิดพลาด: {ex.Message}";
                viewModel.ActivityList = GetActivityList();
                return View(viewModel);
            }
        }

        public IActionResult DonationSuccess()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"] ?? "ขอบคุณสำหรับความกรุณาของท่าน";
            return View();
        }

        // GET: Donation/UploadDonationCertificate
        [HttpGet]
        public async Task<IActionResult> UploadDonationCertificate(int donationId)
        {
            var donation = await _context.Donations
                .Include(d => d.Donator)
                .Include(d => d.Activity)
                .FirstOrDefaultAsync(d => d.DonationId == donationId);

            if (donation == null)
            {
                return NotFound();
            }

            ViewBag.ManagerName = HttpContext.Session.GetString("ManagerName");

            // ระบุ path ของ View ที่ต้องการใช้
            return View("~/Views/Activity/UploadCertificate.cshtml", donation);
        }

        // GET: Donation/ViewCertificate
        [HttpGet]
        public async Task<IActionResult> ViewCertificate(int donationId)
        {
            var donation = await _context.Donations
                .Include(d => d.Donator)
                .Include(d => d.Activity)
                .FirstOrDefaultAsync(d => d.DonationId == donationId);

            if (donation == null)
            {
                TempData["ErrorMessage"] = "ไม่พบข้อมูลการบริจาค";
                return RedirectToAction("Index", "Activity");
            }

            ViewBag.ManagerName = HttpContext.Session.GetString("ManagerName");
            return View(donation);
        }

        // GET: Donation/ViewDonationMoney
        [HttpGet]
        public async Task<IActionResult> ViewDonationMoney(int? activityId)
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
                // ถ้าไม่มี activityId ให้เลือกกิจกรรมแรก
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

            // แสดงข้อความสำเร็จถ้ามี
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }

            // Redirect ไปหน้าหลัก
            return View("~/Views/ViewDonationMoney/DonationMoney.cshtml", viewModel);
        }

       

        private List<SelectListItem> GetActivityList()
        {
            return _context.Activities
                .OrderByDescending(a => a.ActivityId)
                .Select(a => new SelectListItem
                {
                    Value = a.ActivityId.ToString(),
                    Text = a.ActivityName
                }).ToList();
        }
    }
}