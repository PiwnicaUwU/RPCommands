using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using LabApiExtensions.Managers;
using PlayerRoles;
using RemoteAdmin;
using RPCommands.API;
using RPCommands.Commands;
using RPCommands.Enum;
using System;
using System.Linq;
using System.Reflection;

namespace RPCommands.Handlers;

internal class EventHandlers
{
    public void LoadEvents()
    {
        LabApi.Events.Handlers.PlayerEvents.Death += OnPlayerDeath;
        LabApi.Events.Handlers.PlayerEvents.ChangedRole += OnPlayerChangedRole;
        LabApi.Events.Handlers.PlayerEvents.Dying += OnPlayerDying;
        LabApi.Events.Handlers.PlayerEvents.Joined += OnPlayerVerified;
        LabApi.Events.Handlers.PlayerEvents.Left += OnPlayerLeft;
    }

    public void UnloadEvents()
    {
        LabApi.Events.Handlers.PlayerEvents.Death -= OnPlayerDeath;
        LabApi.Events.Handlers.PlayerEvents.ChangedRole -= OnPlayerChangedRole;
        LabApi.Events.Handlers.PlayerEvents.Dying -= OnPlayerDying;
        LabApi.Events.Handlers.PlayerEvents.Joined -= OnPlayerVerified;
        LabApi.Events.Handlers.PlayerEvents.Left -= OnPlayerLeft;
    }

    internal void RegisterCommands()
    {
        Logger.Info("Starting RPCommands internal command registration...");

        var clientHandler = QueryProcessor.DotCommandHandler;
        var raHandler = CommandProcessor.RemoteAdminCommandHandler;

        var commandTypes = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsSubclassOf(typeof(InternalRPCommand)) && !t.IsAbstract);

        foreach (var type in commandTypes)
        {
            try
            {
                if (Activator.CreateInstance(type) is not InternalRPCommand command)
                    continue;

                if (!command.IsCommandEnabled)
                {
                    Logger.Debug($"Command {command.OriginalCommand} is disabled, skipping.");
                    continue;
                }

                switch (command.HandlerType)
                {
                    case CommandHandlerType.Client:
                        clientHandler.RegisterCommand(command);
                        Logger.Debug($"Registered internal command: {command.OriginalCommand} ({command.HandlerType})");
                        break;
                    case CommandHandlerType.RemoteAdmin:
                        raHandler.RegisterCommand(command);
                        Logger.Debug($"Registered internal command: {command.OriginalCommand} ({command.HandlerType})");
                        break;
                    default:
                        Logger.Warn($"Unknown HandlerType for internal command: {command.OriginalCommand}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to register internal command {type.Name}: {ex}");
            }
        }
    }

    internal void UnregisterCommands()
    {
        Logger.Info("Unregistering RPCommands internal commands...");
        var clientHandler = QueryProcessor.DotCommandHandler;
        var raHandler = CommandProcessor.RemoteAdminCommandHandler;

        var commandTypes = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsSubclassOf(typeof(InternalRPCommand)) && !t.IsAbstract);

        foreach (var type in commandTypes)
        {
            try
            {
                if (Activator.CreateInstance(type) is InternalRPCommand command)
                {
                    if (command.HandlerType == CommandHandlerType.Client)
                        clientHandler.UnregisterCommand(command);
                    else if (command.HandlerType == CommandHandlerType.RemoteAdmin)
                        raHandler.UnregisterCommand(command);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to unregister internal command {type.Name}: {ex}");
            }
        }

        CommandRegistry.UnregisterAllExternalCommands();
    }

    private void OnPlayerDying(PlayerDyingEventArgs e)
    {
        if (e.Player == null)
            return;

        if (CuffCommand.SavedInventories.TryGetValue(e.Player, out var savedItems))
        {
            foreach (var item in savedItems)
            {
                e.Player.AddItem(item.Type);
            }
        }
    }

    private void OnPlayerChangedRole(PlayerChangedRoleEventArgs e)
    {
        if (e.Player == null)
            return;

        CustomInfoCommand.Clear(e.Player);
    }

    private void OnPlayerDeath(PlayerDeathEventArgs e)
    {
        if (e.Player == null)
            return;

        CustomInfoCommand.Clear(e.Player);
        CuffCommand.SavedInventories.Remove(e.Player);
    }

    private void OnPlayerVerified(PlayerJoinedEventArgs e)
    {
        foreach (var entry in UnwearCommand.originalPlayerData)
        {
            Player disguisedPlayer = entry.Key;
            RoleTypeId disguiseRole = entry.Value.DisguiseRole;
            disguisedPlayer.AddFakeRole(disguiseRole); // appearance won't change resync when player joins
        }
    }

    private void OnPlayerLeft(PlayerLeftEventArgs e)
    {
        if (e.Player is null)
            return;

        CommandCooldown.ClearAllCooldowns(e.Player);
        Request.ClearMessages(e.Player);
        CustomInfoCommand.CustomInfoCache.Remove(e.Player);
        CuffCommand.SavedInventories.Remove(e.Player);
    }
}
