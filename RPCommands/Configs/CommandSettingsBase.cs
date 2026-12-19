using RPCommands.Enum;
using YamlDotNet.Serialization;

namespace RPCommands.Configs;
public abstract class CommandSettingsBase
{
    [YamlMember(Order = -7)]
    public string CommandName { get; set; } = string.Empty;
    [YamlMember(Order = -6)]
    public string CommandDescription { get; set; } = string.Empty;
    [YamlMember(Order = -5)]
    public float Range { get; set; }
    [YamlMember(Order = -4)]
    public float Duration { get; set; }
    [YamlMember(Order = -3)]
    public float Cooldown { get; set; }
    [YamlMember(Order = -2)]
    public string Format { get; set; } = string.Empty;
    [YamlMember(Order = -1)]
    public CommandHandlerType Handler { get; set; } = CommandHandlerType.Client;
}
