using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Interfaces;
using Project.Models;

namespace Project.Services
{
    public class ActivityService : IActivityService
    {
        private readonly IActivityRepository _repo;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ActivityService(
            IActivityRepository repo,
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _repo = repo;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<List<ActivityModel>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<ActivityModel?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<ServiceResult> CreateAsync(ActivityModel model, int managerId)
        {
            if (model.SubmissionDeadline >= model.StartDate)
            {
                return ServiceResult.Fail("วันที่หมดเขตต้องอยู่ก่อนวันที่เริ่มกิจกรรม");
            }

            try
            {
                // สร้าง Activity object
                var activity = new ActivityModel
                {
                    ActivityName = model.ActivityName.Trim(),
                    ActivityDetail = model.ActivityDetail?.Trim(),
                    StartDate = model.StartDate,
                    SubmissionDeadline = model.SubmissionDeadline,
                    ActivityLocation = model.ActivityLocation?.Trim(),
                    DonationType = model.DonationType?.Trim(),
                    DonationDetail = model.DonationDetail?.Trim(),
                    ActivityManagerId = managerId
                };

                // ⭐ บันทึก Activity ก่อนเพื่อให้ได้ ActivityId
                await _repo.AddAsync(activity);
                await _repo.SaveAsync();

                // ⭐ จัดการรูปภาพ
                if (model.UploadedImages != null && model.UploadedImages.Any())
                {
                    var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "activities");

                    // สร้างโฟลเดอร์ถ้ายังไม่มี
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    foreach (var imageFile in model.UploadedImages)
                    {
                        if (imageFile.Length > 0)
                        {
                            // ตรวจสอบนามสกุลไฟล์
                            var extension = Path.GetExtension(imageFile.FileName).ToLower();
                            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                            {
                                continue; // ข้ามไฟล์ที่ไม่ใช่รูปภาพ
                            }

                            // สร้างชื่อไฟล์ที่ไม่ซ้ำ
                            var fileName = $"{Guid.NewGuid()}{extension}";
                            var filePath = Path.Combine(uploadPath, fileName);

                            // บันทึกไฟล์
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await imageFile.CopyToAsync(stream);
                            }

                            // เพิ่มข้อมูลลง ActivityImage table
                            var activityImage = new ActivityImage
                            {
                                ActivityId = activity.ActivityId,
                                ImageUrl = $"/uploads/activities/{fileName}"
                            };

                            _context.ActivityImages.Add(activityImage);
                        }
                    }

                    // บันทึกข้อมูลรูปภาพ
                    await _context.SaveChangesAsync();
                }

                return ServiceResult.Ok(activity);
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"เกิดข้อผิดพลาด: {ex.Message}");
            }
        }

        public async Task<ServiceResult> UpdateAsync(int id, ActivityModel model)
        {
            var activity = await _repo.GetByIdAsync(id);
            if (activity == null)
            {
                return ServiceResult.Fail("ไม่พบกิจกรรม");
            }

            activity.ActivityName = model.ActivityName.Trim();
            activity.ActivityDetail = model.ActivityDetail?.Trim();
            activity.StartDate = model.StartDate;
            activity.SubmissionDeadline = model.SubmissionDeadline;
            activity.ActivityLocation = model.ActivityLocation?.Trim();
            activity.DonationType = model.DonationType?.Trim();
            activity.DonationDetail = model.DonationDetail?.Trim();

            await _repo.SaveAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var activity = await _repo.GetByIdAsync(id);
                if (activity == null)
                {
                    return ServiceResult.Fail("ไม่พบกิจกรรม");
                }

                // ⭐ ลบไฟล์รูปภาพก่อน (optional แต่แนะนำ)
                var images = await _context.ActivityImages
                    .Where(img => img.ActivityId == id)
                    .ToListAsync();

                foreach (var image in images)
                {
                    var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, image.ImageUrl.TrimStart('/'));
                    if (File.Exists(imagePath))
                    {
                        File.Delete(imagePath);
                    }
                }

                await _repo.DeleteAsync(activity);
                await _repo.SaveAsync();
                return ServiceResult.Ok();
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"เกิดข้อผิดพลาด: {ex.Message}");
            }
        }
    }
}