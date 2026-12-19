using RPCommands.API;
using RPCommands.Configs;
using RPCommands.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace RPCommands;

internal class Config
{
    [Description("Debug Logs if needed")]
    public bool DebugLogs { get; set; } = false;
    [Description("Enables or disables the in-game credit tag for the plugin's author.")]
    public bool IsCreditTagEnabled { get; set; } = true;

    [Description("Specifies how RP messages are displayed. Options: Hints, TextToys, Both")]
    public RPCommandsMode DisplayMode { get; set; } = RPCommandsMode.Both;

    [Description("Specifies the type of hints to use from HSM. Options: Dynamic, Normal")]
    public HintType HintType { get; set; } = HintType.Dynamic;

    [Description("The height at which the TextToy should appear above the player's head.")]
    public float TextToyHeightOffset { get; set; } = 1.1f;

    [Description("TextToy rotation smoothness. Lower value = greater smoothness at the cost of higher server load.")]
    public float TextToyTickRate { get; set; } = 0.067f;

    [Description("The font size for the TextToy.")]
    public float TextToySize { get; set; } = 3f;

    [Description("List of banned words. Messages containing any of these words will be blocked. It is recommended to not delete 'size'")]
    public List<string> BannedWords { get; set; } =
    [
        "size",
        "<size>"
    ];

    [Description("If false, SCPs will not be able to use RPCommands.")]
    public bool AllowScpToUseCommands { get; set; } = false;

    [Description("If true, sender will see a console message with the command they used if it's shown to others.")]
    public bool ShowCommandInSenderConsole { get; set; } = true;

    [Description("If true, spectators of players who are within range of the command will also see the hint.")]
    public bool ShowHintsToSpectatorsOfReceivers { get; set; } = true;
    [Description("Position and appearance settings for DK.")]
    public DisplaySettings Display { get; set; } = new();

    [Description("Enable or disable specific commands")]
    public EnabledCommands EnabledCommands { get; set; } = new();

    [Description("Command specific settings")]
    public CommandsSettings Commands { get; set; } = new();

    public Translation Translation { get; set; } = new();

    public bool IsCommandEnabled(string command) => command.ToLower() switch
    {
        "me" => EnabledCommands.Me,
        "do" => EnabledCommands.Do,
        "look" => EnabledCommands.Look,
        "ooc" => EnabledCommands.Ooc,
        "try" => EnabledCommands.Try,
        "desc" => EnabledCommands.Desc,
        "custom-info" => EnabledCommands.CustomInfo,
        "assist" => EnabledCommands.Assist,
        "radio" => EnabledCommands.Radio,
        "wear" => EnabledCommands.Wear,
        "punch" => EnabledCommands.Punch,
        "clean" => EnabledCommands.Clean,
        "heal" => EnabledCommands.Heal,
        "cuff" => EnabledCommands.Cuff,
        "uncuff" => EnabledCommands.Uncuff,
        "name" => EnabledCommands.Name,
        "zone" => EnabledCommands.Zone,
        "unwear" => EnabledCommands.Unwear,
        "suicide" => EnabledCommands.Suicide,
        _ => false
    };

    public float GetRange(BaseRPCommand command) => GetSettings(command).Range;
    public float GetDuration(BaseRPCommand command) => GetSettings(command).Duration;
    public float GetCooldown(BaseRPCommand command) => GetSettings(command).Cooldown;

    public string FormatMessage(BaseRPCommand command, params object[] args) => string.Format(GetSettings(command).Format, args);

    public CommandSettingsBase GetSettings(BaseRPCommand command)
    {
        string commandName = command is InternalRPCommand internalCmd ? internalCmd.OriginalCommand : command.Command;

        return commandName.ToLower() switch
        {
            "me" => Commands.Me,
            "do" => Commands.Do,
            "look" => Commands.Look,
            "ooc" => Commands.Ooc,
            "try" => Commands.Try,
            "desc" => Commands.Desc,
            "assist" => Commands.Assist,
            "custom-info" => Commands.CustomInfo,
            "radio" => Commands.Radio,
            "wear" => Commands.Wear,
            "punch" => Commands.Punch,
            "clean" => Commands.Clean,
            "heal" => Commands.Heal,
            "cuff" => Commands.Cuff,
            "uncuff" => Commands.Uncuff,
            "name" => Commands.Name,
            "zone" => Commands.Zone,
            "unwear" => Commands.Unwear,
            "suicide" => Commands.Suicide,
            _ => throw new ArgumentException("Invalid command", nameof(command))
        };
    }
}