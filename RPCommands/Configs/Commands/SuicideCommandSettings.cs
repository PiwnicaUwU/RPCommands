using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class SuicideCommandSettings : CommandSettingsBase
{
    public SuicideCommandSettings()
    {
        CommandName = "suicide";
        CommandDescription = "Instantly eliminates your character.";
        Range = 0f;
        Duration = 0f;
        Cooldown = 0f;
    }

    [Description("Grants SCPs the capability to use the '.suicide' command to eliminate themselves.")]
    public bool AllowScpSuicide { get; set; } = false;

    [Description("Message shown when a player successfully uses the suicide command.")]
    public string SuicideSuccess { get; set; } = "You have taken your own life.";

    [Description("Message shown on player's body after using suicide command")]
    public string DeathReason { get; set; } = "Suicide";
}
