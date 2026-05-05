using Meter_Management_System_UI_.Interfaces;
using Meter_Management_System_UI_.Models.ViewModel;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Meter_Management_System_UI_.Services
{
    public class MeterService : IMeterService
    {
        private readonly HttpClient _httpClient;

        public MeterService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<MeterIndexViewModel> GetMetersAsync(string? search, int? status, int pageNumber, int pageSize)
        {
            try
            {
                var url = $"api/Meter?pageNumber={pageNumber}&pageSize={pageSize}";

                if (!string.IsNullOrEmpty(search))
                    url += $"&search={Uri.EscapeDataString(search)}";

                if (status.HasValue)
                {
                    url += $"&status={status.Value}";
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var response = await _httpClient.GetFromJsonAsync<MeterIndexViewModel>(url, options);

                return response ?? new MeterIndexViewModel();
            }
            catch (Exception)
            {
                return new MeterIndexViewModel();
            }
        }

        public async Task<MeterReadViewModel> GetMeterByIdAsync(int id)
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var response = await _httpClient.GetFromJsonAsync<MeterReadViewModel>($"api/Meter/{id}", options);

                return response;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateMeterAsync(MeterCreateViewModel model)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(model.SerialNumber), "SerialNumber");
                if (model.ImageFile != null)
                {
                    var fileStream = model.ImageFile.OpenReadStream();
                    var fileContent = new StreamContent(fileStream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(model.ImageFile.ContentType);
                    content.Add(fileContent, "ImageFile", model.ImageFile.FileName);
                }

                var response = await _httpClient.PostAsync("api/Meter", content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateMeterAsync(int id, MeterUpdateViewModel model)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(model.Status), "Status");
                content.Add(new StringContent(model.SerialNumber), "SerialNumber");

                if (model.ImageFile != null)
                {
                    var ms = new MemoryStream();
                    await model.ImageFile.CopyToAsync(ms);
                    var fileContent = new ByteArrayContent(ms.ToArray());
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(model.ImageFile.ContentType);
                    content.Add(fileContent, "ImageFile", model.ImageFile.FileName);
                }

                var response = await _httpClient.PutAsync($"api/Meter/{id}", content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> AssignMeterToAgentAsync(AssignMeterViewModel model)
        {
            try
            {
                var response = await _httpClient.PostAsync($"api/Meter/{model.MeterId}/assign/{model.AgentId}", null);

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteMeterAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Meter/{id}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> BulkCreateMetersAsync(List<string> serialNumbers)
        {
            try
            {
                if (serialNumbers == null || !serialNumbers.Any()) return false;

           
                var requestBody = new
                {
                    SerialNumbers = serialNumbers
                };

      
                var response = await _httpClient.PostAsJsonAsync("api/Meter/bulk-upload", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"--- API Error: {error}");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"--- Exception: {ex.Message}");
                return false;
            }
        }
    }
}