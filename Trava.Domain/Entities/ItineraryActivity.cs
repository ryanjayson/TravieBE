using Trava.Domain.Entities.Base;

namespace Trava.Domain.Entities;

public class ItineraryActivity : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }

    public TimeOnly StartTime{ get; set; }
    public TimeOnly EndTime { get; set; }

    public Enums.ActivityType Type { get; set; }
    public Enums.Status Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;

    public int SectionId { get; set; }
    public ItinerarySection Section { get; set; }
    public string SortOrder { get; set; } = string.Empty; //TODO: ADD Index

}
