using Meter_Management_System.Data;
using Meter_Management_System.Repositories.IRepos;

namespace Meter_Management_System.Repositories.Repos
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContext _context;
        public IMeterRepository Meters { get; private set; }
        public UnitOfWork(DataContext context)
        {
            _context = context;
            Meters = new MeterRepository(_context);
        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
