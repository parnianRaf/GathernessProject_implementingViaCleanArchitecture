using GathernessProject_AppCore.Enums;

namespace GathernessProject_AppCore.EntityDto;

public class AddGatheringDto
{
    public DateTime? SchedulaAt { get; set; }
    public GatheringType GatheringType { get; set; }
    public string? Location { get; set; }
    public string? GatheringName { get; set; }
}