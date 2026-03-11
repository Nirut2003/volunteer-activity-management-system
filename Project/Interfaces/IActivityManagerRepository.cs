using Project.Models;
using System.Threading.Tasks;

namespace Project.Interfaces
{
    public interface IActivityManagerRepository
    {
        Task<ActivityManagerModel?> GetByUsernameAsync(string username);
    }
}
