using System.Collections.ObjectModel;
using System.Windows.Input;
using LuauStudioSimulator.App.Infrastructure;
using LuauStudioSimulator.App.Models;
using LuauStudioSimulator.App.Services.Api;
using LuauStudioSimulator.App.Services.Editor;
using LuauStudioSimulator.App.Services.Roblox;
using LuauStudioSimulator.App.Services.Runtime;

namespace LuauStudioSimulator.App.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    private readonly LuauRuntimeEngine _runtime;
    private readonly RobloxDataModel _dataModel;
    private ScriptDocument? _selectedDocument;
    private int _currentLine;

    public MainWindowViewModel()
    {
        _dataModel = new RobloxDataModel();
        var api = new ApiSimulationLayer(_dataModel);
        _runtime = new LuauRuntimeEngine(api);

        _runtime.PrintEmitted += message => AddConsole("PRINT", message);
        _runtime.WarnEmitted += message => AddConsole("WARN", message);
        _runtime.ErrorEmitted += message => AddConsole("ERROR", message);
        _runtime.CurrentLineChanged += line => CurrentLine = line;

        Documents.Add(new ScriptDocument());
        SelectedDocument = Documents.First();

        DataModelNodes.Add(_dataModel.Game);
        AutoCompleteSuggestions = new ObservableCollection<string>(LuauAutoCompleteProvider.Suggestions);

        RunCommand = new RelayCommand(async () => await RunAsync(), () => SelectedDocument is not null);
        StopCommand = new RelayCommand(_runtime.Stop, () => _runtime.State is ExecutionState.Running or ExecutionState.Paused);
        StepCommand = new RelayCommand(Step, () => SelectedDocument is not null);
    }

    public ObservableCollection<ScriptDocument> Documents { get; } = new();
    public ObservableCollection<ConsoleEntry> ConsoleEntries { get; } = new();
    public ObservableCollection<RobloxInstance> DataModelNodes { get; } = new();
    public ObservableCollection<DrawingPrimitive> DrawingPreview { get; } = new();
    public ObservableCollection<string> AutoCompleteSuggestions { get; }

    public ICommand RunCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand StepCommand { get; }

    public ScriptDocument? SelectedDocument
    {
        get => _selectedDocument;
        set => SetProperty(ref _selectedDocument, value);
    }

    public int CurrentLine
    {
        get => _currentLine;
        set => SetProperty(ref _currentLine, value);
    }

    public string RuntimeState => _runtime.State.ToString();

    private async Task RunAsync()
    {
        if (SelectedDocument is null)
        {
            return;
        }

        AddConsole("INFO", "Starting sandboxed script execution...");
        var result = await _runtime.RunAsync(SelectedDocument.Content);
        AddConsole("INFO", result.Message);
        OnPropertyChanged(nameof(RuntimeState));
    }

    private void Step()
    {
        if (SelectedDocument is null)
        {
            return;
        }

        var line = CurrentLine <= 0 ? 1 : CurrentLine;
        var result = _runtime.Step(SelectedDocument.Content, line);
        AddConsole("STEP", result.Message);
        CurrentLine = line + 1;
        OnPropertyChanged(nameof(RuntimeState));
    }

    private void AddConsole(string level, string message)
    {
        ConsoleEntries.Add(new ConsoleEntry(DateTime.Now, level, message));
    }

}
