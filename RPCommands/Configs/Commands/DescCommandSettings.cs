namespace RPCommands.Configs.Commands;
internal class DescCommandSettings : CommandSettingsBase
{
    public DescCommandSettings()
    {
        CommandName = "desc";
        CommandDescription = "Displays or modifies the physical description of your character or a scene.";
        Range = 15f;
        Duration = 5f;
        Cooldown = 3f;
        Format = "<color=green>「Desc」</color><color=#FFFF00>{0}</color> : {1}";
    }
}
