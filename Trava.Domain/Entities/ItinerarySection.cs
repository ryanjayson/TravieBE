using Trava.Domain.Entities.Base;

namespace Trava.Domain.Entities;


public class ItinerarySection : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }

    public TimeOnly? StartTime{ get; set; }
    public TimeOnly? EndTime { get; set; }

    public Enums.ActivityType Type { get; set; }
    public Enums.ActivityStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
    public bool IsDefaultSection { get; set; }

    public int TravelId { get; set; }
    public Travel Travel { get; set; }

    public string SortOrder { get; set; } = string.Empty; //TODO: ADD Index

    public ICollection<ItineraryActivity> ItineraryActivity { get; set; } = new List<ItineraryActivity>();

}
