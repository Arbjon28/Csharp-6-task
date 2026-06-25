using SixthTask.Models;
using SixthTask.Entities;
namespace SixthTask.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);

        Task<string?> LoginAsync(UserDto request);

    }
}
