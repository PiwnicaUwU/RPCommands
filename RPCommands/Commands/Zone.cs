using LabApi.Features.Wrappers;
using RPCommands.Components;
using RPCommands.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPCommands.Commands;

internal sealed class ZoneCommand : InternalRPCommand
{
    public override string OriginalCommand => "zone";
    public override string Description => Main.Instance.Config.Commands.Zone.CommandDescription;
    internal static List<Zone> ActiveZones { get; } = [];

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        string formattedMessage = Main.Instance.Config.FormatMessage(this, player.Nickname, message);

        var newZoneData = new ActiveZone
        {
            Position = player.Position,
            Radius = Main.Instance.Config.GetRange(this),
            Duration = Main.Instance.Config.GetDuration(this),
            CreatorName = player.Nickname,
            Message = formattedMessage
        };

        if (Main.Instance.Config.Commands.Zone.ActivationMode == ZoneActivationMode.TextToy)
        {
            try
            {
                Vector3 toyPosition = newZoneData.Position + (Vector3.up * 0.5f);

                LabApi.Features.Wrappers.TextToy labTextToy = LabApi.Features.Wrappers.TextToy.Create(toyPosition, Quaternion.identity);
                labTextToy.TextFormat = $"<size={Main.Instance.Config.Commands.Zone.TextToySize}>{newZoneData.Message}</size>";

                var controller = labTextToy.GameObject.AddComponent<Components.TextToy>();
                controller.InitializeStatic(labTextToy, toyPosition);

                float sqrRadius = newZoneData.Radius * newZoneData.Radius;

                foreach (Player p in Player.ReadyList.Where(p => p is not null && !p.IsDestroyed))
                {
                    if ((p.Position - newZoneData.Position).sqrMagnitude <= sqrRadius)
                    {
                        p.SendConsoleMessage(newZoneData.Message, "yellow");
                    }
                }

                newZoneData.ZoneToy = labTextToy.Base;
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to spawn Zone TextToy: {e}");
                response = "Something went wrong.";
                return false;
            }
        }

        var zoneController = new Zone();
        zoneController.StartZone(newZoneData);

        response = string.Format(Main.Instance.Config.Commands.Zone.ZoneSuccess, Mathf.RoundToInt(newZoneData.Duration));
        return true;
    }
}