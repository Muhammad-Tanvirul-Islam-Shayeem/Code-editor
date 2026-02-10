using System.Collections.ObjectModel;

namespace LuauStudioSimulator.App.Services.Roblox;

/// <summary>
/// Base mock object that emulates Roblox Instance behavior.
/// </summary>
public class RobloxInstance
{
    private readonly Dictionary<string, object?> _properties = new();

    public RobloxInstance(string className, string name)
    {
        ClassName = className;
        Name = name;
    }

    public string ClassName { get; }
    public string Name { get; set; }
    public RobloxInstance? Parent { get; private set; }
    public ObservableCollection<RobloxInstance> Children { get; } = new();

    public RobloxSignal ChildAdded { get; } = new();
    public RobloxSignal ChildRemoved { get; } = new();

    public IReadOnlyDictionary<string, object?> Properties => _properties;

    public void SetProperty(string propertyName, object? value) => _properties[propertyName] = value;

    public T? GetProperty<T>(string propertyName)
    {
        if (_properties.TryGetValue(propertyName, out var value) && value is T typed)
        {
            return typed;
        }

        return default;
    }

    public void SetParent(RobloxInstance? newParent)
    {
        Parent?.Children.Remove(this);
        Parent?.ChildRemoved.Fire(this);

        Parent = newParent;

        if (newParent is not null)
        {
            newParent.Children.Add(this);
            newParent.ChildAdded.Fire(this);
        }
    }

    public RobloxInstance Clone()
    {
        var clone = new RobloxInstance(ClassName, Name);
        foreach (var property in _properties)
        {
            clone.SetProperty(property.Key, property.Value);
        }

        foreach (var child in Children)
        {
            child.Clone().SetParent(clone);
        }

        return clone;
    }

    public override string ToString() => $"{Name} ({ClassName})";
}
