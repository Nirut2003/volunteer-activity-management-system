using Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Project.Interfaces
{
    public interface IStudentRepository
    {
        Task<StudentModel?> GetByUsernameAsync(string username);
        Task<List<ActivityModel>> GetAllActivitiesAsync();
        Task<ActivityModel?> GetActivityByIdAsync(int id);
        Task<List<ActivityImage>> GetActivityImagesAsync(int activityId);

        Task AddStudentAsync(StudentModel student);

        // ✅ เพิ่ม method สำหรับตรวจสอบและลงทะเบียน
        Task<bool> IsStudentRegisteredAsync(string username, int activityId);
        Task<bool> RegisterStudentAsync(string username, int activityId);

        Task<List<AttendeeModel>> GetAttendeesByActivityIdAsync(int activityId);
    }
}
