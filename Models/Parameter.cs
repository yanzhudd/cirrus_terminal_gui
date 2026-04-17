public abstract class Parameter
{
    public required string Name { get; set; }
    public List<string> Aliases { get; set; } = [];
    public required string ShortSummary { get; set; }
    public string? LongSummary { get; set; }

    public bool IsRequired { get; set; } = false;

    
    public abstract object? Parse(string input);
    public abstract List<string> GetSuggestions();
}

public class Parameter<T> : Parameter
{
    public T? DefaultValue { get; set; }
    public List<T> AllowedValues { get; set; } = [];

    public Func<string, T>? Parser { get; set; }

    public override object? Parse(string input)
    {
        if (Parser != null)
            return Parser(input);

        if (typeof(T).IsEnum)
            return Enum.Parse(typeof(T), input, true);

        return (T)Convert.ChangeType(input, typeof(T));
    }

    public override List<string> GetSuggestions()
    {
        if (AllowedValues == null || AllowedValues.Count == 0) return [];

        return AllowedValues.Select(v => v?.ToString() ?? string.Empty).ToList();
    }
}
