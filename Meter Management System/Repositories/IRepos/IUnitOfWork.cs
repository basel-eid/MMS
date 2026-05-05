namespace Meter_Management_System.Repositories.IRepos
{
    public interface IUnitOfWork : IDisposable
    {
        IMeterRepository Meters { get; } 
        Task<int> CompleteAsync();
    }
}
