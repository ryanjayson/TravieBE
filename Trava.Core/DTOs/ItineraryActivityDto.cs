using Trava.Domain.Enums;

namespace Trava.Core.Dto;


public class ItineraryActivityDto
{
    public int? Id { get; set; }

    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; } = string.Empty;
 
    public string? Notes { get; set; } = string.Empty;

    public int? TravelId { get; set; }

    public int? SectionId { get; set; }

    public string SortOrder { get; set; } = string.Empty;

    public ActivityType? Type { get; set; }

}
