using Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Project.Interfaces
{
    public interface IActivityRepository
    {
        Task<List<ActivityModel>> GetAllAsync();
        Task<ActivityModel?> GetByIdAsync(int id);
        Task AddAsync(ActivityModel activity);
        Task SaveAsync();
        Task DeleteAsync(ActivityModel activity);


        // ==================== ActivityInfo Methods ====================
        Task AddActivityInfoAsync(ActivityInfoModel activityInfo);
        Task<List<ActivityInfoModel>> GetActivityInfosByActivityIdAsync(int activityId);
        Task<ActivityInfoModel?> GetActivityInfoByIdAsync(int id);
        Task DeleteActivityInfoAsync(int id);

    }
}
