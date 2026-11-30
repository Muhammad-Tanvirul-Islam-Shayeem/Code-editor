namespace LuauStudioSimulator.App.Models;

public sealed record ConsoleEntry(DateTime Timestamp, string Level, string Message)
{
    public string Formatted => $"[{Timestamp:HH:mm:ss}] [{Level}] {Message}";
}
