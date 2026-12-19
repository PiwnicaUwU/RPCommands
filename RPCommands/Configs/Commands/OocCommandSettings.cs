namespace RPCommands.Configs.Commands;
internal class OocCommandSettings : CommandSettingsBase
{
    public OocCommandSettings()
    {
        CommandName = "ooc";
        CommandDescription = "Sends an Out-Of-Character message to nearby players.";
        Range = 15f;
        Duration = 5f;
        Cooldown = 3f;
        Format = "<color=green>「Ooc」</color><color=#FFFF00>{0}</color> : {1}";
    }
}
