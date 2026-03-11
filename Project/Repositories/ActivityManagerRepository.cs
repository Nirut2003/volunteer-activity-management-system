using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Interfaces;
using Project.Models;

namespace Project.Repositories
{
    public class ActivityManagerRepository : IActivityManagerRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ActivityManagerRepository> _logger;

        public ActivityManagerRepository(
            ApplicationDbContext context,
            ILogger<ActivityManagerRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ActivityManagerModel?> GetByUsernameAsync(string username)
        {
            _logger.LogDebug("Repository: ค้นหา Manager {Username}", username);

            string lowerUsername = username.ToLower();

            return await _context.ActivityManagers
                .SingleOrDefaultAsync(m => m.Username.ToLower() == lowerUsername);
        }
    }
}
