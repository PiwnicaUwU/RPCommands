using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class HealCommandSettings : CommandSettingsBase
{
    public HealCommandSettings()
    {
        CommandName = "heal";
        CommandDescription = "Applies medical treatment to a targeted player using an appropriate medical item.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
    }

    [Description("Message when a player tries to use the heal command without holding the required item.")]
    public string HealItemRequired { get; set; } = "You must be holding a Medkit to use this command.";
    [Description("Message when a player's inventory is full upon healing")]
    public string InventoryFull { get; set; } = "Player's inventory is full!";

    [Description("Message for the player who successfully used the heal command.")]
    public string HealSuccess { get; set; } = "You have healed <color=green>{0}</color>.";

    [Description("Message for players who healed a target using adrenaline.")]
    public string AdrenalineHeal { get; set; } = "<color=yellow>{0}</color> gave you an adrenaline shot!";

    [Description("Message for players who healed a target using painkillers.")]
    public string PainkillersHeal { get; set; } = "<color=yellow>{0}</color> gave you painkillers!";

    [Description("Hint message for the player who got healed.")]
    public string HealHintTarget { get; set; } = "<color=green>You have been healed by {0}.</color>";
}
