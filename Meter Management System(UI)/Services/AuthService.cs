using Meter_Management_System.Dtos;
using Meter_Management_System_UI_.Interfaces;
using Meter_Management_System_UI_.Models.ViewModel;

namespace Meter_Management_System_UI_.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<AuthResultDTO> LoginAsync(LoginViewModel model)
        {
            try
            {
                
                var loginData = new
                {
                    Email = model.Email,
                    Password = model.Password
                };

                var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<AuthResultDTO>();
                    return result ?? new AuthResultDTO { IsAuthenticated = false };
                }

             
                var errorResponse = await response.Content.ReadAsStringAsync();
                return new AuthResultDTO { IsAuthenticated = false, Message = "Validation Error: " + errorResponse };
            }
            catch (Exception ex)
            {
                return new AuthResultDTO { IsAuthenticated = false, Message = "Connection Error" };
            }
        }

        public async Task<AuthResultDTO> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                var registerData = new
                {
                    fullName = model.FullName,
                    email = model.Email,
                    password = model.Password
                };

                var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerData);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<AuthResultDTO>();
                    if (result != null) result.IsAuthenticated = true;
                    return result;
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                return new AuthResultDTO { IsAuthenticated = false, Message = errorContent };
            }
            catch (Exception ex)
            {
                return new AuthResultDTO { IsAuthenticated = false, Message = "حدث خطأ أثناء التسجيل" };
            }
        }
    }
}
