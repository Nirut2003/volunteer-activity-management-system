using Project.Data;
using Project.Interfaces;
using Project.Models;
using Microsoft.EntityFrameworkCore;

namespace Project.Repositories
{
    public class ActivityRepository : IActivityRepository
    {
        private readonly ApplicationDbContext _context;

        public ActivityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== Activity Methods ====================
        public async Task<List<ActivityModel>> GetAllAsync()
        {
            return await _context.Activities
                .OrderByDescending(a => a.StartDate)
                .ToListAsync();
        }

        public async Task<ActivityModel?> GetByIdAsync(int id)
        {
            return await _context.Activities.FindAsync(id);
        }

        public async Task AddAsync(ActivityModel activity)
        {
            await _context.Activities.AddAsync(activity);
        }

        public Task DeleteAsync(ActivityModel activity)
        {
            _context.Activities.Remove(activity);
            return Task.CompletedTask;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        // ==================== ActivityInfo Methods ====================

        /// <summary>
        /// เพิ่มข้อมูลกิจกรรมใหม่
        /// </summary>
        public async Task AddActivityInfoAsync(ActivityInfoModel activityInfo)
        {
            await _context.ActivityInfos.AddAsync(activityInfo);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// ดึงข้อมูลกิจกรรมทั้งหมดตาม Activity ID
        /// </summary>
        public async Task<List<ActivityInfoModel>> GetActivityInfosByActivityIdAsync(int activityId)
        {
            return await _context.ActivityInfos
                .Where(ai => ai.ActivityId == activityId)
                .Include(ai => ai.Activity)
                .OrderByDescending(ai => ai.InfoId)
                .ToListAsync();
        }

        /// <summary>
        /// ดึงข้อมูลกิจกรรมตาม Info ID
        /// </summary>
        public async Task<ActivityInfoModel?> GetActivityInfoByIdAsync(int id)
        {
            return await _context.ActivityInfos
                .Include(ai => ai.Activity)
                .FirstOrDefaultAsync(ai => ai.InfoId == id);
        }

        /// <summary>
        /// ลบข้อมูลกิจกรรม
        /// </summary>
        public async Task DeleteActivityInfoAsync(int id)
        {
            var activityInfo = await _context.ActivityInfos.FindAsync(id);
            if (activityInfo != null)
            {
                _context.ActivityInfos.Remove(activityInfo);
                await _context.SaveChangesAsync();
            }
        }
    }
}