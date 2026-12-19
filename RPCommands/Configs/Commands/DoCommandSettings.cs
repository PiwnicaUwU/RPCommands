namespace RPCommands.Configs.Commands;
internal class DoCommandSettings : CommandSettingsBase
{
    public DoCommandSettings()
    {
        CommandName = "do";
        CommandDescription = "Describes an event, action, or element in the environment around your character.";
        Range = 15f;
        Duration = 5f;
        Cooldown = 3f;
        Format = "<color=green>「Do」</color><color=#FFFF00>{0}</color> : {1}";
    }
}