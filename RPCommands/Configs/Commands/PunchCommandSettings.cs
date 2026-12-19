using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class PunchCommandSettings : CommandSettingsBase
{
    public PunchCommandSettings()
    {
        CommandName = "punch";
        CommandDescription = "Strikes another player, dealing physical damage and applying knockback.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
    }

    [Description("The amount of health deducted from the target when successfully struck.")]
    public float Damage { get; set; } = 5f;

    [Description("The force multiplier applied to the knockback effect upon punching.")]
    public float PushForce { get; set; } = 0.75f;
    [Description("Higher value - more resource usage, but smoother")]
    public int Iterations { get; set; } = 16;

    [Description("Message for punch command cooldown.")]
    public string PunchCooldownMessage { get; set; } = "You can use this command again in {0} seconds.";

    [Description("Message for the player who successfully used the punch command.")]
    public string PunchSuccess { get; set; } = "You successfully punched <color=green>{0}</color>!";

    [Description("Hint message for the player who got punched.")]
    public string PunchHintTarget { get; set; } = "<color=red>You were punched by {0}</color>!";
}
