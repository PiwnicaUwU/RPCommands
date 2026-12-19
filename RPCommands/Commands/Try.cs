using LabApi.Features.Wrappers;
using RPCommands.Handlers;

namespace RPCommands.Commands;

internal sealed class TryCommand : InternalRPCommand
{
    public override string OriginalCommand => "try";
    public override string Description => Main.Instance.Config.Commands.Try.CommandDescription;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        string formattedMessage = FormatMessage(player, message);
        DisplayHandler.DisplayMessage(player, formattedMessage, CommandRange, CommandDuration, DisplayMode);

        response = MsgSent;
        return true;
    }
    protected override string FormatMessage(Player player, string message)
    {
        var config = Main.Instance.Config.Commands.Try;

        bool isSuccess = UnityEngine.Random.Range(1, 101) <= config.SuccessChance;
        string result = isSuccess ? config.TrySuccess : config.TryFail;

        return Main.Instance.Config.FormatMessage(this, player.Nickname, message, result);
    }
}
