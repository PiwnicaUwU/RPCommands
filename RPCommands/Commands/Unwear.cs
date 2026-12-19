using LabApi.Features.Wrappers;
using LabApiExtensions.Managers;
using MEC;
using PlayerRoles;
using System;
using System.Collections.Generic;

namespace RPCommands.Commands;

internal sealed class UnwearCommand : InternalRPCommand
{
    public override string OriginalCommand => "unwear";
    public override string Description => Main.Instance.Config.Commands.Unwear.CommandDescription;
    public override bool AllowNoArguments => true;
    internal static readonly Dictionary<Player, OriginalPlayerData> originalPlayerData = [];
    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        if (player.IsSCP)
        {
            response = Main.Instance.Config.Commands.Unwear.ScpCantUnwear;
            return false;
        }

        if (!IsPlayerWearing(player))
        {
            response = Main.Instance.Config.Commands.Unwear.NotDisguised;
            return false;
        }

        if (RemoveDisguise(player))
        {
            response = Main.Instance.Config.Commands.Unwear.Unwore;
            return true;
        }

        response = Main.Instance.Config.Commands.Unwear.UnworeFailure;
        return false;
    }

    private bool RemoveDisguise(Player player)
    {
        try
        {
            if (!originalPlayerData.TryGetValue(player, out var originalData))
                return false;

            var currentPosition = player.Position;
            var wearMode = Main.Instance.Config.Commands.Wear.Mode;

            if (wearMode == Enum.WearMode.RoleChange)
            {
                Timing.CallDelayed(0.1f, () =>
                {
                    if (player == null || player.IsDestroyed) return;

                    player.SetRole(originalData.OriginalRole, flags: RoleSpawnFlags.None);
                    Timing.CallDelayed(0.05f, () =>
                    {
                        if (player == null || player.IsDestroyed) return;

                        player.Position = currentPosition;
                        player.DisplayName = originalData.OriginalNickname;
                    });
                });
            }
            else if (wearMode == Enum.WearMode.ModelChange)
            {
                Timing.CallDelayed(0.1f, () =>
                {
                    if (player == null || player.IsDestroyed) return;

                    player.AddFakeRole(originalData.OriginalRole);
                    player.DisplayName = originalData.OriginalNickname;
                });
            }
            else
            {
                Logger.Warn($"Invalid WearMode {wearMode} in config. Please use rolechange or modelchange.");
                player.SendConsoleMessage("An error occurred while trying to unwear the disguise. Contact server staff.", "red");
                return false;
            }

            originalPlayerData.Remove(player);
            player.SendBroadcast(Main.Instance.Config.Commands.Unwear.DisguiseRemoved, 5);

            return true;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in UnwearCommand.RemoveDisguise: {ex}");
            return false;
        }
    }

    public static void SaveOriginalPlayerData(Player player, RoleTypeId originalRole, string originalNickname, RoleTypeId disguiseRole)
    {
        originalPlayerData[player] = new OriginalPlayerData(originalRole, originalNickname, disguiseRole);
    }

    public static void ClearPlayerData(Player player) => originalPlayerData.Remove(player);

    public static bool IsPlayerWearing(Player player) => originalPlayerData.ContainsKey(player);
}

public readonly record struct OriginalPlayerData(
    RoleTypeId OriginalRole,
    string OriginalNickname,
    RoleTypeId DisguiseRole
);