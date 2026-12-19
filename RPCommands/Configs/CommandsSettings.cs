using RPCommands.Configs.Commands;
using System.ComponentModel;

namespace RPCommands.Configs;
internal class CommandsSettings
{
    [Description("Command settings. For handler use: 'Client' for Player's Console, 'RemoteAdmin' for RA Text-Based. You can override 'command_name' to change command's name")]
    public MeCommandSettings Me { get; set; } = new();
    public DoCommandSettings Do { get; set; } = new();
    public LookCommandSettings Look { get; set; } = new();
    public OocCommandSettings Ooc { get; set; } = new();
    public TryCommandSettings Try { get; set; } = new();
    public DescCommandSettings Desc { get; set; } = new();
    public AssistCommandSettings Assist { get; set; } = new();
    public CustomInfoCommandSettings CustomInfo { get; set; } = new();
    public UnwearCommandSettings Unwear { get; set; } = new();
    public RadioCommandSettings Radio { get; set; } = new();
    public WearCommandSettings Wear { get; set; } = new();
    public PunchCommandSettings Punch { get; set; } = new();
    public CleanCommandSettings Clean { get; set; } = new();
    public HealCommandSettings Heal { get; set; } = new();
    public CuffCommandSettings Cuff { get; set; } = new();
    public UncuffCommandSettings Uncuff { get; set; } = new();
    public NameCommandSettings Name { get; set; } = new();
    public ZoneCommandSettings Zone { get; set; } = new();
    public SuicideCommandSettings Suicide { get; set; } = new();

    public string GetOriginalCommandName(string translatedName)
    {
        if (Me.CommandName == translatedName) return "me";
        if (Do.CommandName == translatedName) return "do";
        if (Look.CommandName == translatedName) return "look";
        if (Ooc.CommandName == translatedName) return "ooc";
        if (Try.CommandName == translatedName) return "try";
        if (Desc.CommandName == translatedName) return "desc";
        if (CustomInfo.CommandName == translatedName) return "custom-info";
        if (Assist.CommandName == translatedName) return "assist";
        if (Radio.CommandName == translatedName) return "radio";
        if (Wear.CommandName == translatedName) return "wear";
        if (Punch.CommandName == translatedName) return "punch";
        if (Clean.CommandName == translatedName) return "clean";
        if (Heal.CommandName == translatedName) return "heal";
        if (Cuff.CommandName == translatedName) return "cuff";
        if (Uncuff.CommandName == translatedName) return "uncuff";
        if (Name.CommandName == translatedName) return "name";
        if (Zone.CommandName == translatedName) return "zone";
        if (Unwear.CommandName == translatedName) return "unwear";
        if (Suicide.CommandName == translatedName) return "suicide";
        return translatedName;
    }
}
