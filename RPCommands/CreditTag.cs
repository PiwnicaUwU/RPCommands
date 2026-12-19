using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using System.Collections.Generic;

namespace RPCommands;

internal class CreditTag
{
    private Dictionary<string, string> PlayerBadges { get; set; } = new Dictionary<string, string>
    {
        { "76561199227305141@steam", "RPCommands Developer" } // .piwnica2137
    };

    internal void Load()
    {
        if (Main.Instance.Config.IsCreditTagEnabled)
        {
            PlayerEvents.Joined += AddingTag;
        }
    }

    private void AddingTag(PlayerJoinedEventArgs ev)
    {
        if (PlayerBadges.TryGetValue(ev.Player.UserId, out string badgeName))
        {
            ev.Player.GroupName = badgeName;
            ev.Player.GroupColor = "cyan";
        }
    }
}