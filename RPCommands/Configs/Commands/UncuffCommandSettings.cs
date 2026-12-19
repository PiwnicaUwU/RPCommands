using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class UncuffCommandSettings : CommandSettingsBase
{
    public UncuffCommandSettings()
    {
        CommandName = "uncuff";
        CommandDescription = "Frees a restrained player from their cuffs.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
    }

    [Description("Message shown when target is not cuffed")]
    public string NotCuffed { get; set; } = "{0} is not cuffed";

    [Description("Message shown when target is uncuffed")]
    public string DecuffHintTarget { get; set; } = "{0} uncuffed you";

    [Description("Message shown when player uncuff target")]
    public string DecuffSuccess { get; set; } = "you uncuffed {0}";
}
