using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Interfaces;
using Project.Models;

namespace Project.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentRepository> _logger;

        public StudentRepository(
            ApplicationDbContext context,
            ILogger<StudentRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StudentModel?> GetByUsernameAsync(string username)
        {
            _logger.LogInformation("Repository: ค้นหา Student {Username}", username);
            return await _context.Students
                .FirstOrDefaultAsync(s => s.Username == username);
        }

        public async Task<List<ActivityModel>> GetAllActivitiesAsync()
        {
            return await _context.Activities.ToListAsync();
        }

        public async Task<ActivityModel?> GetActivityByIdAsync(int id)
        {
            return await _context.Activities
                .FirstOrDefaultAsync(a => a.ActivityId == id);
        }

        public async Task<List<ActivityImage>> GetActivityImagesAsync(int activityId)
        {
            return await _context.ActivityImages
                .Where(i => i.ActivityId == activityId)
                .ToListAsync();
        }

        // ✅ เพิ่ม Method สำหรับ Import Student
        public async Task AddStudentAsync(StudentModel student)
        {
            _logger.LogInformation("Repository: เพิ่มนักศึกษา {Username}", student.Username);

            // ตรวจสอบว่ามี Username ซ้ำหรือไม่
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.Username == student.Username);

            if (existingStudent != null)
            {
                throw new InvalidOperationException($"Username {student.Username} มีอยู่ในระบบแล้ว");
            }

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        // ------------------- Method ที่มีอยู่แล้ว -------------------
        public async Task<bool> IsStudentRegisteredAsync(string username, int activityId)
        {
            var student = await GetByUsernameAsync(username);
            if (student == null) return false;

            return await _context.Attendees
                .AnyAsync(a => a.StudentId == student.StudentId && a.ActivityId == activityId);
        }

        public async Task<bool> RegisterStudentAsync(string username, int activityId)
        {
            var student = await GetByUsernameAsync(username);
            if (student == null) return false;

            if (await IsStudentRegisteredAsync(username, activityId))
                return false;

            var attendee = new AttendeeModel
            {
                StudentId = student.StudentId,
                ActivityId = activityId,
                AttendeeDate = DateTime.Now,
                AttendeeStatus = "Registered"
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<AttendeeModel>> GetAttendeesByActivityIdAsync(int activityId)
        {
            return await _context.Attendees
                .Where(a => a.ActivityId == activityId)
                .Include(a => a.Student)
                .Include(a => a.Activity)
                .ToListAsync();
        }
    }
}