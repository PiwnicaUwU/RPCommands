using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class AssistCommandSettings : CommandSettingsBase
{
    public AssistCommandSettings()
    {
        CommandName = "assist";
        CommandDescription = "Alerts online staff members and requests immediate administrative assistance.";
        Range = 0f;
        Duration = 0f;
        Cooldown = 3f;
        Format = "<color=red>[ASSIST]</color> <color=#ffcc00>{0}</color>: {1}";
    }

    [Description("Toggles the forwarding of player assist requests to a specified Discord webhook.")]
    public bool EnableWebhook { get; set; } = false;

    [Description("Obscures the SteamID in assist Loggers for players with Do Not Track (DNT) enabled to ensure privacy.")]
    public bool HideUserIdForDnt { get; set; } = true;

    [Description("The endpoint URL for the Discord webhook designated to receive assist requests.")]
    public string WebhookUrl { get; set; } = "https://discord.com/api/webhooks/your_webhook_url_here";

    [Description("Message shown when a assist request is sent.")]
    public string HelpRequestSent { get; set; } = "Your assist request has been sent to the staff.";

    [Description("The format of the message sent to the webhook for the .assist command. {0} = Player Nickname, {1} = Player UserId, {2} = Player ID, {3} = Message")]
    public string AssistWebhookMessageFormat { get; set; } = "🚨 **Assist Request** 🚨\n\n**Player:** {0} ({1}) [ID: {2}]\n**Message:**\n```\n{3}\n```";
}
