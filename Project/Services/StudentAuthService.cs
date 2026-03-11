using Project.Interfaces;
using Project.Models;

namespace Project.Services
{
    public class StudentAuthService : IStudentAuthService
    {
        private readonly IStudentRepository _repo;
        private readonly ILogger<StudentAuthService> _logger;

        public StudentAuthService(
            IStudentRepository repo,
            ILogger<StudentAuthService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<(bool success, string fullName)> LoginAsync(StudentModel model)
        {
            _logger.LogInformation("Service: Student Login {Username}", model.Username);

            var student = await _repo.GetByUsernameAsync(model.Username);

            if (student == null)
            {
                _logger.LogWarning("Service: ไม่พบนักศึกษา {Username}", model.Username);
                return (false, "");
            }

            if (student.Password != model.Password)
            {
                _logger.LogWarning("Service: รหัสผ่านผิด {Username}", model.Username);
                return (false, "");
            }

            return (true, $"{student.Name} {student.Surname}");
        }

        public async Task ValidateCredentialsAsync(string studentCode, string password)
        {
            throw new NotImplementedException();
        }
    }
}
