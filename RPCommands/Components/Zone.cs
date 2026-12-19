using DisplayKit.LabAPI.Elements;
using LabApi.Features.Wrappers;
using MEC;
using Mirror;
using RPCommands.Commands;
using RPCommands.Enum;
using RPCommands.Extensions;
using RPCommands.Handlers;
using System.Collections.Generic;

namespace RPCommands.Components;

public class Zone
{
    private CoroutineHandle _zoneTicker;
    private readonly Dictionary<Player, DisplayBox> _activeHints = [];
    public ActiveZone? ActiveZoneData { get; private set; }

    public void StartZone(ActiveZone zoneData)
    {
        ActiveZoneData = zoneData;
        ZoneCommand.ActiveZones.Add(this);
        _zoneTicker = Timing.RunCoroutine(ZoneTickCoroutine());
    }

    private IEnumerator<float> ZoneTickCoroutine()
    {
        if (ActiveZoneData is null) yield break;

        float elapsedTime = 0f;
        float tickRate = Main.Instance.Config.Commands.Zone.HintTickRate;
        bool isHintMode = Main.Instance.Config.Commands.Zone.ActivationMode == ZoneActivationMode.Hint;
        float sqrRadius = ActiveZoneData.Radius * ActiveZoneData.Radius;

        while (elapsedTime < ActiveZoneData.Duration)
        {
            if (isHintMode)
            {
                foreach (Player observer in Player.ReadyList)
                {
                    if (observer is null || observer.IsDestroyed) continue;

                    float sqrDistance = (ActiveZoneData.Position - observer.Position).sqrMagnitude;
                    bool inRange = sqrDistance <= sqrRadius && observer.IsAlive;

                    if (inRange)
                    {
                        if (!_activeHints.TryGetValue(observer, out DisplayBox? existingHint)
                            || existingHint.IsRemoved
                            || existingHint.RootCanvas.IsDestroyed)
                        {
                            DisplayBox? zoneHint = observer.AddPersistentHint(ActiveZoneData.Message);
                            if (zoneHint is not null)
                            {
                                _activeHints[observer] = zoneHint;
                            }
                        }
                    }
                    else if (_activeHints.TryGetValue(observer, out DisplayBox? activeHint))
                    {
                        observer.RemovePersistentHint(activeHint);
                        _activeHints.Remove(observer);
                    }
                }
            }

            elapsedTime += tickRate;
            yield return Timing.WaitForSeconds(tickRate);
        }

        DestroyZone();
    }

    public void DestroyZone()
    {
        if (ActiveZoneData?.ZoneToy?.gameObject is not null)
        {
            NetworkServer.Destroy(ActiveZoneData.ZoneToy.gameObject);
        }

        foreach (var (player, hint) in _activeHints)
        {
            DisplayHandler.RemovePersistentHint(player, hint);
        }

        _activeHints.Clear();
        ZoneCommand.ActiveZones.Remove(this);
    }
}