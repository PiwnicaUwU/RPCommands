using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class TryCommandSettings : CommandSettingsBase
{
    public TryCommandSettings()
    {
        CommandName = "try";
        CommandDescription = "Attempts a specific action.";
        Range = 15f;
        Duration = 5f;
        Cooldown = 3f;
        Format = "<color=green>「Try」</color><color=#FFFF00>{0}</color> : tried to {1} and {2} did it!";
    }

    [Description("Determines the probability (in percent, 0-100) of the '.try' command succeeding.")]
    public int SuccessChance { get; set; } = 50;

    [Description("Text shown when try command is successful.")]
    public string TrySuccess { get; set; } = "successfully";

    [Description("Text shown when try command fails.")]
    public string TryFail { get; set; } = "unsuccessfully";
}
