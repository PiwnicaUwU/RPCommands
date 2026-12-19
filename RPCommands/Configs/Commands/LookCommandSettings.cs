namespace RPCommands.Configs.Commands;
internal class LookCommandSettings : CommandSettingsBase
{
    public LookCommandSettings()
    {
        CommandName = "look";
        CommandDescription = "Examines a targeted player or surrounding area to gather details.";
        Range = 15f;
        Duration = 5f;
        Cooldown = 3f;
        Format = "<color=green>「Look」</color><color=#FFFF00>{0}</color> : {1}";
    }
}
