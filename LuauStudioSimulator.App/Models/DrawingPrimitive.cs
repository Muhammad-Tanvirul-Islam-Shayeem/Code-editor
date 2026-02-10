namespace LuauStudioSimulator.App.Models;

public sealed class DrawingPrimitive
{
    public string Type { get; init; } = "Line";
    public string Color { get; init; } = "#3B82F6";
    public double Thickness { get; init; } = 1;
    public bool Visible { get; init; } = true;
    public string Description { get; init; } = string.Empty;
}
