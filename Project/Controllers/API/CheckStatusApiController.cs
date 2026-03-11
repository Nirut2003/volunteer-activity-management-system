using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/check-status")]
    public class CheckStatusApiController : ControllerBase
    {
        private readonly IStudentRepository _repo;

        public CheckStatusApiController(IStudentRepository repo)
        {
            _repo = repo;
        }

        // GET: api/check-status/activities
        [HttpGet("activities")]
        public async Task<IActionResult> GetActivities()
        {
            var activities = await _repo.GetAllActivitiesAsync();   

            return Ok(
                activities
                    .OrderByDescending(a => a.ActivityId)
                    .Select(a => new
                    {
                        a.ActivityId,
                        a.ActivityName,
                        a.StartDate
                    })
            );
        }

        // GET: api/check-status/attendees?activityId=1
        [HttpGet("attendees")]
        public async Task<IActionResult> GetAttendees([FromQuery] int activityId)
        {
            if (activityId <= 0)
                return BadRequest(new { message = "activityId ไม่ถูกต้อง" });

            var attendees = await _repo.GetAttendeesByActivityIdAsync(activityId);

            return Ok(attendees.Select(a => new
            {
                StudentId = a.StudentId,
                FullName = a.Student != null ? $"{a.Student.Name} {a.Student.Surname}" : "",
                Username = a.Student?.Username, // แทน StudentCode
                Status = a.AttendeeStatus,
                RegisteredAt = a.AttendeeDate
            }).ToList());
        }

        // GET: api/check-status?activityId=1
        [HttpGet]
        public async Task<IActionResult> GetStatus([FromQuery] int? activityId)
        {
            var activities = await _repo.GetAllActivitiesAsync();

            var result = new
            {
                activities = activities.OrderByDescending(a => a.ActivityId),
                selectedActivityId = activityId,
                attendees = activityId.HasValue
                    ? await _repo.GetAttendeesByActivityIdAsync(activityId.Value)
                    : new List<AttendeeModel>()
            };

            return Ok(result);
        }
    }
}
