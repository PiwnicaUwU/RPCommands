using LabApi.Features.Wrappers;
using System.Collections.Generic;
using UnityEngine;

namespace RPCommands.API;

public static class CommandCooldown
{
    private static readonly Dictionary<Player, Dictionary<string, float>> _cooldowns = [];

    /// <summary>
    /// Sets a cooldown for a player on a specific command.
    /// </summary>
    /// <param name="player">The player to set the cooldown for.</param>
    /// <param name="command">The command to set the cooldown on.</param>
    /// <param name="duration">The duration of the cooldown in seconds.</param>
    public static void SetCooldown(this Player player, BaseRPCommand command, float duration)
    {
        if (!_cooldowns.TryGetValue(player, out var playerCooldowns))
        {
            playerCooldowns = [];
            _cooldowns[player] = playerCooldowns;
        }

        playerCooldowns[command.Command] = Time.realtimeSinceStartup + duration;
    }

    /// <summary>
    /// Checks if a player currently has an active cooldown on a specific command.
    /// </summary>
    /// <param name="player">The player to check.</param>
    /// <param name="command">The command to check for cooldown.</param>
    /// <returns>True if cooldown is active, false otherwise.</returns>
    public static bool HasCooldown(this Player player, BaseRPCommand command)
    {
        return _cooldowns.TryGetValue(player, out var commands)
            && commands.TryGetValue(command.Command, out var endTime)
            && endTime > Time.realtimeSinceStartup;
    }

    /// <summary>
    /// Gets the remaining cooldown time for a player's command.
    /// </summary>
    /// <param name="player">The player to check.</param>
    /// <param name="command">The command to check for cooldown.</param>
    /// <returns>The remaining cooldown time in seconds. If no cooldown, returns 0.</returns>
    public static float GetRemainingCooldown(this Player player, BaseRPCommand command)
    {
        if (!_cooldowns.TryGetValue(player, out var commands) || !commands.TryGetValue(command.Command, out var endTime))
            return 0f;

        float remaining = endTime - Time.realtimeSinceStartup;
        return remaining > 0 ? remaining : 0f;
    }

    /// <summary>
    /// Clears the cooldown for a player's specific command.
    /// </summary>
    /// <param name="player">The player to clear the cooldown for.</param>
    /// <param name="command">The command to clear the cooldown for.</param>
    public static void ClearCooldown(this Player player, BaseRPCommand command)
    {
        if (_cooldowns.TryGetValue(player, out var commands))
            commands.Remove(command.Command);
    }

    /// <summary>
    /// Clears all cooldowns for a player.
    /// </summary>
    /// <param name="player">The player whose cooldowns should be cleared.</param>
    public static void ClearAllCooldowns(this Player player) => _cooldowns.Remove(player);

    /// <summary>
    /// Clears all cooldowns for all players.
    /// </summary>
    public static void ClearAllCooldowns() => _cooldowns.Clear();
}