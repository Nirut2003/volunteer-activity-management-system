using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Microsoft.AspNetCore.SignalR;
using Project.Hubs;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/donations")]
    public class DonationApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<DonationHub> _hubContext;

        public DonationApiController(ApplicationDbContext context,IWebHostEnvironment env,
        IHubContext<DonationHub> hubContext)
        {
            _context = context;
            _env = env;
            _hubContext = hubContext;
        }

        // GET: api/donations/activities
        [HttpGet("activities")]
        public async Task<IActionResult> GetActivities()
        {
            var activities = await _context.Activities
                .OrderByDescending(a => a.ActivityId)
                .Select(a => new
                {
                    a.ActivityId,
                    a.ActivityName
                })
                .ToListAsync();

            return Ok(activities);
        }

        // POST: api/donations
        [HttpPost]
        public async Task<IActionResult> Donate(
            [FromForm] DonationModel donation,
            [FromForm] DonatorModel donator,
            [FromForm] int? activityId,
            [FromForm] List<IFormFile>? proofOfTransfer)
        {
            try
            {
                donation.DonationItem = "เงิน";
                donation.DonationDate = DateTime.Now;
                donation.TaxCertificate = "ยังไม่ออก";
                donation.ProofOfTransfer = proofOfTransfer != null && proofOfTransfer.Any()
                    ? "มีหลักฐานการโอน"
                    : "ไม่มีหลักฐาน";

                // Save Donator
                _context.Donators.Add(donator);
                await _context.SaveChangesAsync();

                donation.DonatorId = donator.DonatorId;
                if (activityId.HasValue)
                    donation.ActivityId = activityId;

                // Save Donation
                _context.Donations.Add(donation);
                await _context.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync("DonationAdded", new
                {
                    donationId = donation.DonationId,
                    activityId = donation.ActivityId,
                    donorName = donator.Name + " " + donator.Surname,
                    amount = donation.DonationAmount,
                    donationDate = donation.DonationDate?.ToString("dd MMM yyyy",
                    new System.Globalization.CultureInfo("th-TH"))
                         });

                // Upload slip images
                if (proofOfTransfer != null && proofOfTransfer.Any())
                {
                    var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "slips");
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    foreach (var file in proofOfTransfer)
                    {
                        if (file.Length == 0) continue;

                        var ext = Path.GetExtension(file.FileName).ToLower();
                        var allowExt = new[] { ".jpg", ".jpeg", ".png" };
                        if (!allowExt.Contains(ext)) continue;

                        var fileName = $"slip_{donation.DonationId}_{Guid.NewGuid()}{ext}";
                        var filePath = Path.Combine(uploadPath, fileName);

                        using var stream = new FileStream(filePath, FileMode.Create);
                        await file.CopyToAsync(stream);

                        _context.DonationImages.Add(new DonationImageModel
                        {
                            DonationId = donation.DonationId,
                            ImageUrl = "/uploads/slips/" + fileName
                        });
                    }

                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    success = true,
                    message = "บริจาคสำเร็จ",
                    donationId = donation.DonationId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // GET: api/donations/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDonationDetail(int id)
        {
            var donation = await _context.Donations
                .Include(d => d.Donator)
                .Include(d => d.DonationImages)
                .FirstOrDefaultAsync(d => d.DonationId == id);

            if (donation == null)
                return NotFound(new { message = "ไม่พบข้อมูลการบริจาค" });

            return Ok(donation);
        }

        // GET: api/donations/{id}/certificate-info
        [HttpGet("{id}/certificate-info")]
        public async Task<IActionResult> GetCertificateInfo(int id)
        {
            var donation = await _context.Donations
                .Include(d => d.Donator)
                .Include(d => d.Activity)
                .FirstOrDefaultAsync(d => d.DonationId == id);

            if (donation == null)
                return NotFound(new { message = "ไม่พบข้อมูลการบริจาค" });

            return Ok(new
            {
                donationId = donation.DonationId,
                donatorName = $"{donation.Donator?.Name} {donation.Donator?.Surname}",
                taxId = donation.Donator?.TaxId,
                donationAmount = donation.DonationAmount,
                donationDate = donation.DonationDate,
                activityName = donation.Activity?.ActivityName,
                hasCertificate = !string.IsNullOrEmpty(donation.TaxCertificate) &&
                                donation.TaxCertificate != "ยังไม่ออก" &&
                                donation.TaxCertificate != "ไม่มีหลักฐาน",
                certificateUrl = !string.IsNullOrEmpty(donation.TaxCertificate)
                    ? $"/uploads/{donation.TaxCertificate}"
                    : null
            });
        }

        // POST: api/donations/{id}/upload-certificate
        [HttpPost("{id}/upload-certificate")]
        public async Task<IActionResult> UploadCertificate(int id, [FromForm] IFormFile certificateFile)
        {
            try
            {
                if (certificateFile == null || certificateFile.Length == 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "กรุณาเลือกไฟล์ใบรับรอง"
                    });
                }

                var donation = await _context.Donations.FirstOrDefaultAsync(d => d.DonationId == id);
                if (donation == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "ไม่พบข้อมูลการบริจาค"
                    });
                }

                // ตรวจสอบนามสกุลไฟล์
                var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(certificateFile.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "รองรับเฉพาะไฟล์ PDF, JPG, JPEG และ PNG เท่านั้น"
                    });
                }

                // ตรวจสอบขนาดไฟล์ (10MB)
                if (certificateFile.Length > 10 * 1024 * 1024)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "ไฟล์มีขนาดใหญ่เกิน 10 MB"
                    });
                }

                // ลบไฟล์เก่าถ้ามี
                if (!string.IsNullOrEmpty(donation.TaxCertificate) &&
                    donation.TaxCertificate != "ยังไม่ออก")
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, "uploads", donation.TaxCertificate);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // สร้างชื่อไฟล์ใหม่
                var fileName = $"Certificate_{id}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                // บันทึกไฟล์
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await certificateFile.CopyToAsync(stream);
                }

                // อัปเดตฐานข้อมูล
                donation.TaxCertificate = fileName;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "อัปโหลดใบรับรองสำเร็จ",
                    certificateUrl = $"/uploads/{fileName}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"เกิดข้อผิดพลาด: {ex.Message}"
                });
            }
        }

        // DELETE: api/donations/{id}/delete-certificate
        [HttpDelete("{id}/delete-certificate")]
        public async Task<IActionResult> DeleteCertificate(int id)
        {
            try
            {
                var donation = await _context.Donations.FirstOrDefaultAsync(d => d.DonationId == id);
                if (donation == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "ไม่พบข้อมูลการบริจาค"
                    });
                }

                if (string.IsNullOrEmpty(donation.TaxCertificate) ||
                    donation.TaxCertificate == "ยังไม่ออก")
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "ไม่มีใบรับรองให้ลบ"
                    });
                }

                // ลบไฟล์
                var filePath = Path.Combine(_env.WebRootPath, "uploads", donation.TaxCertificate);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                // อัปเดตฐานข้อมูล
                donation.TaxCertificate = "ยังไม่ออก";
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "ลบใบรับรองสำเร็จ"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"เกิดข้อผิดพลาด: {ex.Message}"
                });
            }
        }
    }
}