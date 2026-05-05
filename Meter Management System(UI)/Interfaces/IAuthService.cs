using Meter_Management_System.Dtos;
using Meter_Management_System_UI_.Models.ViewModel;

namespace Meter_Management_System_UI_.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultDTO> LoginAsync(LoginViewModel model);
        Task<AuthResultDTO> RegisterAsync(RegisterViewModel model);
    }
}
