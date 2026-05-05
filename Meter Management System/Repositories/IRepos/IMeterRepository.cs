
using Meter_Management_System.Models;
namespace Meter_Management_System.Repositories.IRepos
{
    public interface IMeterRepository : IGenericRepository<Meter>
    {
        Task AddRangeAsyncMeters(IEnumerable<Meter> meters);
        Task<IEnumerable<Meter>> GetMetersByStatusAsync(MeterStatus status);
        Task<IEnumerable<Meter>> GetMetersByAgentIdAsync(string agentId);
        Task<bool> SerialNumberExistsAsync(string serialNumber);
    }
}
