using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;

namespace Project.Controllers
{
    public class CheckStatusController : Controller
    {
        private readonly IStudentRepository _repo;

        public CheckStatusController(IStudentRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> CheckStatus(int? activityId)
        {
            // ดึงกิจกรรมทั้งหมด
            var activities = await _repo.GetAllActivitiesAsync();
            ViewBag.Activities = activities.OrderByDescending(a => a.ActivityId).ToList();

            ViewBag.SelectedActivityId = activityId;

            List<AttendeeModel> attendees = new List<AttendeeModel>();

            if (activityId.HasValue)
            {
                // ใช้ method ใน repository ที่คุณสร้างไว้แล้ว
                attendees = await _repo.GetAttendeesByActivityIdAsync(activityId.Value);
            }

            ViewBag.Attendees = attendees;

            return View(); // Views/CheckStatus/CheckStatus.cshtml
        }
    }
}
