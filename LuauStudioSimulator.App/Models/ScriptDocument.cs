using LuauStudioSimulator.App.Infrastructure;

namespace LuauStudioSimulator.App.Models;

public sealed class ScriptDocument : ObservableObject
{
    private string _content = "print(\"Luau simulator ready\")";

    public string Title { get; init; } = "Script1.luau";

    public string Content
    {
        get => _content;
        set => SetProperty(ref _content, value);
    }
}
