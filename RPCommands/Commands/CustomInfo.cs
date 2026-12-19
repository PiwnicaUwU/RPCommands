using LabApi.Features.Wrappers;
using System.Collections.Generic;
using System.Text;

namespace RPCommands.Commands;

internal sealed class CustomInfoCommand : InternalRPCommand
{
    public override string OriginalCommand => "custom-info";
    public override string Description => Main.Instance.Config.Commands.CustomInfo.CommandDescription;
    internal static Dictionary<Player, string> CustomInfoCache { get; } = [];
    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        StringBuilder sb = new();

        if (!string.IsNullOrEmpty(player.CustomInfo))
        {
            foreach (string preserved in Main.Instance.Config.Commands.CustomInfo.PreservedLines)
            {
                if (player.CustomInfo.Contains(preserved))
                {
                    sb.Append(preserved);
                }
            }
        }

        sb.Append(message);

        string msg = sb.ToString();
        int maxLength = Main.Instance.Config.Commands.CustomInfo.MaxLength;

        if (msg.Length > maxLength)
        {
            response = Main.Instance.Config.Commands.CustomInfo.CustomInfoTooLong;
            return false;
        }

        if (!Player.ValidateCustomInfo(msg, out string errorMessage))
        {
            response = errorMessage;
            return false;
        }

        CustomInfoCache[player] = msg;
        player.CustomInfo = msg;
        response = Main.Instance.Config.Commands.CustomInfo.CustomInfoSet;
        return true;
    }

    internal static void Clear(Player player)
    {
        if (CustomInfoCache.Remove(player))
            player.CustomInfo = string.Empty;
    }
}
