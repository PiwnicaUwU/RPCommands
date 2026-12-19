using LabApi.Features.Wrappers;
using RPCommands.Handlers;

namespace RPCommands.Commands;

internal sealed class DescCommand : InternalRPCommand
{
    public override string OriginalCommand => "desc";
    public override string Description => Main.Instance.Config.Commands.Desc.CommandDescription;
    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        string formattedMessage = FormatMessage(player, message);
        DisplayHandler.DisplayMessage(player, formattedMessage, CommandRange, CommandDuration, DisplayMode);

        response = MsgSent;
        return true;
    }
}
