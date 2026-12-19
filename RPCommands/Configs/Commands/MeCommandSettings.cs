namespace RPCommands.Configs.Commands;
internal class MeCommandSettings : CommandSettingsBase
{
    public MeCommandSettings()
    {
        CommandName = "me";
        CommandDescription = "Expresses a physical action or state of your character.";
        Range = 15f;
        Duration = 5f;
        Cooldown = 3f;
        Format = "<color=green>「Me」</color><color=#FFFF00>{0}</color> : {1}";
    }
}
