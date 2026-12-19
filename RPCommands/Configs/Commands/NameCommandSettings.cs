using System.ComponentModel;

namespace RPCommands.Configs.Commands;
internal class NameCommandSettings : CommandSettingsBase
{
    public NameCommandSettings()
    {
        CommandName = "name";
        CommandDescription = "Displays your current character name alongside your custom info.";
        Range = 0f;
        Duration = 0f;
        Cooldown = 0f;
    }

    [Description("Message shown when .name command is used.")]
    public string NameResponse { get; set; } = "Your name is {0} and your custom info is {1}";
}
