namespace LuauStudioSimulator.App.Services.Roblox;

/// <summary>
/// Provides a deterministic, offline simulation of key Roblox services.
/// </summary>
public sealed class RobloxDataModel
{
    public RobloxDataModel()
    {
        Game = new RobloxInstance("DataModel", "game");
        Workspace = new RobloxInstance("Workspace", "Workspace");
        Players = new RobloxInstance("Players", "Players");
        ReplicatedStorage = new RobloxInstance("ReplicatedStorage", "ReplicatedStorage");
        Lighting = new RobloxInstance("Lighting", "Lighting");
        Camera = new RobloxInstance("Camera", "CurrentCamera");
        LocalPlayer = new RobloxInstance("Player", "LocalPlayer");

        Workspace.SetParent(Game);
        Players.SetParent(Game);
        ReplicatedStorage.SetParent(Game);
        Lighting.SetParent(Game);
        Camera.SetParent(Workspace);
        LocalPlayer.SetParent(Players);
    }

    public RobloxInstance Game { get; }
    public RobloxInstance Workspace { get; }
    public RobloxInstance Players { get; }
    public RobloxInstance ReplicatedStorage { get; }
    public RobloxInstance Lighting { get; }
    public RobloxInstance Camera { get; }
    public RobloxInstance LocalPlayer { get; }

    public RobloxInstance CreateInstance(string className, string? name = null)
    {
        var defaultName = string.IsNullOrWhiteSpace(name) ? className : name;
        return new RobloxInstance(className, defaultName!);
    }
}
