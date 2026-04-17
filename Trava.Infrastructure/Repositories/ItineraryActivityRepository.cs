using Microsoft.EntityFrameworkCore;
using Trava.Core.Interfaces.Repositories;
using Trava.Domain.Entities;
using Trava.Domain.Interfaces;
using Trava.Infrastructure.Data;

namespace Trava.Infrastructure.Repositories;

public class ItineraryActivityRepository : GenericRepository<ItineraryActivity>, IItineraryActivityRepository
{
    public ItineraryActivityRepository(AppDbContext context) : base(context) { }

    public async Task<string?> GetLastActivityOrderBySection(int sectionId)
    {
        return await Queryable()
            .AsNoTracking()
            .Where(x => x.SectionId == sectionId)
            .OrderByDescending(x => x.SortOrder)
            .Select(x => x.SortOrder)
            .FirstOrDefaultAsync();
    }

}
