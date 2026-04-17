using System.Collections.ObjectModel;
using Terminal.Gui;
using Terminal.Gui.App;
using Terminal.Gui.Configuration;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

ConfigurationManager.Enable(ConfigLocations.All);
Application
    .Create()
    .Run<AzureCliWindow>()
    .Dispose();

internal class AzureCliWindow : Window
{
    private TextField? _inputField;
    private ListView? _suggestionsListView;
    private Label? _helpLabel;
    private Label? _commandLabel;
    private Label? _suggestionsLabel;
    private Label? _helpTitleLabel;
    private Label? _outputLabel;
    private ListView? _outputListView;
    private readonly ObservableCollection<string> _commandHistory = new();
    private readonly AutocompleteService? _autocompleteService;

    public AzureCliWindow()
    {
        BorderStyle = LineStyle.RoundedDashed;

        // Initialize autocomplete service with VM commands
        var vmCommandGroup = VMCommandExample.BuildCommandTree();
        _autocompleteService = new AutocompleteService([vmCommandGroup]);

        BuildUI();
        AttachEventHandlers();
    }

    private void BuildUI()
    {
        // Title Label
        Add(new Label()
        {
            Title = "📍 Azure CLI",
            X = Pos.Left(this),
            Y = 1
        });

        // Input Label
        _commandLabel = new Label()
        {
            Title = "azv2 > ",
            X = 1,
            Y = 3
        };
        Add(_commandLabel);

        // Input Field
        _inputField = new TextField
        {
            X = 8,
            Y = 3,
            Width = Dim.Percent(80) - 2,
            Text = ""
        };
        Add(_inputField);

        // Suggestions Label
        _suggestionsLabel = new Label()
        {
            Title = "Suggestions:",
            X = 1,
            Y = 5
        };
        Add(_suggestionsLabel);

        // Suggestions ListBox
        _suggestionsListView = new ListView
        {
            X = 1,
            Y = 6,
            Width = Dim.Percent(50),
            Height = Dim.Percent(50) - 2
        };
        // Initialize with empty collection to prevent null reference when accessing collection
        _suggestionsListView.SetSource<string>(new ObservableCollection<string>());
        Add(_suggestionsListView);

        // Help Title Label
        _helpTitleLabel = new Label()
        {
            Title = "Help Message:",
            X = Pos.Percent(50) + 2,
            Y = 5
        };
        Add(_helpTitleLabel);

        // Help Panel
        _helpLabel = new Label
        {
            X = Pos.Percent(50) + 2,
            Y = 6,
            Width = Dim.Fill(1),
            Height = Dim.Percent(50) - 2,
            Text = "Azure CLI - Enter a command for help"
        };
        Add(_helpLabel);

        // Output Label
        _outputLabel = new Label()
        {
            Title = "Output:",
            X = 1,
            Y = Pos.Percent(50) + 2
        };
        Add(_outputLabel);

        // Output ListBox
        _outputListView = new ListView
        {
            X = 1,
            Y = Pos.Percent(50) + 4,
            Width = Dim.Fill(1),
            Height = Dim.Percent(50) - 6,
            Title = "Outputs:",
            
        };
        _outputListView.SetSource<string>(_commandHistory);
        Add(_outputListView);
    }

    private void AttachEventHandlers()
    {
        _inputField!.TextChanged += (sender, e) =>
        {
            UpdateSuggestions();
            UpdateHelpPanel();
        };

        _inputField!.KeyDown += (sender, key) =>
        {
            if (key == Key.Enter)
            {
                ExecuteCommand();
            }
        };

        _suggestionsListView!.KeyDown += (_, key) =>
        {
            if (key == Key.Enter)
            {
                InsertSuggestion();
                UpdateHelpPanel();
            }
        };

        _suggestionsListView!.ValueChanged += (_, _) =>
        {
            UpdateHelpPanel();
        };
    }

    private void UpdateSuggestions()
    {
        var input = _inputField?.Text ?? "";
        var currentSuggestions = _autocompleteService!.GetSuggestions(input);

        var observableCollection = new ObservableCollection<string>(currentSuggestions);
        _suggestionsListView!.SetSource<string>(observableCollection);

        if (currentSuggestions.Count > 0)
        {
            _suggestionsListView.SelectedItem = 0;
        }
        else
        {
            _suggestionsListView.SelectedItem = null;
        }
    }

    private void UpdateHelpPanel()
    {
        if (!IsSuggestionValid())
        {
            _helpLabel!.Text = "Azure CLI";
            return;
        }

        if (_suggestionsListView.Source.Count > 0 && _suggestionsListView.SelectedItem.Value < _suggestionsListView.Source.Count)
        {
            var helpText = _autocompleteService!.GetContextHelp(_suggestionsListView.SelectedItem);
            _helpLabel!.Text = helpText;
        }
        else
        {
            _helpLabel!.Text = "Azure CLI";
        }
    }

    private void InsertSuggestion()
    {
        if (!IsSuggestionValid()) return;

        var selected = _suggestionsListView?.Source?.ToList()[_suggestionsListView.SelectedItem!.Value];
        var input = _inputField!.Text;
        string?[] parts = input.Split(' ');

        // Replace the last incomplete part with the suggestion
        if (parts.Length <= 0) return;
        parts[^1] = (string)selected!;
        _inputField.Text = string.Join(" ", parts) + " ";
    }

    private bool IsSuggestionValid()
    {
        if (_suggestionsListView == null || _suggestionsListView.Source == null || _suggestionsListView.Source.Count == 0) return false;

        if (_suggestionsListView.SelectedItem == null) return false;

        return true;
    }

    private void ExecuteCommand()
    {
        var command = _inputField?.Text ?? "";
        if (string.IsNullOrWhiteSpace(command)) return;

        // Add command to history
        _commandHistory.Add($"> {command}");
        
        // Simulate command execution output
        _commandHistory.Add($"Executing: {command}");
        _commandHistory.Add("Command executed successfully.");
        _commandHistory.Add("");

        _inputField!.Text = "";
        _suggestionsListView!.SetSource<string>(new ObservableCollection<string>());

        // Scroll to the latest output
        if (_outputListView?.Source != null && _outputListView.Source.Count > 0)
        {
            _outputListView.SelectedItem = _outputListView.Source.Count - 1;
        }
    }
}
