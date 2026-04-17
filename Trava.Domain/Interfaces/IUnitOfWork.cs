using Trava.Core.Interfaces.Repositories;

namespace Trava.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    //IGenericRepository<Product> Products { get; }
    ITravelRepository Travel { get; }
    IItinerarySectionRepository ItinerarySection { get; }
    IItineraryActivityRepository ItineraryActivity { get; }

    //Task<int> CompleteAsync();


    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
