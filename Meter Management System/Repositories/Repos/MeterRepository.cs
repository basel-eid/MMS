using Meter_Management_System.Data;
using Meter_Management_System.Repositories.IRepos;
using Meter_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Meter_Management_System.Repositories.Repos
{
    public class MeterRepository : GenericRepository<Meter>, IMeterRepository
    {

        public MeterRepository(DataContext context) : base(context)
        {
        }

        public async Task AddRangeAsyncMeters(IEnumerable<Meter> meters)
        {
            await _context.Meters.AddRangeAsync(meters);
        }

        public async Task<IEnumerable<Meter>> GetMetersByAgentIdAsync(string agentId)
        {
                return await _context.Meters
            .Where(m => m.AssignedToUserId == agentId)
            .ToListAsync();
        }

        public async Task<IEnumerable<Meter>> GetMetersByStatusAsync(MeterStatus status)
        {
                return await _context.Meters
            .Where(m => m.Status == status)
            .ToListAsync();
        }

        public async Task<bool> SerialNumberExistsAsync(string serialNumber)
        {
            return !await _context.Meters.AnyAsync(m => m.SerialNumber == serialNumber);
        }
    }
}
