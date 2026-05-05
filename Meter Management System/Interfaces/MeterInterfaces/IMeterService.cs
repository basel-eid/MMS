using Meter_Management_System.Dtos.MeterDTOs;
using Meter_Management_System.Models;

namespace Meter_Management_System.Interfaces.MeterInterfaces
{
    public interface IMeterService
    {
        Task<IEnumerable<MeterReadDTO>> GetAllMetersAsync();
        Task<MeterReadDTO?> GetMeterByIdAsync(int id);
        Task<MeterReadDTO> AddMeterAsync(MeterCreateDTO meter);
        Task<bool> UpdateMeterAsync(int id, MeterUpdateDTO meter, string userId, bool isAdmin);
        Task<bool> DeleteMeterAsync(int id);
        Task<bool> BulkUploadMetersAsync(BulkMeterUploadDto meters);
        Task<bool> AssignMeterToAgentAsync(int meterId, string agentId);
        Task<IEnumerable<MeterReadDTO>> GetMetersByStatusAsync(MeterStatus status);
        Task<IEnumerable<MeterReadDTO>> GetMetersByAgentIdAsync(string agentId);
        Task<PaginatedResult<MeterReadDTO>> GetPagedMetersAsync(string? search, int? status, int pageNumber, int pageSize);
        Task<PaginatedResult<MeterReadDTO>> GetPagedMetersForAgentAsync(string agentId, string? search, int pageNumber, int pageSize);
    }
}
