using LabApi.Features.Wrappers;
using PlayerRoles;
using RPCommands.Extensions;

namespace RPCommands.Commands;

internal sealed class CleanCommand : InternalRPCommand
{
    public override string OriginalCommand => "clean";
    public override string Description => Main.Instance.Config.Commands.Clean.CommandDescription;
    public override bool AllowNoArguments => true;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        if (player.Role.GetTeam() == Team.SCPs && !Main.Instance.Config.AllowScpToUseCommands)
        {
            response = Main.Instance.Config.Translation.OnlyHumans;
            return false;
        }

        var targetRagdoll = player.GetRaycastRagdoll(5f);

        if (targetRagdoll == null)
        {
            response = Main.Instance.Config.Commands.Clean.NoRagdollNearby;
            return false;
        }

        targetRagdoll.Destroy();
        response = Main.Instance.Config.Commands.Clean.CleanSuccess;
        return true;
    }
}