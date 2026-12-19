using RPCommands.Enum;
using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class ZoneCommandSettings : CommandSettingsBase
{
    public ZoneCommandSettings()
    {
        CommandName = "zone";
        CommandDescription = "Establishes a temporary zone with defined boundaries and notifications.";
        Range = 5f;
        Duration = 30f;
        Cooldown = 10f;
        Format = "<color=green>「Zone」</color><color=#FFFF00>{0}</color> : {1}";
    }

    [Description("Defines the visual indicator used for zone notifications. Valid options are 'Hint' or 'TextToy'.")]
    public ZoneActivationMode ActivationMode { get; set; } = ZoneActivationMode.TextToy;

    [Description("The structural scale of the TextToy object representing the zone when 'TextToy' activation mode is selected.")]
    public float TextToySize { get; set; } = 5f;

    [Description("Determines how often (in seconds) the zone hint is refreshed for players inside it.")]
    public float HintTickRate { get; set; } = 0.25f;

    [Description("Message shown to the player after successfully creating a zone.")]
    public string ZoneSuccess { get; set; } = "Zone successfully created. It will disappear in {0} seconds.";
}
