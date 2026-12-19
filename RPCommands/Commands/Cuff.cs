using LabApi.Features.Wrappers;
using PlayerRoles;
using RPCommands.Enum;
using RPCommands.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace RPCommands.Commands;

internal sealed class CuffCommand : InternalRPCommand
{
    public override string OriginalCommand => "cuff";
    public override string Description => Main.Instance.Config.Commands.Cuff.CommandDescription;
    public override bool AllowNoArguments => true;

    internal static readonly Dictionary<Player, List<Item>> SavedInventories = [];

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        if (player.Role.GetTeam() == Team.SCPs && !Main.Instance.Config.AllowScpToUseCommands)
        {
            response = Main.Instance.Config.Translation.OnlyHumans;
            return false;
        }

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

        if (target.DisarmedBy != null)
        {
            response = string.Format(Main.Instance.Config.Commands.Cuff.AlreadyCuffed, target.Nickname);
            return false;
        }

        if (target.Role.GetTeam() == Team.SCPs && !Main.Instance.Config.Commands.Cuff.CanCuffAllScps && !Main.Instance.Config.Commands.Cuff.CuffableScps.Contains(target.Role))
        {
            response = Main.Instance.Config.Commands.Cuff.CannotCuffScp;
            return false;
        }

        if (Main.Instance.Config.Commands.Cuff.Behavior == CuffMode.SaveAndRestore)
        {
            if (target.Items.Any())
            {
                SavedInventories[target] = [.. target.Items];
                target.ClearItems();
            }
        }
        else if (Main.Instance.Config.Commands.Cuff.Behavior == CuffMode.DropOnGround)
        {
            target.DropAllItems();
        }

        if (target.Role.GetTeam() == player.Role.GetTeam()) // Game doesn't allow handcuffing same side players, so we force it
        {
            target.IsDisarmed = true;
        }
        else
        {
            target.DisarmedBy = player;
        }

        target.SendHint(string.Format(Main.Instance.Config.Commands.Cuff.CuffHintTarget, player.Nickname), 5f);
        response = string.Format(Main.Instance.Config.Commands.Cuff.CuffSuccess, target.Nickname);
        return true;
    }
}