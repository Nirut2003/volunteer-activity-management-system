using Microsoft.AspNetCore.Http;
using Project.Models;
using System.Threading.Tasks;

namespace Project.Interfaces
{
    public interface IActivityManagerAuthService
    {
        Task<bool> LoginAsync(
            HttpContext httpContext,
            ActivityManagerModel model);
    }
}
