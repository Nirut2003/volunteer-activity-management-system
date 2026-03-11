using Project.Data;
using Project.Interfaces;
using Project.Models;
using Microsoft.EntityFrameworkCore;

namespace Project.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly ApplicationDbContext _context;

        public NewsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NewsModel>> GetAllNewsAsync()
        {
            return await _context.News
                .Include(n => n.NewsImages) // ดึงรูปภาพด้วย
                .Include(n => n.Activity)   // ถ้าต้องการข้อมูลกิจกรรม
                .OrderByDescending(n => n.NewsDate)
                .ToListAsync();
        }

        public async Task<NewsModel?> GetByIdAsync(int id)
        {
            return await _context.News
                .Include(n => n.NewsImages)
                .Include(n => n.Activity)
                .FirstOrDefaultAsync(n => n.NewsId == id);
        }
    }
}
