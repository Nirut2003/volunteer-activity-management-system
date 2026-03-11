using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;

namespace Project.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Manager")]
    public class ManagerController : ControllerBase
    {
        private readonly IActivityManagerRepository _repo;
        private readonly ILogger<ManagerController> _logger;

        public ManagerController(
            IActivityManagerRepository repo,
            ILogger<ManagerController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        /// <summary>
        /// ดึงข้อมูล Manager ทั้งหมด
        /// GET: api/Manager
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var managers = await _repo.GetAllManagersAsync();
                return Ok(new { success = true, data = managers });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all managers");
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาด" });
            }
        }

        /// <summary>
        /// ดึงข้อมูล Manager ตาม ID
        /// GET: api/Manager/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var manager = await _repo.GetManagerByIdAsync(id);
                if (manager == null)
                {
                    return NotFound(new { success = false, message = "ไม่พบข้อมูล Manager" });
                }

                return Ok(new { success = true, data = manager });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting manager {ManagerId}", id);
                return StatusCode(500, new { success = false, message = "เกิดข้อผิดพลาด" });
            }
        }
    }
}