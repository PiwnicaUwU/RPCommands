using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using LabApiExtensions.Managers;
using MEC;
using PlayerRoles;
using RPCommands.Extensions;
using System;

namespace RPCommands.Commands;

internal sealed class WearCommand : InternalRPCommand
{
    public override string OriginalCommand => "wear";
    public override string Description => Main.Instance.Config.Commands.Wear.CommandDescription;
    public override bool AllowNoArguments => true;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        if (player.IsSCP)
        {
            response = Main.Instance.Config.Commands.Wear.ScpCantwear;
            return false;
        }

        var nearestRagdoll = FindNearestRagdoll(player, out string failReason);
        if (nearestRagdoll == null)
        {
            response = failReason;
            return false;
        }

        if (WearDeadPlayer(player, nearestRagdoll))
        {
            response = Main.Instance.Config.Commands.Wear.Wore;
            return true;
        }

        response = Main.Instance.Config.Commands.Wear.WoreFailure;
        return false;
    }

    private Ragdoll? FindNearestRagdoll(Player player, out string reason)
    {
        reason = Main.Instance.Config.Commands.Wear.NoDeadBodyFound;

        var targetRagdoll = player.GetRaycastRagdoll(3f);
        if (targetRagdoll == null)
            return null;

        if (targetRagdoll.Role.IsScp())
        {
            reason = Main.Instance.Config.Commands.Wear.ScpClothesNotAllowed;
            return null;
        }

        return targetRagdoll;
    }

    private bool WearDeadPlayer(Player player, Ragdoll ragdollToWear)
    {
        try
        {
            var ragdollData = ragdollToWear.Base.NetworkInfo;
            if (ragdollData.OwnerHub == null) return false;

            var originalPosition = player.Position;
            var originalRole = player.Role;
            var originalNickname = player.Nickname;
            var disguiseRole = ragdollData.RoleType;
            var wearMode = Main.Instance.Config.Commands.Wear.Mode;

            UnwearCommand.SaveOriginalPlayerData(player, originalRole, originalNickname, disguiseRole);

            string newNickname = string.Format(
                Main.Instance.Config.Commands.Wear.NicknameFormat,
                ragdollData.OwnerHub.nicknameSync.MyNick,
                originalNickname
            );

            if (wearMode == Enum.WearMode.RoleChange)
            {
                player.SetRole(ragdollData.RoleType, flags: RoleSpawnFlags.None);
                Timing.CallDelayed(0.05f, () =>
                {
                    player.Position = originalPosition;
                    player.DisplayName = newNickname;
                });
            }
            else if (wearMode == Enum.WearMode.ModelChange)
            {
                player.AddFakeRole(ragdollData.RoleType);
                player.DisplayName = newNickname;
            }

            ragdollToWear.Destroy();

            float disguiseDuration = Main.Instance.Config.Commands.Wear.WearDuration;
            if (disguiseDuration >= 0f)
            {
                Timing.CallDelayed(disguiseDuration, () =>
                {
                    if (player == null || player.IsDestroyed)
                    {
                        UnwearCommand.ClearPlayerData(player);
                        return;
                    }

                    var revertPosition = player.Position;

                    if (wearMode == Enum.WearMode.RoleChange && player.Role == ragdollData.RoleType)
                    {
                        player.SetRole(originalRole);
                        Timing.CallDelayed(0.2f, () =>
                        {
                            player.Position = revertPosition;
                            player.DisplayName = originalNickname;
                        });
                    }
                    else if (wearMode == Enum.WearMode.ModelChange)
                    {
                        player.AddFakeRole(originalRole);
                        player.DisplayName = originalNickname;
                    }

                    UnwearCommand.ClearPlayerData(player);
                    player.SendBroadcast(Main.Instance.Config.Commands.Wear.DisguiseWornOff, 7);
                });
            }
            return true;
        }
        catch (Exception)
        {
            UnwearCommand.ClearPlayerData(player);
            return false;
        }
    }
}