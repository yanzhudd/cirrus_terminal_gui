using System;
using System.Collections.Generic;
using System.Linq;

public class AutocompleteService
{
    // private readonly Parser _parser;

    private List<CommandGroup> RootGroups;

    private List<CommandGroup>? _suggestionsCacheCommandGroups;
    private List<Command>? _suggestionsCacheCommands;
    private List<Parameter>? _suggestionsCacheParameters;


    public AutocompleteService(List<CommandGroup> rootGroups)
    {
        // _parser = new Parser(rootGroups);
        RootGroups = rootGroups;
    }

    public List<string> GetSuggestions(string input)
    {
        // if (string.IsNullOrEmpty(input))
        //     return new List<string>();

        // return _parser.GetSuggestions(input);
        var parts = input.Split(' ');
        var last = parts.LastOrDefault() ?? "";
        var (group, command, filledParameters) = ResolveContextInternal(parts);
        // _suggestionsCacheCommandGroup = group;
        // _suggestionsCacheCommand = command;
        // _suggestionsCacheFilledParameters = filledParameters;
        
        if (command == null)
        {
            // 补全命令组或命令（支持别名）
            var groups = group == null ? RootGroups : group.SubGroups;
            var commands = group?.Commands ?? new List<Command>();

            groups = groups.Where(g => g.Name.StartsWith(last, StringComparison.OrdinalIgnoreCase)).ToList();
            groups.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            _suggestionsCacheCommandGroups = groups;

            commands = commands.Where(c => c.Name.StartsWith(last, StringComparison.OrdinalIgnoreCase)).ToList();
            commands.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            _suggestionsCacheCommands = commands;

            _suggestionsCacheParameters = null;

            // return groups.Select(g => g.Name)
            //     .Concat(commands.Select(c => c.Name))
            //     .Where(x => x.StartsWith(last, StringComparison.OrdinalIgnoreCase))
            //     .ToList();

            return _suggestionsCacheCommandGroups.Select(g => g.Name)
                .Concat(_suggestionsCacheCommands.Select(c => c.Name))
                .ToList();
        }

        // 2. 补全参数
        //p.Name.StartsWith(last, StringComparison.OrdinalIgnoreCase)
        // if (last.StartsWith("-"))
        // {
        var parameters = command.Parameters
            .Where(p => p.Aliases.Any(a => a.StartsWith(last, StringComparison.OrdinalIgnoreCase)))
            .Where(p => !filledParameters?.Contains(p) ?? false) // 已填的参数不再建议
            .ToList();
        parameters.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

        _suggestionsCacheParameters = parameters;
        _suggestionsCacheCommandGroups = null;
        _suggestionsCacheCommands = null;
        
        return parameters.Select(p => p.Aliases[0]).ToList();

        // var suggesttions = command.Parameters
        //     .Where(p => p.Aliases.Any(a => a.StartsWith(last, StringComparison.OrdinalIgnoreCase)))
        //     .Where(p => !filledParameters.Contains(p)) // 已填的参数不再建议
        //     .SelectMany(p => p.Aliases)
        //     .ToList();
        // suggesttions.Sort();
        // return suggesttions;
    }

    public (CommandGroup? group, Command? command, List<Parameter>? filledParameters) ResolveContext(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return ResolveContextInternal(parts);
    }

    private (CommandGroup? group, Command? command, List<Parameter>? filledParameters) ResolveContextInternal(string[] parts)
    {
        var rootGroups = RootGroups;
        CommandGroup? currentGroup = null;
        Command? currentCommand = null;
        var filledParameters = new List<Parameter>();
        var groups = rootGroups;

        foreach (var part in parts)
        {
            var g = groups.FirstOrDefault(x => x.Name == part);
            if (g != null)
            {
                currentGroup = g;
                groups = g.SubGroups;
                continue;
            }

            if (currentGroup != null)
            {
                var c = currentGroup.Commands.FirstOrDefault(x => x.Name == part);
                if (c != null)
                {
                    currentCommand = c;
                    continue;
                }
            }

            if (currentCommand != null)
            {
                var p = currentCommand.Parameters.FirstOrDefault(x => x.Aliases.Contains(part));
                if (p != null)
                {
                    filledParameters.Add(p);
                    continue;
                }
            }
        }

        return (currentGroup, currentCommand, filledParameters);
    }

    // public string GetContextHelp(string input)
    // {
    //     var (group, command, _) = ResolveContext(input);

    //     if (command != null)
    //         return $"{command.Name}: {command.ShortSummary}";

    //     if (group != null)
    //         return $"{group.Name}: {group.ShortSummary}";

    //     return "Azure CLI - Enter a command for help";
    // }

    public string GetContextHelp(int? selectedItemIndex)
    {
        if (selectedItemIndex == null)
            return "Azure CLI - Enter a command for help";

        int index = selectedItemIndex.Value;

        if (_suggestionsCacheParameters != null && index < _suggestionsCacheParameters.Count)
            return $"{_suggestionsCacheParameters[index].ShortSummary}";
        
        if (_suggestionsCacheCommandGroups != null && index < _suggestionsCacheCommandGroups.Count)
            return $"{_suggestionsCacheCommandGroups[index].ShortSummary}";

        index -= _suggestionsCacheCommandGroups?.Count ?? 0; // 调整索引，跳过命令组数量
        if (_suggestionsCacheCommands != null && index < _suggestionsCacheCommands.Count)
            return $"{_suggestionsCacheCommands[index].ShortSummary}";

        return "Azure CLI - Enter a command for help";
    }
}
