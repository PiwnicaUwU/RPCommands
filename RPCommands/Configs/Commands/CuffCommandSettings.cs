using PlayerRoles;
using RPCommands.Enum;
using System.Collections.Generic;
using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class CuffCommandSettings : CommandSettingsBase
{
    public CuffCommandSettings()
    {
        CommandName = "cuff";
        CommandDescription = "Restrains a targeted player, preventing them from taking physical actions.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
    }

    [Description("Determines how a player's inventory is managed when restrained. 'SaveAndRestore' hides their items safely, whereas 'DropOnGround' spills them.")]
    public CuffMode Behavior { get; set; } = CuffMode.SaveAndRestore;

    [Description("Restricts the usage of cuffing and uncuffing (command only!) so that it can only be performed when standing behind the target.")]
    public bool OnlyCuffFromBehind { get; set; } = true;

    [Description("Toggles whether all SCPs are universally vulnerable to being cuffed.")]
    public bool CanCuffAllScps { get; set; } = false;

    [Description("A specific list of SCP roles that are allowed to be restrained by default.")]
    public List<RoleTypeId> CuffableScps { get; set; } = [RoleTypeId.Scp049];

    [Description("A list of required items that must be held in the player's hand to successfully cuff via command.")]
    public List<ItemType> CuffingItems { get; set; } = [ItemType.GunE11SR, ItemType.GunLogicer];

    [Description("Message shown when you try to cuff player without holding a weapon.")]
    public string WeaponRequiredMessage { get; set; } = "You must be holding a weapon to use this command!";

    [Description("Message shown when player/scp is cuffed")]
    public string AlreadyCuffed { get; set; } = "{0} is already cuffed!";

    [Description("Message shown if you cannot cuff scp")]
    public string CannotCuffScp { get; set; } = "you cannot cuff this scp!";

    [Description("Hint shown if you get cuffed")]
    public string CuffHintTarget { get; set; } = "you got cuffed by {0}";

    [Description("Message shown when you cuff someone")]
    public string CuffSuccess { get; set; } = "you cuffed {0}";

    public string MustBeBehind { get; set; } = "You must be behind the target to do this!";
}
