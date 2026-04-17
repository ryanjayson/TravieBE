using Microsoft.EntityFrameworkCore;
using Trava.Core.Interfaces.Repositories;
using Trava.Domain.Entities;
using Trava.Infrastructure.Data;

namespace Trava.Infrastructure.Repositories;

public class ItinerarySectionRepository : GenericRepository<ItinerarySection>, IItinerarySectionRepository
{
    public ItinerarySectionRepository(AppDbContext context) : base(context) { }
    public async Task<IEnumerable<ItinerarySection>> GetByTravelIdAsync(int travelId)
    {
        return await Queryable()
            .AsNoTracking()
            .Where(t => t.TravelId == travelId)
                .Include(t => t.ItineraryActivity)
           .ToListAsync();
    }
    public async Task<string?> GetLastActivityOrderBySection(int travelId)
    {
        return await Queryable()
            .AsNoTracking()
            .Where(x => x.TravelId == travelId)
            .OrderByDescending(x => x.SortOrder)
            .Select(x => x.SortOrder)
            .FirstOrDefaultAsync();
    }
}
