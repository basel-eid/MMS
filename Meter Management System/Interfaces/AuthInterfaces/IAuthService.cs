using Meter_Management_System.Dtos;
using Meter_Management_System.Models;

namespace Meter_Management_System.Interfaces.AuthInterfaces
{
    public interface IAuthService
    {
        Task<AuthResultDTO> RegisterAsync(RegisterDTO model);
        Task<AuthResultDTO> LoginAsync(LoginDTO model);
        Task<string> CreateJwtToken(ApplicationUser user);
    }
}
