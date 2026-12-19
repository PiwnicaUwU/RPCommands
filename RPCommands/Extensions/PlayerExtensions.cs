using LabApi.Features.Wrappers;
using PlayerRoles.Ragdolls;
using UnityEngine;

namespace RPCommands.Extensions;

public static class PlayerExtensions
{
    public static Player? GetRaycastPlayer(this Player player, float maxDistance)
    {
        var camera = player.Camera;
        if (!Physics.Raycast(camera.position, camera.forward, out var hit, maxDistance, ~(1 << 1 | 1 << 13 | 1 << 16 | 1 << 28)))
            return null;

        return Player.Get(hit.collider.gameObject);
    }

    public static Ragdoll? GetRaycastRagdoll(this Player player, float maxDistance)
    {
        var camera = player.Camera;
        if (!Physics.Raycast(camera.position, camera.forward, out var hit, maxDistance, ~(1 << 1 | 1 << 13 | 1 << 16 | 1 << 28)))
            return null;

        var basicRagdoll = hit.collider.GetComponentInParent<BasicRagdoll>();
        return basicRagdoll != null ? Ragdoll.Get(basicRagdoll) : null;
    }

    public static bool SendStaffMessage(this Player player, string message, EncryptedChannelManager.EncryptedChannel channel = EncryptedChannelManager.EncryptedChannel.AdminChat)
    {
        return player.ReferenceHub.encryptedChannelManager.TrySendMessageToClient(player.NetworkId + "!" + message, channel);
    }
}
