using DisplayKit.Enums;
using DisplayKit.LabAPI;
using DisplayKit.LabAPI.Animation;
using DisplayKit.LabAPI.Elements;
using DisplayKit.LabAPI.Styling;
using LabApi.Features.Wrappers;
using MEC;
using Mirror;
using RPCommands.API;
using RPCommands.API.PlayerEvents;
using RPCommands.Configs;
using RPCommands.Enum;
using RPCommands.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TextToy = RPCommands.Components.TextToy;

namespace RPCommands.Handlers;

public static class DisplayHandler
{
    private const float EnterDuration = 0.22f;
    private const float ExitDuration = 0.24f;
    private const float RefreshNudgeDuration = 0.18f;
    private const float MaxCooldownDisplayDuration = 3.5f;

    private const string MotionChannel = "rp_motion";
    private const string TimerChannel = "rp_timer";
    private const string AccentChannel = "rp_accent";

    private static readonly DisplaySettings FallbackSettings = new();

    private static readonly Color DefaultBarFlash = UiColor.White(0.95f);
    private static readonly Color DefaultBarBase = UiColor.White(0.45f);
    private static readonly Color DefaultBarEnd = UiColor.White(0.18f);

    private static readonly Color ZoneBarFlash = UiColor.AccentAmber.WithAlpha(1f);
    private static readonly Color ZoneBarBase = UiColor.AccentAmber.WithAlpha(0.75f);
    private static readonly Color ZoneBarEnd = UiColor.AccentAmber.WithAlpha(0.28f);

    private static readonly Color CooldownBarFlash = UiColor.AccentRed.WithAlpha(1f);
    private static readonly Color CooldownBarBase = UiColor.AccentRed.WithAlpha(0.80f);
    private static readonly Color CooldownBarEnd = UiColor.AccentRed.WithAlpha(0.35f);

    private enum HorizontalSide
    {
        Left,
        Center,
        Right
    }

    private readonly record struct LayoutProfile(
        HorizontalSide Side,
        Align ContainerAlign,
        TextAnchor TextAlign,
        bool IsHorizontalBar,
        Vector2 EnterOffset,
        Vector2 ExitOffset,
        Vector2 NudgeOffset);

    private sealed class MessageEntry(DisplayBox root, DisplayBox timerFill)
    {
        public readonly DisplayBox Root = root;
        public readonly DisplayBox TimerFill = timerFill;
    }

    private sealed class PlayerHud(
        DisplayCanvas canvas,
        LayoutProfile layout,
        DisplayBox dynamicContainer,
        MessageEntry normalEntry,
        DisplayText normalText,
        DisplayBox persistentContainer,
        MessageEntry cooldownEntry,
        DisplayText cooldownText)
    {
        public readonly DisplayCanvas Canvas = canvas;
        public readonly LayoutProfile Layout = layout;
        public readonly DisplayBox DynamicContainer = dynamicContainer;
        public readonly MessageEntry NormalEntry = normalEntry;
        public readonly DisplayText NormalText = normalText;
        public readonly DisplayBox PersistentContainer = persistentContainer;
        public readonly MessageEntry CooldownEntry = cooldownEntry;
        public readonly DisplayText CooldownText = cooldownText;
        public readonly List<MessageEntry> DynamicEntries = [];
        public readonly List<MessageEntry> PersistentEntries = [];
        public int NormalVersion;
        public bool IsNormalVisible;
        public int CooldownVersion;
        public bool IsCooldownVisible;
    }

    private static readonly Dictionary<Player, PlayerHud> ActiveHuds = [];

    private static DisplaySettings Settings => Main.Instance?.Config?.Display ?? FallbackSettings;

    public static void DisplayMessage(Player sender, string message, float range, float duration, RPCommandsMode displayMode)
    {
        switch (displayMode)
        {
            case RPCommandsMode.None:
                break;

            case RPCommandsMode.Hints:
                HintToNearbyPlayers(sender, message, range, duration);
                break;

            case RPCommandsMode.TextToys:
                SpawnTextToyForSender(sender, message, range, duration, true);

                if (Main.Instance.Config.ShowHintsToSpectatorsOfReceivers)
                    SendHintToSpectatorsOfNearbyPlayers(sender, message, range, duration);
                break;

            case RPCommandsMode.Both:
                HintToNearbyPlayers(sender, message, range, duration);
                SpawnTextToyForSender(sender, message, range, duration, false);
                break;
        }
    }

    private static void SpawnTextToyForSender(Player sender, string message, float range, float duration, bool showInConsole)
    {
        try
        {
            if (showInConsole && Main.Instance.Config.ShowCommandInSenderConsole)
            {
                float sqrRange = range * range;
                foreach (Player player in Player.ReadyList)
                {
                    if (player is null || player.IsDestroyed) continue;
                    if ((player.Position - sender.Position).sqrMagnitude > sqrRange) continue;

                    var receivingArgs = new PlayerReceivingRpCommandEventArgs(sender, player, message);
                    Events.OnReceivingRpCommand(receivingArgs);

                    if (!receivingArgs.IsAllowed) continue;

                    player.SendConsoleMessage($"{message}", "yellow");
                }
            }

            Vector3 spawnPosition = sender.Position + (Vector3.up * Main.Instance.Config.TextToyHeightOffset);
            Quaternion spawnRotation = sender.GameObject.transform.rotation;

            LabApi.Features.Wrappers.TextToy labTextToy = LabApi.Features.Wrappers.TextToy.Create(spawnPosition, spawnRotation);

            labTextToy.TextFormat = $"<size={Main.Instance.Config.TextToySize}>{message}</size>";

            TextToy controller = labTextToy.GameObject.AddComponent<TextToy>();
            controller.Initialize(sender, labTextToy, Main.Instance.Config.TextToyHeightOffset);
            sender.Connection.Send(new ObjectDestroyMessage { netId = labTextToy.Base.netId });

            Timing.CallDelayed(duration, () =>
            {
                if (controller != null)
                {
                    controller.DestroyToy();
                }
            });
        }
        catch (Exception e)
        {
            Logger.Error($"Failed to spawn TextToy: {e}");
        }
    }

    private static void HintToNearbyPlayers(Player sender, string message, float range, float duration)
    {
        bool showInConsole = Main.Instance.Config.ShowCommandInSenderConsole;
        foreach (Player player in Player.ReadyList.Where(p => p != sender && Vector3.Distance(p.Position, sender.Position) <= range))
        {
            var receivingArgs = new PlayerReceivingRpCommandEventArgs(sender, player, message);
            Events.OnReceivingRpCommand(receivingArgs);

            if (!receivingArgs.IsAllowed)
                continue;

            string targetSpecificMessage = receivingArgs.Message;

            SendHint(player, targetSpecificMessage, duration);
            if (showInConsole)
            {
                player.SendConsoleMessage($"{targetSpecificMessage}", "yellow");
            }
        }

        SendHint(sender, message, duration);

        if (showInConsole)
        {
            sender.SendConsoleMessage($"{message}", "yellow");
        }
    }

    private static void SendHintToSpectatorsOfNearbyPlayers(Player sender, string message, float range, float duration)
    {
        HashSet<Player> spectatorsToSend = [];

        foreach (Player playerInRange in Player.ReadyList.Where(p => Vector3.Distance(p.Position, sender.Position) <= range))
        {
            foreach (Player spectator in playerInRange.CurrentSpectators)
            {
                if (!spectator.IsDestroyed)
                {
                    spectatorsToSend.Add(spectator);
                }
            }
        }

        foreach (Player spectator in spectatorsToSend)
        {
            ShowRPHintToViewer(spectator, message, duration);
        }
    }

    public static void SendHint(Player player, string message, float duration)
    {
        ShowRPHintToViewer(player, message, duration);

        if (Main.Instance.Config.ShowHintsToSpectatorsOfReceivers)
        {
            foreach (Player observer in player.CurrentSpectators)
            {
                if (observer.IsDestroyed) continue;

                ShowRPHintToViewer(observer, message, duration);
            }
        }
    }

    public static void ShowCooldownHint(Player player, string commandName, float remainingSeconds, float totalCooldown)
    {
        if (!Settings.ShowCooldownHint || player is null || player.IsDestroyed || remainingSeconds <= 0f)
            return;

        PlayerHud? hud = GetOrCreateHud(player);
        if (hud is null)
            return;

        int version = ++hud.CooldownVersion;
        bool wasVisible = hud.IsCooldownVisible;
        hud.IsCooldownVisible = true;

        CancelEntryAnimations(hud.CooldownEntry);

        float safeTotal = Mathf.Max(totalCooldown, remainingSeconds, 0.1f);
        float displayDuration = Mathf.Clamp(remainingSeconds, 0.25f, MaxCooldownDisplayDuration);
        float startRatio = Mathf.Clamp01(remainingSeconds / safeTotal);
        int lastSeconds = Mathf.CeilToInt(remainingSeconds);
        Vector2 enterOffset = hud.Layout.EnterOffset * 0.78f;

        using (hud.Canvas.Batch())
        {
            hud.CooldownText.Text($".{commandName} · {lastSeconds}s");
            hud.CooldownEntry.Root.Collapsed(false);
            SetTimerFillProgress(hud.CooldownEntry.TimerFill, hud.Layout.IsHorizontalBar, startRatio);
            hud.CooldownEntry.TimerFill.Background(CooldownBarFlash);

            if (!wasVisible)
            {
                hud.CooldownEntry.Root
                    .Opacity(0f)
                    .Translate(enterOffset.x.PxLength(), enterOffset.y.PxLength());
            }
            else
            {
                hud.CooldownEntry.Root.Opacity(1f);
            }
        }

        if (wasVisible)
            AnimateShake(hud.CooldownEntry.Root);
        else
            AnimateEnter(hud.CooldownEntry.Root, enterOffset, duration: 0.18f);

        float flashDuration = Mathf.Min(0.28f, displayDuration * 0.35f);
        if (flashDuration > 0.02f)
        {
            DisplayAnimator.Tween(
                hud.CooldownEntry.TimerFill,
                AccentChannel,
                flashDuration,
                t =>
                {
                    if (hud.CooldownEntry.TimerFill.IsRemoved || hud.Canvas.IsDestroyed)
                        return;

                    hud.CooldownEntry.TimerFill.Background(Color.Lerp(CooldownBarFlash, CooldownBarBase, t));
                },
                Easing.EaseOutCubic);
        }

        DisplayAnimator.Tween(
            hud.CooldownEntry.TimerFill,
            TimerChannel,
            displayDuration,
            t =>
            {
                if (hud.CooldownVersion != version || hud.CooldownEntry.TimerFill.IsRemoved || hud.Canvas.IsDestroyed)
                    return;

                float currentRemaining = Mathf.Max(0f, remainingSeconds - (t * displayDuration));
                float ratio = Mathf.Clamp01(currentRemaining / safeTotal);
                int secs = Mathf.Max(1, Mathf.CeilToInt(currentRemaining));

                using (hud.Canvas.Batch())
                {
                    SetTimerFillProgress(hud.CooldownEntry.TimerFill, hud.Layout.IsHorizontalBar, ratio);

                    if (secs != lastSeconds)
                    {
                        lastSeconds = secs;
                        hud.CooldownText.Text($".{commandName} · {secs}s");
                    }

                    if (t > 0.75f)
                    {
                        float endProgress = (t - 0.75f) / 0.25f;
                        hud.CooldownEntry.TimerFill.Background(Color.Lerp(CooldownBarBase, CooldownBarEnd, endProgress));
                    }
                }
            },
            Easing.Linear,
            () =>
            {
                if (hud.CooldownVersion != version || hud.Canvas.IsDestroyed)
                    return;

                hud.IsCooldownVisible = false;
                AnimateExit(hud.CooldownEntry.Root, hud.Layout.ExitOffset, removeOnComplete: false, () =>
                {
                    if (hud.CooldownVersion == version && !hud.CooldownEntry.Root.IsRemoved && !hud.Canvas.IsDestroyed)
                        hud.CooldownEntry.Root.Collapsed(true);
                });
            });
    }

    private static void ShowRPHintToViewer(Player viewer, string message, float duration, float? fontSize = null)
    {
        if (viewer is null || viewer.IsDestroyed)
            return;

        float safeDuration = Mathf.Max(0.15f, duration);
        float resolvedFontSize = fontSize ?? Mathf.Max(8f, Settings.FontSize);

        switch (Main.Instance.Config.HintType)
        {
            case HintType.Normal:
                ShowNormalHint(viewer, message, safeDuration, resolvedFontSize);
                break;

            case HintType.Dynamic:
            default:
                ShowDynamicHint(viewer, message, safeDuration, resolvedFontSize);
                break;
        }
    }

    private static void ShowDynamicHint(Player viewer, string message, float duration, float fontSize)
    {
        PlayerHud? hud = GetOrCreateHud(viewer);
        if (hud is null)
            return;

        int maxMessages = Math.Max(1, Settings.MaxDynamicMessages);
        MessageEntry entry;

        using (hud.Canvas.Batch())
        {
            while (hud.DynamicEntries.Count >= maxMessages)
            {
                MessageEntry oldest = hud.DynamicEntries[0];
                hud.DynamicEntries.RemoveAt(0);
                CancelEntryAnimations(oldest);
                if (!oldest.Root.IsRemoved)
                    oldest.Root.Remove();
            }

            entry = CreateMessageEntry(hud.DynamicContainer, hud.Layout, message, fontSize, DefaultBarFlash, out _);
        }

        hud.DynamicEntries.Add(entry);
        AnimateEnter(entry.Root, hud.Layout.EnterOffset);
        AnimateTimerBar(
            entry.TimerFill,
            hud.Layout.IsHorizontalBar,
            duration,
            DefaultBarFlash,
            DefaultBarBase,
            DefaultBarEnd,
            onComplete: () =>
            {
                if (entry.Root.IsRemoved || entry.Root.RootCanvas.IsDestroyed)
                {
                    hud.DynamicEntries.Remove(entry);
                    return;
                }

                AnimateExit(entry.Root, hud.Layout.ExitOffset, removeOnComplete: true, () => hud.DynamicEntries.Remove(entry));
            });
    }

    private static void ShowNormalHint(Player viewer, string message, float duration, float fontSize)
    {
        PlayerHud? hud = GetOrCreateHud(viewer);
        if (hud is null)
            return;

        int version = ++hud.NormalVersion;
        bool wasVisible = hud.IsNormalVisible;
        hud.IsNormalVisible = true;

        CancelEntryAnimations(hud.NormalEntry);

        using (hud.Canvas.Batch())
        {
            hud.NormalText
                .Text(message)
                .FontSize(fontSize);

            hud.NormalEntry.Root.Collapsed(false);

            if (!wasVisible)
            {
                hud.NormalEntry.Root
                    .Opacity(0f)
                    .Translate(hud.Layout.EnterOffset.x.PxLength(), hud.Layout.EnterOffset.y.PxLength());
            }
            else
            {
                hud.NormalEntry.Root.Opacity(1f);
            }
        }

        if (wasVisible)
            AnimateNudge(hud.NormalEntry.Root, hud.Layout.NudgeOffset);
        else
            AnimateEnter(hud.NormalEntry.Root, hud.Layout.EnterOffset);

        AnimateTimerBar(
            hud.NormalEntry.TimerFill,
            hud.Layout.IsHorizontalBar,
            duration,
            DefaultBarFlash,
            DefaultBarBase,
            DefaultBarEnd,
            onComplete: () =>
            {
                if (hud.NormalVersion != version || hud.NormalEntry.Root.IsRemoved || hud.Canvas.IsDestroyed)
                    return;

                hud.IsNormalVisible = false;
                AnimateExit(hud.NormalEntry.Root, hud.Layout.ExitOffset, removeOnComplete: false, () =>
                {
                    if (hud.NormalVersion == version && !hud.NormalEntry.Root.IsRemoved && !hud.Canvas.IsDestroyed)
                        hud.NormalEntry.Root.Collapsed(true);
                });
            });
    }

    public static DisplayBox? AddPersistentHint(
        this Player player,
        string message,
        float? fontSize = null,
        float? remainingDuration = null,
        float? totalDuration = null)
    {
        PlayerHud? hud = GetOrCreateHud(player);
        if (hud is null)
            return null;

        float resolvedFontSize = fontSize ?? Mathf.Max(8f, Settings.FontSize);
        float startRatio = (remainingDuration.HasValue && totalDuration.HasValue && totalDuration.Value > 0f)
            ? Mathf.Clamp01(remainingDuration.Value / totalDuration.Value)
            : 1f;

        MessageEntry entry;
        using (hud.Canvas.Batch())
        {
            entry = CreateMessageEntry(hud.PersistentContainer, hud.Layout, message, resolvedFontSize, ZoneBarFlash, out _);
            SetTimerFillProgress(entry.TimerFill, hud.Layout.IsHorizontalBar, startRatio);
        }

        hud.PersistentEntries.Add(entry);
        AnimateEnter(entry.Root, hud.Layout.EnterOffset);

        if (remainingDuration.HasValue && remainingDuration.Value > 0.1f)
        {
            AnimateTimerBar(
                entry.TimerFill,
                hud.Layout.IsHorizontalBar,
                remainingDuration.Value,
                ZoneBarFlash,
                ZoneBarBase,
                ZoneBarEnd,
                startRatio: startRatio);
        }
        else
        {
            DisplayAnimator.Tween(
                entry.TimerFill,
                AccentChannel,
                0.35f,
                t =>
                {
                    if (entry.TimerFill.IsRemoved || entry.TimerFill.RootCanvas.IsDestroyed)
                        return;

                    entry.TimerFill.Background(Color.Lerp(ZoneBarFlash, ZoneBarBase, t));
                },
                Easing.EaseOutCubic);
        }

        return entry.Root;
    }

    public static void RemovePersistentHint(this Player player, DisplayBox? hint)
    {
        if (hint is null || hint.IsRemoved || hint.RootCanvas.IsDestroyed)
            return;

        Vector2 exitOffset = ResolveLayout(Settings.Anchor).ExitOffset;

        if (player is not null && ActiveHuds.TryGetValue(player, out PlayerHud? hud))
        {
            exitOffset = hud.Layout.ExitOffset;
            int idx = hud.PersistentEntries.FindIndex(e => ReferenceEquals(e.Root, hint));
            if (idx >= 0)
            {
                CancelEntryAnimations(hud.PersistentEntries[idx]);
                hud.PersistentEntries.RemoveAt(idx);
            }
        }
        else
        {
            DisplayAnimator.CancelAll(hint);
            if (hint.Tag is DisplayBox timerFill)
                DisplayAnimator.CancelAll(timerFill);
        }

        AnimateExit(hint, exitOffset, removeOnComplete: true);
    }

    public static void ClearPlayer(Player player)
    {
        if (player is null)
            return;

        if (!ActiveHuds.Remove(player, out PlayerHud? hud))
            return;

        DestroyHud(hud);
    }

    public static void ClearAll()
    {
        PlayerHud[] huds = [.. ActiveHuds.Values];
        ActiveHuds.Clear();

        foreach (PlayerHud hud in huds)
        {
            DestroyHud(hud);
        }
    }

    private static PlayerHud? GetOrCreateHud(Player player)
    {
        if (player is null || player.IsDestroyed)
            return null;

        if (ActiveHuds.TryGetValue(player, out PlayerHud? existing) && !existing.Canvas.IsDestroyed)
            return existing;

        DisplaySettings cfg = Settings;
        LayoutProfile layout = ResolveLayout(cfg.Anchor);
        StyleLength offsetX = cfg.UsePercentOffsets ? cfg.OffsetX.Percent() : cfg.OffsetX.Px();
        StyleLength offsetY = cfg.UsePercentOffsets ? cfg.OffsetY.Percent() : cfg.OffsetY.Px();
        float bgAlpha = Mathf.Clamp01(cfg.BackgroundOpacity);
        float maxWidth = Mathf.Max(120f, cfg.MaxWidth);
        float fontSize = Mathf.Max(8f, cfg.FontSize);

        DisplayBox dynamicContainer = null!;
        DisplayBox normalRoot = null!;
        DisplayBox normalTimerFill = null!;
        DisplayText normalText = null!;
        DisplayBox persistentContainer = null!;
        DisplayBox cooldownRoot = null!;
        DisplayBox cooldownTimerFill = null!;
        DisplayText cooldownText = null!;

        DisplayCanvas canvas = DisplayKitService.CreateFor(player, c => c
            .WithSortOrder(cfg.SortOrder)
            .FullScreen()
            .WithBox(root => root
                .Anchor(cfg.Anchor, offsetX, offsetY)
                .Column()
                .AlignItems(layout.ContainerAlign)
                .MaxWidth(maxWidth.Px())
                .WithBox(out dynamicContainer, col => col
                    .Column()
                    .AlignItems(layout.ContainerAlign))
                .WithBox(out normalRoot, box =>
                {
                    ConfigureMessageBox(box, layout, bgAlpha, compact: false);
                    box.Opacity(0f).Collapsed(true);
                    AddTimerRail(box, layout, UiColor.White(0.10f), DefaultBarBase, out normalTimerFill);
                    box.WithText(out normalText, string.Empty, t => t
                        .Font(FontType.RobotoRegular)
                        .FontSize(fontSize)
                        .Color(Color.white)
                        .TextAlign(layout.TextAlign)
                        .TextWrap(WhiteSpace.Normal)
                        .TextShadow(1f, 1f, 2f, UiColor.Black(0.75f)));
                })
                .WithBox(out persistentContainer, col => col
                    .Column()
                    .AlignItems(layout.ContainerAlign))
                .WithBox(out cooldownRoot, box =>
                {
                    ConfigureMessageBox(box, layout, Mathf.Clamp01(bgAlpha + 0.05f), compact: true);
                    box.MarginTop(6.Px()).Opacity(0f).Collapsed(true);
                    AddTimerRail(box, layout, UiColor.AccentRed.WithAlpha(0.15f), CooldownBarBase, out cooldownTimerFill);
                    box.WithText(out cooldownText, string.Empty, t => t
                        .Font(FontType.RobotoMedium)
                        .FontSize(Mathf.Max(11f, fontSize - 2f))
                        .Color(UiColor.White(0.92f))
                        .TextAlign(layout.TextAlign)
                        .TextShadow(1f, 1f, 2f, UiColor.Black(0.75f)));
                })));

        normalRoot.Tag = normalTimerFill;
        cooldownRoot.Tag = cooldownTimerFill;

        PlayerHud hud = new(
            canvas,
            layout,
            dynamicContainer,
            new MessageEntry(normalRoot, normalTimerFill),
            normalText,
            persistentContainer,
            new MessageEntry(cooldownRoot, cooldownTimerFill),
            cooldownText);

        ActiveHuds[player] = hud;

        canvas.OnDestroyed += _ =>
        {
            if (ActiveHuds.TryGetValue(player, out PlayerHud? current) && ReferenceEquals(current, hud))
                ActiveHuds.Remove(player);
        };

        return hud;
    }

    private static MessageEntry CreateMessageEntry(
        DisplayBox container,
        LayoutProfile layout,
        string message,
        float fontSize,
        Color initialBarColor,
        out DisplayText textElement)
    {
        DisplayBox timerFill = null!;
        DisplayText localText = null!;
        float bgAlpha = Mathf.Clamp01(Settings.BackgroundOpacity);

        DisplayBox root = container.AddBox(box =>
        {
            ConfigureMessageBox(box, layout, bgAlpha, compact: false);
            box.Opacity(0f)
                .Translate(layout.EnterOffset.x.PxLength(), layout.EnterOffset.y.PxLength());

            AddTimerRail(box, layout, UiColor.White(0.10f), initialBarColor, out timerFill);
            box.WithText(out localText, message, t => t
                .Font(FontType.RobotoRegular)
                .FontSize(fontSize)
                .Color(Color.white)
                .TextAlign(layout.TextAlign)
                .TextWrap(WhiteSpace.Normal)
                .TextShadow(1f, 1f, 2f, UiColor.Black(0.75f)));
        });

        root.Tag = timerFill;
        textElement = localText;
        return new MessageEntry(root, timerFill);
    }

    private static void ConfigureMessageBox(DisplayBox box, LayoutProfile layout, float bgAlpha, bool compact)
    {
        float verticalPad = compact ? 4f : 6f;
        float normalPad = compact ? 9f : 10f;
        float railPad = compact ? 12f : 13f;

        box.Relative()
            .Overflow(Overflow.Hidden)
            .MarginTop(4.Px())
            .Background(UiColor.Black(bgAlpha))
            .Rounded(4f);

        switch (layout.Side)
        {
            case HorizontalSide.Right:
                box.Padding(verticalPad.Px(), railPad.Px(), verticalPad.Px(), normalPad.Px());
                break;

            case HorizontalSide.Center:
                box.Padding(verticalPad.Px(), (normalPad + 2f).Px(), (verticalPad + 2f).Px(), (normalPad + 2f).Px());
                break;

            case HorizontalSide.Left:
            default:
                box.Padding(verticalPad.Px(), normalPad.Px(), verticalPad.Px(), railPad.Px());
                break;
        }
    }

    private static void AddTimerRail(
        DisplayBox parent,
        LayoutProfile layout,
        Color trackColor,
        Color fillColor,
        out DisplayBox timerFill)
    {
        DisplayBox localFill = null!;

        if (layout.IsHorizontalBar)
        {
            parent.WithBox(rail => rail
                .Absolute()
                .Left(0.Px())
                .Right(0.Px())
                .Bottom(0.Px())
                .Height(2.Px())
                .Row()
                .JustifyContent(Justify.Center)
                .Background(trackColor)
                .WithBox(out localFill, fill => fill
                    .FullHeight()
                    .Width(UiLength.Full)
                    .Background(fillColor)));
        }
        else
        {
            parent.WithBox(rail =>
            {
                rail.Absolute()
                    .Top(0.Px())
                    .Bottom(0.Px())
                    .Width(3.Px())
                    .Column()
                    .JustifyContent(Justify.FlexEnd)
                    .Background(trackColor);

                if (layout.Side == HorizontalSide.Right)
                    rail.Right(0.Px());
                else
                    rail.Left(0.Px());

                rail.WithBox(out localFill, fill => fill
                    .FullWidth()
                    .Height(UiLength.Full)
                    .Background(fillColor));
            });
        }

        timerFill = localFill;
    }

    private static LayoutProfile ResolveLayout(UiAnchor anchor)
    {
        HorizontalSide side = anchor switch
        {
            UiAnchor.TopRight or UiAnchor.MiddleRight or UiAnchor.BottomRight or UiAnchor.StretchRight => HorizontalSide.Right,
            UiAnchor.TopCenter or UiAnchor.MiddleCenter or UiAnchor.BottomCenter or UiAnchor.StretchTop or UiAnchor.StretchBottom or UiAnchor.FullScreen => HorizontalSide.Center,
            _ => HorizontalSide.Left
        };

        return side switch
        {
            HorizontalSide.Right => new LayoutProfile(
                Side: HorizontalSide.Right,
                ContainerAlign: Align.FlexEnd,
                TextAlign: TextAnchor.MiddleRight,
                IsHorizontalBar: false,
                EnterOffset: new Vector2(18f, 0f),
                ExitOffset: new Vector2(12f, 0f),
                NudgeOffset: new Vector2(8f, 0f)),

            HorizontalSide.Center => new LayoutProfile(
                Side: HorizontalSide.Center,
                ContainerAlign: Align.Center,
                TextAlign: TextAnchor.MiddleCenter,
                IsHorizontalBar: true,
                EnterOffset: anchor is UiAnchor.TopCenter or UiAnchor.StretchTop
                    ? new Vector2(0f, -14f)
                    : anchor is UiAnchor.BottomCenter or UiAnchor.StretchBottom
                        ? new Vector2(0f, 14f)
                        : Vector2.zero,
                ExitOffset: anchor is UiAnchor.TopCenter or UiAnchor.StretchTop
                    ? new Vector2(0f, -10f)
                    : anchor is UiAnchor.BottomCenter or UiAnchor.StretchBottom
                        ? new Vector2(0f, 10f)
                        : Vector2.zero,
                NudgeOffset: anchor is UiAnchor.TopCenter or UiAnchor.StretchTop
                    ? new Vector2(0f, -6f)
                    : new Vector2(0f, 6f)),

            _ => new LayoutProfile(
                Side: HorizontalSide.Left,
                ContainerAlign: Align.FlexStart,
                TextAlign: TextAnchor.MiddleLeft,
                IsHorizontalBar: false,
                EnterOffset: new Vector2(-18f, 0f),
                ExitOffset: new Vector2(-12f, 0f),
                NudgeOffset: new Vector2(-8f, 0f))
        };
    }

    private static void SetTimerFillProgress(DisplayBox timerFill, bool isHorizontal, float ratio)
    {
        float percent = Mathf.Clamp01(ratio) * 100f;
        if (isHorizontal)
            timerFill.Width(percent.Percent());
        else
            timerFill.Height(percent.Percent());
    }

    private static void AnimateEnter(DisplayBox box, Vector2 fromOffset, float duration = EnterDuration)
    {
        DisplayAnimator.Cancel(box, MotionChannel);

        DisplayAnimator.Tween(
            box,
            MotionChannel,
            duration,
            t =>
            {
                if (box.IsRemoved || box.RootCanvas.IsDestroyed)
                    return;

                float inv = 1f - t;
                using (box.RootCanvas.Batch())
                {
                    box.Opacity(t)
                        .Translate((fromOffset.x * inv).PxLength(), (fromOffset.y * inv).PxLength());
                }
            },
            Easing.EaseOutCubic);
    }

    private static void AnimateNudge(DisplayBox box, Vector2 fromOffset)
    {
        DisplayAnimator.Cancel(box, MotionChannel);

        DisplayAnimator.Tween(
            box,
            MotionChannel,
            RefreshNudgeDuration,
            t =>
            {
                if (box.IsRemoved || box.RootCanvas.IsDestroyed)
                    return;

                float inv = 1f - t;
                box.Translate((fromOffset.x * inv).PxLength(), (fromOffset.y * inv).PxLength());
            },
            Easing.EaseOutCubic);
    }

    private static void AnimateShake(DisplayBox box)
    {
        DisplayAnimator.Cancel(box, MotionChannel);

        DisplayAnimator.Tween(
            box,
            MotionChannel,
            0.26f,
            t =>
            {
                if (box.IsRemoved || box.RootCanvas.IsDestroyed)
                    return;

                float damping = 1f - t;
                float offsetX = Mathf.Sin(t * Mathf.PI * 4f) * 6f * damping;
                box.Translate(offsetX.PxLength(), 0f.PxLength());
            },
            Easing.Linear,
            () =>
            {
                if (!box.IsRemoved && !box.RootCanvas.IsDestroyed)
                    box.Translate(0f.PxLength(), 0f.PxLength());
            });
    }

    private static void AnimateExit(DisplayBox box, Vector2 toOffset, bool removeOnComplete, Action? onComplete = null)
    {
        DisplayAnimator.Cancel(box, MotionChannel);

        DisplayAnimator.Tween(
            box,
            MotionChannel,
            ExitDuration,
            t =>
            {
                if (box.IsRemoved || box.RootCanvas.IsDestroyed)
                    return;

                using (box.RootCanvas.Batch())
                {
                    box.Opacity(1f - t)
                        .Translate((toOffset.x * t).PxLength(), (toOffset.y * t).PxLength());
                }
            },
            Easing.EaseInQuad,
            () =>
            {
                if (removeOnComplete && !box.IsRemoved && !box.RootCanvas.IsDestroyed)
                    box.Remove();

                onComplete?.Invoke();
            });
    }

    private static void AnimateTimerBar(
        DisplayBox timerFill,
        bool isHorizontal,
        float duration,
        Color flashColor,
        Color baseColor,
        Color endColor,
        float startRatio = 1f,
        float endRatio = 0f,
        Action? onComplete = null)
    {
        DisplayAnimator.Cancel(timerFill, TimerChannel);
        DisplayAnimator.Cancel(timerFill, AccentChannel);

        float clampedStart = Mathf.Clamp01(startRatio);
        float clampedEnd = Mathf.Clamp01(endRatio);
        float flashDuration = Mathf.Min(0.35f, duration * 0.35f);

        using (timerFill.RootCanvas.Batch())
        {
            SetTimerFillProgress(timerFill, isHorizontal, clampedStart);
            timerFill.Background(flashColor);
        }

        if (flashDuration > 0.02f)
        {
            DisplayAnimator.Tween(
                timerFill,
                AccentChannel,
                flashDuration,
                t =>
                {
                    if (timerFill.IsRemoved || timerFill.RootCanvas.IsDestroyed)
                        return;

                    timerFill.Background(Color.Lerp(flashColor, baseColor, t));
                },
                Easing.EaseOutCubic);
        }
        else
        {
            timerFill.Background(baseColor);
        }

        DisplayAnimator.Tween(
            timerFill,
            TimerChannel,
            duration,
            t =>
            {
                if (timerFill.IsRemoved || timerFill.RootCanvas.IsDestroyed)
                    return;

                float ratio = Mathf.Lerp(clampedStart, clampedEnd, t);

                using (timerFill.RootCanvas.Batch())
                {
                    SetTimerFillProgress(timerFill, isHorizontal, ratio);

                    if (t > 0.75f)
                    {
                        float endProgress = (t - 0.75f) / 0.25f;
                        timerFill.Background(Color.Lerp(baseColor, endColor, endProgress));
                    }
                }
            },
            Easing.Linear,
            onComplete);
    }

    private static void CancelEntryAnimations(MessageEntry entry)
    {
        DisplayAnimator.CancelAll(entry.Root);
        DisplayAnimator.CancelAll(entry.TimerFill);
    }

    private static void DestroyHud(PlayerHud hud)
    {
        CancelEntryAnimations(hud.NormalEntry);
        CancelEntryAnimations(hud.CooldownEntry);

        foreach (MessageEntry entry in hud.DynamicEntries)
            CancelEntryAnimations(entry);

        foreach (MessageEntry entry in hud.PersistentEntries)
            CancelEntryAnimations(entry);

        hud.DynamicEntries.Clear();
        hud.PersistentEntries.Clear();

        if (!hud.Canvas.IsDestroyed)
            hud.Canvas.Destroy();
    }
}