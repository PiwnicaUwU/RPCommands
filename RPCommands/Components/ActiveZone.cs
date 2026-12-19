namespace RPCommands.Components;

public class ActiveZone
{
    public required Vector3 Position { get; init; }
    public required float Radius { get; init; }
    public required float Duration { get; init; }
    public required string CreatorName { get; init; }
    public required string Message { get; init; }
    public AdminToys.TextToy? ZoneToy { get; set; }
}