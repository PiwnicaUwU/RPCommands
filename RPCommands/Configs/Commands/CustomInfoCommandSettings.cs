using System.Collections.Generic;
using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class CustomInfoCommandSettings : CommandSettingsBase
{
    public CustomInfoCommandSettings()
    {
        CommandName = "custom-info";
        CommandDescription = "Updates your character's custom info.";
        Range = 0f;
        Duration = 0f;
        Cooldown = 0f;
    }

    [Description("The absolute maximum character limit allowed for a player's custom info.")]
    public int MaxLength { get; set; } = 250;

    [Description("Specific text lines or formatting tags that remain intact when custom info is updated. Ensure proper line breaks (e.g., \\n) or spacing are included.")]
    public List<string> PreservedLines { get; set; } =
    [
        "Test |",
        "Test2\n"
    ];

    [Description("Message shown when custom info is set.")]
    public string CustomInfoSet { get; set; } = "Your custom info has been set!";

    [Description("Message shown when the set custom info is too long.")]
    public string CustomInfoTooLong { get; set; } = "Custom info is too long!";
}
