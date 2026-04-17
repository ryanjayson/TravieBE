using Microsoft.EntityFrameworkCore;
using Trava.Core.Interfaces.Repositories;
using Trava.Infrastructure.Data;
using Trava.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Trava.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction _transaction;
    private readonly Dictionary<Type, object> _repositories = new();
    
    public ITravelRepository Travel { get; private set; }
    public IItinerarySectionRepository ItinerarySection { get; private set; }
    public IItineraryActivityRepository ItineraryActivity { get; private set; }

    public UnitOfWork(
        AppDbContext context, 
        ITravelRepository tripRepository,
        IItinerarySectionRepository itinerarySectionRepository,
        IItineraryActivityRepository itineraryActivityRepository)
    {
        _context = context;
        Travel = tripRepository;
        ItinerarySection = itinerarySectionRepository;
        ItineraryActivity = itineraryActivityRepository;
    }

    //public DbSet<T> Set<T>() where T : class
    //{
    //    return _context.Set<T>();
    //}

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await SaveChangesAsync();
            await _transaction?.CommitAsync();
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            _transaction?.Dispose();
        }
    }

    public async Task RollbackTransactionAsync()
    {
        await _transaction?.RollbackAsync();
        _transaction?.Dispose();
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context?.Dispose();
    }


}
