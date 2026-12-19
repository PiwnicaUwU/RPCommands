using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class CleanCommandSettings : CommandSettingsBase
{
    public CleanCommandSettings()
    {
        CommandName = "clean";
        CommandDescription = "Removes nearby ragdolls to tidy up the surrounding area.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
    }

    [Description("Message when no ragdoll is found nearby for the clean command.")]
    public string NoRagdollNearby { get; set; } = "There is no body nearby to clean up.";

    [Description("Message for successfully cleaning a ragdoll.")]
    public string CleanSuccess { get; set; } = "The body has been cleaned up.";
}
