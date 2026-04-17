public class Command
{
    public required string Name { get; set; }
    public required string ShortSummary { get; set; }
    
    public string? LongSummary { get; set; }

    public List<Parameter> Parameters { get; set; } = new();
}