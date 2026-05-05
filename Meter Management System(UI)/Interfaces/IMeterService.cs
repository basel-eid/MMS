using Meter_Management_System_UI_.Models.ViewModel;

namespace Meter_Management_System_UI_.Interfaces
{
    public interface IMeterService
    {
        Task<MeterIndexViewModel> GetMetersAsync(string? search, int? status, int pageNumber, int pageSize);
        Task<MeterReadViewModel> GetMeterByIdAsync(int id);
        Task<bool> CreateMeterAsync(MeterCreateViewModel model);
        Task<bool> UpdateMeterAsync(int id, MeterUpdateViewModel model);
        Task<bool> AssignMeterToAgentAsync(AssignMeterViewModel model);
        Task<bool> DeleteMeterAsync(int id);
        Task<bool> BulkCreateMetersAsync(List<string> serialNumbers);
    }
}
