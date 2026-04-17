using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Linq.Expressions;
using Trava.Core.Dto;
using Trava.Core.Interfaces.Repositories;
using Trava.Domain.Entities;
using Trava.Domain.Enums;
using Trava.Infrastructure.Data;

namespace Trava.Infrastructure.Repositories;


public class TravelRepository : GenericRepository<Travel>, ITravelRepository
{
    public TravelRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Travel>> GetByStatusAsync(Status status)
    {
        return await FindAsync(t => t.Status == status);
    }

    public async Task<IEnumerable<Travel>> GetByStatusesAsync(IEnumerable<Status> statuses)
    {
        return await Queryable()
            .Where(t => statuses.Contains(t.Status))
            .ToListAsync();
    }

    public async Task<Travel> GetTravelByIdAsync(
        int travelId,
        bool includeItinerary = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = Queryable().AsNoTracking();
            //TODO: replace id to UID
            // Apply filters
            //query = query.Where(t => t.Id == travelId);

            // Conditionally include activities
            //if (includeItinerary)
            //{
                //query = query.Include(t => t.ItinerarySections.Where(a => !a.IsDeleted))
                //                    .ThenInclude(a => a.ItineraryActivity).Where(a => !a.IsDeleted);
                var projection = query
                    .Where(t => t.Id == travelId && !t.IsDeleted)
                    .Select(t => new Travel()
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        ItinerarySections = t.ItinerarySections
                                .Where(section => !section.IsDeleted)
                                .OrderBy(o => o.SortOrder)
                                .Select(section => new ItinerarySection()
                                {
                                    Id = section.Id,
                                    Title = section.Title,
                                    Description = section.Description,
                                    IsDefaultSection = section.IsDefaultSection,
                                    SortOrder = section.SortOrder,
                                    ItineraryActivity = section.ItineraryActivity
                                        .Where(activity => !activity.IsDeleted)
                                        .OrderBy(o => o.SortOrder)
                                        .Select(activity => new ItineraryActivity()
                                        {
                                            Id = activity.Id,
                                            Title = activity.Title,
                                            Description = activity.Description,
                                            Type = activity.Type,
                                            SectionId = activity.SectionId,
                                            SortOrder = activity.SortOrder,
                                        }).ToList()
                                }).ToList()
                    });


            // Execute query
            var result = await projection.FirstOrDefaultAsync();

            //var result = await query.FirstOrDefaultAsync(cancellationToken);

            return result;
        }
        catch (OperationCanceledException)
        {
            //_logger.LogWarning("Query cancelled for travel {TravelId}", travelId);
            throw;
        }
        catch (Exception ex)
        {
            //_logger.LogError(
            //    ex,
            //    "Error retrieving activity sections for travel {TravelId}",
            //    travelId);
            throw;
        }
    }


    public async Task<IEnumerable<Travel>> GetByTravelsByUserIdAsync(
         string userId,
         CancellationToken cancellationToken = default)
    {
        try
        {
            var query = Queryable().AsNoTracking();
            query = query.Where(t => t.CreatedBy == userId && !t.IsDeleted);

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

  
}
