using Trava.Domain.Entities.Base;
using Trava.Domain.Enums;

namespace Trava.Domain.Entities;

public class Travel : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public DateTimeOffset? StartOrDepartureDate { get; set; }
    public DateTimeOffset? EndOrArrivalDate { get; set; }
    public string? Timezone { get; set; }
    public TravelType PrimaryType { get; set; }
    public Status Status { get; set; }
    public decimal? Budget { get; set; }
    public bool IsArchived { get; set; } = false;
    public ICollection<ItinerarySection> ItinerarySections { get; set; } = new List<ItinerarySection>();

}
