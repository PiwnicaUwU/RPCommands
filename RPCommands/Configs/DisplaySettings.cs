using DisplayKit.LabAPI.Styling;
using System.ComponentModel;

namespace RPCommands.Configs;

public class DisplaySettings
{
    [Description("Screen anchor point for hints: TopLeft, TopCenter, TopRight, MiddleLeft, MiddleCenter, MiddleRight, BottomLeft, BottomCenter, BottomRight.")]
    public UiAnchor Anchor { get; set; } = UiAnchor.BottomLeft;

    [Description("Horizontal offset relative to the anchor point (in pixels, or percentage if UsePercentOffsets is true).")]
    public float OffsetX { get; set; } = 300f;

    [Description("Vertical offset relative to the anchor point (in pixels, or percentage if UsePercentOffsets is true).")]
    public float OffsetY { get; set; } = 250f;

    [Description("If true, OffsetX and OffsetY are treated as screen percentages (0-100) instead of pixels.")]
    public bool UsePercentOffsets { get; set; } = false;

    [Description("Maximum width of the hints container in pixels.")]
    public float MaxWidth { get; set; } = 480f;

    [Description("Default font size for RP hints.")]
    public float FontSize { get; set; } = 15f;

    [Description("Maximum number of simultaneous hints in Dynamic mode.")]
    public int MaxDynamicMessages { get; set; } = 6;

    [Description("Background opacity of message boxes (0.0 - 1.0).")]
    public float BackgroundOpacity { get; set; } = 0.55f;

    [Description("Canvas sort order (higher values render above lower ones).")]
    public int SortOrder { get; set; } = 50;

    [Description("Whether to show an animated cooldown bar in the HUD when using a command on cooldown.")]
    public bool ShowCooldownHint { get; set; } = true;
}