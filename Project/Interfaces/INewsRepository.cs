using Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Project.Interfaces
{
    public interface INewsRepository
    {
        Task<List<NewsModel>> GetAllNewsAsync();
        Task<NewsModel?> GetByIdAsync(int id);
    }
}
