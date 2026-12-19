using LabApi.Features.Wrappers;
using RPCommands.Extensions;
using RPCommands.Services;

namespace RPCommands.Commands;

internal sealed class AssistCommand : InternalRPCommand
{
    public override string OriginalCommand => "assist";
    public override string Description => Main.Instance.Config.Commands.Assist.CommandDescription;
    public override bool RequireAlive => false;
    public override bool RequireRoundStarted => false;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        string displayUserId = (Main.Instance.Config.Commands.Assist.HideUserIdForDnt && player.DoNotTrack)
            ? "DNT"
            : player.UserId;

        if (Main.Instance.Config.Commands.Assist.EnableWebhook)
        {
            string webhookContent = string.Format(
                Main.Instance.Config.Commands.Assist.AssistWebhookMessageFormat,
                player.Nickname,
                displayUserId,
                player.PlayerId,
                message
            );

            _ = WebhookService.SendWebhookAsync(Main.Instance.Config.Commands.Assist.WebhookUrl, webhookContent);
        }

        foreach (var p in Player.ReadyList)
        {
            if (p.ReferenceHub.serverRoles.AdminChatPerms)
            {
                p.SendStaffMessage(FormatMessage(player, message), EncryptedChannelManager.EncryptedChannel.AdminChat);
            }
        }

        response = Main.Instance.Config.Commands.Assist.HelpRequestSent;
        return true;
    }
}