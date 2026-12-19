using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class RadioCommandSettings : CommandSettingsBase
{
    public RadioCommandSettings()
    {
        CommandName = "radio";
        CommandDescription = "Transmits a text-based message over the radio channel.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
        Format = "<color=green>「Radio」</color><color=#FFFF00>{0}</color> : {1}";
    }

    [Description("Message shown when a player tries to use radio command without having a radio in inventory.")]
    public string RadioRequired { get; set; } = "You must have a radio in your inventory to use this command.";
}
