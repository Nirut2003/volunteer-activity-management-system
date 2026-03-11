using Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Project.Interfaces
{
    public interface IActivityService
    {
        Task<List<ActivityModel>> GetAllAsync();
        Task<ActivityModel?> GetByIdAsync(int id);
        Task<ServiceResult> CreateAsync(ActivityModel model, int managerId);
        Task<ServiceResult> UpdateAsync(int id, ActivityModel model);
        Task<ServiceResult> DeleteAsync(int id); // ← เพิ่มบรรทัดนี้
    }
}
