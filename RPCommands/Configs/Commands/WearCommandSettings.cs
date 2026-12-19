using RPCommands.Enum;
using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class WearCommandSettings : CommandSettingsBase
{
    public WearCommandSettings()
    {
        CommandName = "wear";
        CommandDescription = "Equips the clothing and identity of a deceased character from their ragdoll.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
    }

    [Description("Defines the disguise behavior. 'RoleChange' fully alters the player's role, while 'ModelChange' merely swaps the visual appearance.")]
    public WearMode Mode { get; set; } = WearMode.RoleChange;

    [Description("Name formatting template for disguised players. {0} represents the deceased player's name, {1} is the disguiser's original name.")]
    public string NicknameFormat { get; set; } = "{0} ({1})";

    [Description("The total duration (in seconds) the disguise remains active. Set to -1 for a permanent disguise until manually removed.")]
    public float WearDuration { get; set; } = 180f;

    [Description("Message shown when the player tries to use the .wear command with no ragdolls in range.")]
    public string NoDeadBodyFound { get; set; } = "No dead body found.";

    [Description("Message shown when the player fails to put on the clothes for an unspecified reason.")]
    public string WoreFailure { get; set; } = "You cannot put on these clothes.";

    [Description("Success message displayed to the player after successfully using the .wear command.")]
    public string Wore { get; set; } = "You put on the clothes of the deceased.";

    [Description("Message shown when the player attempts to wear the ragdoll of an SCP.")]
    public string ScpClothesNotAllowed { get; set; } = "You can't wear SCP ragdolls.";

    [Description("Message displayed when an SCP player tries to use the .wear command.")]
    public string ScpCantwear { get; set; } = "SCPs cannot wear clothes.";

    [Description("Message shown to the player when their disguise from the .wear command expires.")]
    public string DisguiseWornOff { get; set; } = "Your disguise has worn off.";
}
