using System;
using Trava.Domain.Enums;

namespace Trava.Core.Dto;


public class TravelDto
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Destination { get; set; }
    public string? Description { get; set; } = string.Empty;
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
    public TravelType? PrimaryType { get; set; }
    public Status? Status { get; set; }

}


public class TravelPlanDto
{
    public required TravelDto Travel { get; set; }
    public IEnumerable<TravelSectionsDto>? ItinerarySection{ get; set; }
}


public class TravelSectionsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public bool IsDefaultSection { get; set; }
    public string sortOrder { get; set; } = string.Empty;
    public IEnumerable<ItineraryActivityDto>? ItineraryActivity { get; set; }

}
