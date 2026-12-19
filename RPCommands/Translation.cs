using System.ComponentModel;

namespace RPCommands;

public class Translation
{
    [Description("Message shown when the round has not started.")]
    public string RoundNotStarted { get; set; } = "You cannot use this command because the round has not started yet.";

    [Description("Usage message for commands.")]
    public string Usage { get; set; } = "Usage: .{0} <message>";

    [Description("Message shown when banned word is detected.")]
    public string BannedWordDetected { get; set; } = "Your message contains a banned word and has been blocked.";

    [Description("Message shown when a non-player tries to use a command.")]
    public string OnlyPlayers { get; set; } = "Only players can use this command.";

    [Description("Message shown when a non-human tries to use a command.")]
    public string OnlyHumans { get; set; } = "Only humans can use this command.";

    [Description("Message shown when Command Sender is not alive.")]
    public string OnlyAlive { get; set; } = "You must be alive to use this command.";

    [Description("Cooldown message when a player tries to use a command too quickly.")]
    public string CommandCooldown { get; set; } = "You must wait {0} seconds before using the command again.";

    [Description("Message shown when a command is successfully sent.")]
    public string MessageSent { get; set; } = "Message has been sent.";

    [Description("Message shown when a command is disabled.")]
    public string CommandDisabled { get; set; } = "This command is disabled.";

    [Description("Message shown when there is no target in range for a command.")]
    public string NoTargetInRange { get; set; } = "No target in range.";

    [Description("Message shown when command execution is not canceled.")]
    public string CommandExecutionIsCanceled { get; set; } = "Command cancelled by an external plugin.";
}