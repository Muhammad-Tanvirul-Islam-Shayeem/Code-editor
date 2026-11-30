using System;
using System.Collections.Generic;

namespace LuauStudioSimulator.App.Services.Roblox;

/// <summary>
/// Lightweight signal/event primitive used to emulate Roblox RBXScriptSignal behavior.
/// </summary>
public sealed class RobloxSignal
{
    private readonly List<Action<object?[]>> _handlers = new();

    public IDisposable Connect(Action<object?[]> callback)
    {
        _handlers.Add(callback);
        return new Subscription(_handlers, callback);
    }

    public void Fire(params object?[] args)
    {
        foreach (var handler in _handlers.ToArray())
        {
            handler(args);
        }
    }

    private sealed class Subscription : IDisposable
    {
        private readonly List<Action<object?[]>> _handlers;
        private readonly Action<object?[]> _callback;

        public Subscription(List<Action<object?[]>> handlers, Action<object?[]> callback)
        {
            _handlers = handlers;
            _callback = callback;
        }

        public void Dispose()
        {
            _handlers.Remove(_callback);
        }
    }
}
