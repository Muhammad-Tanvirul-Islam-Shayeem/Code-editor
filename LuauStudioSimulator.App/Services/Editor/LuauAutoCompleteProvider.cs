namespace LuauStudioSimulator.App.Services.Editor;

/// <summary>
/// Static keyword/intellisense source for the simulated Luau editor.
/// </summary>
public static class LuauAutoCompleteProvider
{
    public static IReadOnlyList<string> Suggestions { get; } = new List<string>
    {
        "game",
        "workspace",
        "Players",
        "LocalPlayer",
        "ReplicatedStorage",
        "Lighting",
        "print",
        "warn",
        "error",
        "Instance.new",
        "api.filesystem.readfile",
        "api.filesystem.writefile",
        "api.crypt.base64encode",
        "api.debug.traceback"
    };
}
