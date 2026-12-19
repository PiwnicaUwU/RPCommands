using LabApi.Features.Wrappers;
using RPCommands.Enum;
using RPCommands.Extensions;

namespace RPCommands.Commands;

internal sealed class UncuffCommand : InternalRPCommand
{
    public override string OriginalCommand => "uncuff";
    public override string Description => Main.Instance.Config.Commands.Uncuff.CommandDescription;
    public override bool AllowNoArguments => true;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        if (player.CurrentItem == null || !Main.Instance.Config.Commands.Cuff.CuffingItems.Contains(player.CurrentItem.Type))
        {
            response = Main.Instance.Config.Commands.Cuff.WeaponRequiredMessage;
            return false;
        }

        var target = player.GetRaycastPlayer(5f);

        if (target == null || target == player)
        {
            response = Main.Instance.Config.Translation.NoTargetInRange;
            return false;
        }

        if (Main.Instance.Config.Commands.Cuff.OnlyCuffFromBehind)
        {
            var targetToPlayer = (player.Position - target.Position).normalized;
            if (Vector3.Dot(target.GameObject.transform.forward, targetToPlayer) > 0.0f)
            {
                response = Main.Instance.Config.Commands.Cuff.MustBeBehind;
                return false;
            }
        }

        if (target.DisarmedBy == null)
        {
            response = string.Format(Main.Instance.Config.Commands.Uncuff.NotCuffed, target.Nickname);
            return false;
        }

        target.DisarmedBy = null;
        target.IsDisarmed = false;

        if (Main.Instance.Config.Commands.Cuff.Behavior == CuffMode.SaveAndRestore)
        {
            if (CuffCommand.SavedInventories.TryGetValue(target, out var savedItems))
            {
                foreach (var item in savedItems)
                {
                    target.AddItem(item.Type);
                }
                CuffCommand.SavedInventories.Remove(target);
            }
        }

        target.SendHint(string.Format(Main.Instance.Config.Commands.Uncuff.DecuffHintTarget, player.Nickname), 5f);
        response = string.Format(Main.Instance.Config.Commands.Uncuff.DecuffSuccess, target.Nickname);
        return true;
    }
}