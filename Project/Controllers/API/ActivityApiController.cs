using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Project.Interfaces;
using Project.Models;
using System.Security.Claims;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/activities")] // ← เปลี่ยนจาก /manage
    [Authorize(Roles = "Manager")]
    public class ActivityApiController : ControllerBase
    {
        private readonly IActivityService _service;
        private readonly IStudentRepository _repo;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ActivityApiController> _logger;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private const string CACHE_KEY_PREFIX = "activity_";
        private const string CACHE_KEY_ALL = "activities_all";

        public ActivityApiController(
            IActivityService service,
            IStudentRepository repo,
            IMemoryCache cache,
            ILogger<ActivityApiController> logger)
        {
            _service = service;
            _repo = repo;
            _cache = cache;
            _logger = logger;
        }

        // GET: api/activities
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                if (_cache.TryGetValue(CACHE_KEY_ALL, out List<ActivityModel> cachedActivities))
                {
                    return Ok(cachedActivities);
                }

                await _semaphore.WaitAsync();
                try
                {
                    if (_cache.TryGetValue(CACHE_KEY_ALL, out cachedActivities))
                    {
                        return Ok(cachedActivities);
                    }

                    var activities = await _service.GetAllAsync();

                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(5));

                    _cache.Set(CACHE_KEY_ALL, activities, cacheOptions);

                    return Ok(activities);
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAll activities");
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการดึงข้อมูล",
                    error = ex.Message
                });
            }
        }

        // GET: api/activities/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                string cacheKey = $"{CACHE_KEY_PREFIX}{id}";

                if (_cache.TryGetValue(cacheKey, out ActivityModel cachedActivity))
                {
                    return Ok(cachedActivity);
                }

                var activity = await _service.GetByIdAsync(id);
                if (activity == null)
                    return NotFound(new { message = "ไม่พบกิจกรรม" });

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10));

                _cache.Set(cacheKey, activity, cacheOptions);

                return Ok(activity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetById: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการดึงข้อมูล",
                    error = ex.Message
                });
            }
        }

        // POST: api/activities
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ActivityModel model)
        {
            try
            {
                _logger.LogInformation("Creating new activity: {ActivityName}", model.ActivityName);

                ModelState.Remove("ActivityManager");
                ModelState.Remove("ActivityManagerId");
                ModelState.Remove("UploadedImages");
                ModelState.Remove("ActivityImages");
                ModelState.Remove("Attendees");
                ModelState.Remove("NewsList");
                ModelState.Remove("ActivityDonations");

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState invalid: {Errors}", ModelState.Values.SelectMany(v => v.Errors));
                    return BadRequest(ModelState);
                }

                var managerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(managerIdClaim))
                {
                    _logger.LogWarning("Manager ID claim not found");
                    return Unauthorized(new { message = "กรุณาเข้าสู่ระบบใหม่" });
                }

                if (model.UploadedImages == null || !model.UploadedImages.Any())
                {
                    _logger.LogWarning("No images uploaded");
                    return BadRequest(new { message = "กรุณาเลือกรูปภาพอย่างน้อย 1 รูป" });
                }

                await _semaphore.WaitAsync();
                try
                {
                    _logger.LogInformation("Calling service to create activity");
                    var result = await _service.CreateAsync(model, int.Parse(managerIdClaim));

                    if (!result.Success)
                    {
                        _logger.LogWarning("Service returned error: {Error}", result.ErrorMessage);
                        return BadRequest(new { message = result.ErrorMessage });
                    }

                    var activity = result.Data as ActivityModel;
                     
                    _cache.Remove(CACHE_KEY_ALL);
                    _logger.LogInformation("Activity created successfully: {ActivityId}", activity!.ActivityId);

                    return CreatedAtAction(
                        nameof(GetById),
                        new { id = activity!.ActivityId },
                        activity
                    );
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating activity: {ActivityName}", model?.ActivityName);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการบันทึกข้อมูล",
                    error = ex.Message,
                    detail = ex.InnerException?.Message
                });
            }
        }

        // PUT: api/activities/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ActivityModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _semaphore.WaitAsync();
                try
                {
                    var result = await _service.UpdateAsync(id, model);
                    if (!result.Success)
                        return BadRequest(new { message = result.ErrorMessage });

                    _cache.Remove($"{CACHE_KEY_PREFIX}{id}");
                    _cache.Remove($"attendees_{id}");
                    _cache.Remove(CACHE_KEY_ALL);

                    return Ok(new { message = "แก้ไขกิจกรรมสำเร็จ" });
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating activity: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการแก้ไขข้อมูล",
                    error = ex.Message
                });
            }
        }

        // DELETE: api/activities/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var activity = await _service.GetByIdAsync(id);
                if (activity == null)
                    return NotFound(new { message = "ไม่พบกิจกรรมที่ต้องการลบ" });

                await _semaphore.WaitAsync();
                try
                {
                    var result = await _service.DeleteAsync(id);
                    if (!result.Success)
                        return BadRequest(new { message = result.ErrorMessage });

                    _cache.Remove($"{CACHE_KEY_PREFIX}{id}");
                    _cache.Remove($"attendees_{id}");
                    _cache.Remove(CACHE_KEY_ALL);

                    return Ok(new { message = "ลบกิจกรรมสำเร็จ" });
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting activity: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการลบข้อมูล",
                    error = ex.Message
                });
            }
        }

        // GET: api/activities/{id}/attendees
        [HttpGet("{id}/attendees")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAttendees(int id)
        {
            try
            {
                string cacheKey = $"attendees_{id}";

                if (_cache.TryGetValue(cacheKey, out var cachedAttendees))
                {
                    return Ok(cachedAttendees);
                }

                var attendees = await _repo.GetAttendeesByActivityIdAsync(id);

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(3));

                _cache.Set(cacheKey, attendees, cacheOptions);

                return Ok(attendees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendees for activity: {Id}", id);
                return StatusCode(500, new
                {
                    message = "เกิดข้อผิดพลาดในการดึงข้อมูลผู้เข้าร่วม",
                    error = ex.Message
                });
            }
        }
    }
}