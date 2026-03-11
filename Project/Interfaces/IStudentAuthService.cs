using Project.Models;

namespace Project.Interfaces
{
    public interface IStudentAuthService
    {
        Task<(bool success, string fullName)> LoginAsync(StudentModel model);
    }
}
