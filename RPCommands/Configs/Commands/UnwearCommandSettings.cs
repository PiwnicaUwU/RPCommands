using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class UnwearCommandSettings : CommandSettingsBase
{
    public UnwearCommandSettings()
    {
        CommandName = "unwear";
        CommandDescription = "Removes your current disguise, reverting to your original appearance and identity.";
        Range = 0f;
        Duration = 5f;
        Cooldown = 3f;
    }

    [Description("Message shown when player is scp and try use unwear command.")]
    public string ScpCantUnwear { get; set; } = "You can't use this command as Scp.";

    [Description("Message shown when you are not disguised.")]
    public string NotDisguised { get; set; } = "You are not disguised.";

    [Description("Message shown in result when player use unwear command.")]
    public string Unwore { get; set; } = "Disguise was worn off.";

    [Description("Message shown in result of command usage failure.")]
    public string UnworeFailure { get; set; } = "Discguise cannot be worn off.";

    [Description("Hint message shown in result of command usage sucess.")]
    public string DisguiseRemoved { get; set; } = "Disguise was sucessfully worn off.";
}
