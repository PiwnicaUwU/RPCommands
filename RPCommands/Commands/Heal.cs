using LabApi.Features.Wrappers;
using PlayerRoles;
using RPCommands.Extensions;

namespace RPCommands.Commands;

internal sealed class HealCommand : InternalRPCommand
{
    public override string OriginalCommand => "heal";
    public override string Description => Main.Instance.Config.Commands.Heal.CommandDescription;
    public override bool AllowNoArguments => true;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        if (player.Role.GetTeam() == Team.SCPs && !Main.Instance.Config.AllowScpToUseCommands)
        {
            response = Main.Instance.Config.Translation.OnlyHumans;
            return false;
        }

        Player target = player.GetRaycastPlayer(5f);

        if (target == null || target == player)
        {
            response = Main.Instance.Config.Translation.NoTargetInRange;
            return false;
        }

        ItemType itemType = player.CurrentItem.Type;
        if (itemType != ItemType.Medkit && itemType != ItemType.Adrenaline && itemType != ItemType.Painkillers)
        {
            response = Main.Instance.Config.Commands.Heal.HealItemRequired;
            return false;
        }

        Item newItem = target.AddItem(itemType);
        if (newItem == null)
        {
            response = Main.Instance.Config.Commands.Heal.InventoryFull;
            return false;
        }

        player.RemoveItem(player.CurrentItem);

        target.CurrentItem = newItem;

        if (newItem is UsableItem usable)
        {
            usable.Use();
        }

        switch (itemType)
        {
            case ItemType.Medkit:
                target.SendHint(string.Format(Main.Instance.Config.Commands.Heal.HealHintTarget, player.Nickname), 5f);
                break;

            case ItemType.Adrenaline:
                target.SendHint(Main.Instance.Config.Commands.Heal.AdrenalineHeal, 5f);
                break;

            case ItemType.Painkillers:
                target.SendHint(Main.Instance.Config.Commands.Heal.PainkillersHeal, 5f);
                break;
        }

        response = string.Format(Main.Instance.Config.Commands.Heal.HealSuccess, target.Nickname);
        return true;

    }
}