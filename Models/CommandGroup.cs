public class CommandGroup
{
    public required string Name { get; set; }
    public required string ShortSummary { get; set; }
    public string? LongSummary { get; set; }

    public List<Command> Commands { get; set; } = [];
    public List<CommandGroup> SubGroups { get; set; } = [];
}
