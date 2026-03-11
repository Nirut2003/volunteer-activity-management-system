using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;

namespace Project.Controllers.API
{
    [ApiController]
    [Route("api/Viewdonations")]
    public class ViewDonationMoneyApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ViewDonationMoneyApiController> _logger;

        public ViewDonationMoneyApiController(ApplicationDbContext context, ILogger<ViewDonationMoneyApiController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Viewdonations/activities
        [HttpGet("activities")]
        public async Task<IActionResult> GetActivities()
        {
            var activities = await _context.Activities
                .OrderByDescending(a => a.StartDate)
                .ToListAsync();

            return Ok(activities);
        }

        // GET: api/Viewdonations/money?activityId=1
        [HttpGet("money")]
        public async Task<IActionResult> GetDonationMoney([FromQuery] int? activityId)
        {
            if (!activityId.HasValue)
                return BadRequest(new { message = "กรุณาระบุ activityId" });

            try
            {
                var donations = await _context.Donations
                    .Include(d => d.Donator)
                    .Include(d => d.DonationImages)
                    .Include(d => d.Activity)
                    .Where(d =>
                        d.ActivityId == activityId &&
                        (d.DonationItem == "เงิน" || d.DonationAmount.HasValue))
                    .OrderByDescending(d => d.DonationDate)
                    .ToListAsync();

                return Ok(donations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข้อมูลบริจาคเงิน");
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดของระบบ" });
            }
        }

        // GET: api/Viewdonations/money/statistics?activityId=1
        [HttpGet("money/statistics")]
        public async Task<IActionResult> GetMoneyStatistics([FromQuery] int? activityId)
        {
            if (!activityId.HasValue)
                return BadRequest(new { message = "กรุณาระบุ activityId" });

            try
            {
                var donations = await _context.Donations
                    .Include(d => d.Donator)
                    .Include(d => d.DonationImages)
                    .Include(d => d.Activity)
                    .Where(d =>
                        d.ActivityId == activityId &&
                        (d.DonationItem == "เงิน" || d.DonationAmount.HasValue))
                    .OrderByDescending(d => d.DonationDate)
                    .ToListAsync();

                // คำนวณสถิติ
                var totalAmount = donations.Sum(d => d.DonationAmount ?? 0);
                var totalDonors = donations.Count;
                var avgDonation = totalDonors > 0 ? totalAmount / totalDonors : 0;
                var maxDonation = donations.Any() ? donations.Max(d => d.DonationAmount ?? 0) : 0;
                // แก้ไข: ตรวจสอบว่าได้ออกใบรับรองจริง (ไม่ใช่ null, empty, "ยังไม่ออก" หรือ "ไม่มีหลักฐาน")
                var issuedCerts = donations.Count(d =>
                    !string.IsNullOrEmpty(d.TaxCertificate) &&
                    d.TaxCertificate != "ยังไม่ออก" &&
                    d.TaxCertificate != "ไม่มีหลักฐาน" &&
                    d.TaxCertificate.Contains(".")); // ตรวจสอบว่าเป็นชื่อไฟล์ (มี extension)
                var pendingCerts = totalDonors - issuedCerts;
                var issuedPercentage = totalDonors > 0 ? (issuedCerts * 100.0 / totalDonors) : 0;
                var pendingPercentage = totalDonors > 0 ? (pendingCerts * 100.0 / totalDonors) : 0;

                // การบริจาคล่าสุด 5 รายการ
                var recentDonations = donations.Take(5).Select(d => new
                {
                    donationId = d.DonationId,
                    donorInitial = !string.IsNullOrEmpty(d.Donator?.Name) ? d.Donator.Name.Substring(0, 1) : "?",
                    donorName = $"{d.Donator?.Name} {d.Donator?.Surname}",
                    amount = d.DonationAmount,
                    donationDate = d.DonationDate?.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("th-TH"))
                }).ToList();

                // ข้อมูลบริจาคทั้งหมด
                var donationList = donations.Select(d => new
                {
                    donationId = d.DonationId,
                    activityId = d.ActivityId,
                    activityName = d.Activity?.ActivityName,
                    donorName = $"{d.Donator?.Name} {d.Donator?.Surname}",
                    donorTaxId = d.Donator?.TaxId,
                    donorPhone = d.Donator?.Phone,
                    amount = d.DonationAmount,
                    donationDate = d.DonationDate?.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("th-TH")),
                    proofOfTransfer = d.ProofOfTransfer,
                    taxCertificate = d.TaxCertificate,
                    hasCertificate = !string.IsNullOrEmpty(d.TaxCertificate) &&
                                    d.TaxCertificate != "ยังไม่ออก" &&
                                    d.TaxCertificate != "ไม่มีหลักฐาน" &&
                                    d.TaxCertificate.Contains("."),
                    hasProof = !string.IsNullOrEmpty(d.ProofOfTransfer) &&
                              d.ProofOfTransfer != "ไม่มีหลักฐาน" &&
                              d.ProofOfTransfer.Contains(".")
                }).ToList();

                return Ok(new
                {
                    // สถิติ
                    statistics = new
                    {
                        totalAmount,
                        totalDonors,
                        avgDonation,
                        maxDonation,
                        issuedCerts,
                        pendingCerts,
                        issuedPercentage,
                        pendingPercentage
                    },
                    // การบริจาคล่าสุด
                    recentDonations,
                    // รายการบริจาคทั้งหมด
                    donations = donationList
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงสถิติการบริจาคเงิน");
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดของระบบ" });
            }
        }

        // GET: api/Viewdonations/items?activityId=1
        [HttpGet("items")]
        public async Task<IActionResult> GetDonationItems([FromQuery] int? activityId)
        {
            if (!activityId.HasValue)
                return BadRequest(new { message = "กรุณาระบุ activityId" });

            try
            {
                var donations = await _context.Donations
                    .Include(d => d.Donator)
                    .Include(d => d.DonationImages)
                    .Include(d => d.Activity)
                    .Where(d =>
                        d.ActivityId == activityId &&
                        !string.IsNullOrEmpty(d.DonationItem) &&
                        d.DonationItem != "เงิน")
                    .OrderByDescending(d => d.DonationDate)
                    .ToListAsync();

                return Ok(donations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "เกิดข้อผิดพลาดในการดึงข้อมูลบริจาคสิ่งของ");
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดของระบบ" });
            }
        }

        // GET: api/Viewdonations/images/5
        [HttpGet("images/{donationId}")]
        public async Task<IActionResult> GetDonationImages(int donationId)
        {
            try
            {
                var donation = await _context.Donations
                    .Include(d => d.DonationImages)
                    .Include(d => d.Donator)
                    .FirstOrDefaultAsync(d => d.DonationId == donationId);

                if (donation == null)
                    return NotFound(new { message = "ไม่พบข้อมูลการบริจาค" });

                return Ok(donation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"เกิดข้อผิดพลาดในการดึงรูปภาพ donationId={donationId}");
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดของระบบ" });
            }
        }
    }
}