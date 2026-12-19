using LabApi.Features.Wrappers;
using RPCommands.Enum;
using RPCommands.Handlers;

namespace RPCommands.Commands;

internal sealed class RadioCommand : InternalRPCommand
{
    public override string OriginalCommand => "radio";
    public override string Description => Main.Instance.Config.Commands.Radio.CommandDescription;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        if (!HasRadio(player))
        {
            response = Main.Instance.Config.Commands.Radio.RadioRequired;
            return false;
        }

        string formattedMessage = FormatMessage(player, message);

        foreach (Player receiver in Player.ReadyList)
        {
            if (!receiver.IsAlive || !HasRadio(receiver))
                continue;

            DisplayHandler.DisplayMessage(receiver, formattedMessage, CommandRange, CommandDuration, RPCommandsMode.Hints);
        }

        response = Main.Instance.Config.Translation.MessageSent;
        return true;
    }

    private bool HasRadio(Player player)
    {
        foreach (var item in player.Items)
        {
            if (item.Type == ItemType.Radio)
                return true;
        }
        return false;
    }
}
