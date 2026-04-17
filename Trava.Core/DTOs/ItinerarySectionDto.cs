namespace Trava.Core.Dto;


public class ItinerarySectionDto 
{
    public int? Id { get; set; }

    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; } = string.Empty;
 
    //public string? Notes { get; set; } = string.Empty;

    public int? TravelId { get; set; }

    //public ICollection<ActivityDto> Activities { get; set; } = new List<ActivityDto>();


}
