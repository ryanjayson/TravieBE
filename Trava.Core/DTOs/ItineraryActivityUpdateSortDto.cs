using Trava.Domain.Enums;

namespace Trava.Core.Dto;


public class ItinerarySectionOrActivityUpdateSortDto
{
    public int Id { get; set; }
    public string? PrevSortOrder { get; set; } = string.Empty;
    public string? NextSortOrder { get; set; } = string.Empty;

}
