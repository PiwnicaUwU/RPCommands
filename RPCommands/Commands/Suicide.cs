using LabApi.Features.Wrappers;

namespace RPCommands.Commands;

internal sealed class SuicideCommand : InternalRPCommand
{
    public override string OriginalCommand => "suicide";

    public override string Description => Main.Instance.Config.Commands.Suicide.CommandDescription;
    public override bool AllowScp => Main.Instance.Config.Commands.Suicide.AllowScpSuicide;

    protected override bool ExecuteAction(Player player, string message, out string response)
    {
        player.Kill(Main.Instance.Config.Commands.Suicide.DeathReason);
        response = Main.Instance.Config.Commands.Suicide.SuicideSuccess;
        return true;
    }
}
