using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using LuauStudioSimulator.App.Services.Roblox;

namespace LuauStudioSimulator.App.Services.Api;

/// <summary>
/// Provides deterministic, safe stubs for common exploit-style APIs.
/// All behavior is local and simulated.
/// </summary>
public sealed class ApiSimulationLayer : IApiSimulationLayer
{
    private readonly Dictionary<string, string> _virtualFiles = new();
    private readonly List<RobloxInstance> _cache = new();
    private readonly ConcurrentQueue<string> _webSocketEcho = new();
    private readonly RobloxDataModel _dataModel;

    public ApiSimulationLayer(RobloxDataModel dataModel)
    {
        _dataModel = dataModel;
    }

    public ApiCallResult Invoke(string namespaceName, string functionName, params object?[] args)
    {
        return (namespaceName.ToLowerInvariant(), functionName.ToLowerInvariant()) switch
        {
            ("filesystem", "readfile") => ReadFile(args),
            ("filesystem", "writefile") => WriteFile(args),
            ("filesystem", "appendfile") => AppendFile(args),
            ("filesystem", "isfile") => IsFile(args),
            ("crypt", "base64encode") => EncodeBase64(args),
            ("crypt", "base64decode") => DecodeBase64(args),
            ("crypt", "hash") => Hash(args),
            ("debug", "getinfo") => new ApiCallResult(true, "Simulated function info"),
            ("debug", "traceback") => new ApiCallResult(true, "Simulated traceback stack"),
            ("metatable", "getrawmetatable") => new ApiCallResult(true, new { readonlyFlag = false }),
            ("metatable", "setreadonly") => new ApiCallResult(true, null, "Readonly flag changed in simulation"),
            ("instances", "new") => CreateInstance(args),
            ("instances", "clone") => CloneInstance(args),
            ("cache", "track") => TrackObject(args),
            ("websocket", "send") => EchoSocket(args),
            _ => new ApiCallResult(false, null, $"Unsupported API call: {namespaceName}.{functionName}")
        };
    }

    private ApiCallResult ReadFile(object?[] args)
    {
        var path = args.FirstOrDefault()?.ToString() ?? string.Empty;
        return _virtualFiles.TryGetValue(path, out var value)
            ? new ApiCallResult(true, value)
            : new ApiCallResult(false, null, "File not found in virtual filesystem.");
    }

    private ApiCallResult WriteFile(object?[] args)
    {
        var path = args.ElementAtOrDefault(0)?.ToString() ?? string.Empty;
        var content = args.ElementAtOrDefault(1)?.ToString() ?? string.Empty;
        _virtualFiles[path] = content;
        return new ApiCallResult(true, null, "Virtual file written.");
    }

    private ApiCallResult AppendFile(object?[] args)
    {
        var path = args.ElementAtOrDefault(0)?.ToString() ?? string.Empty;
        var content = args.ElementAtOrDefault(1)?.ToString() ?? string.Empty;
        _virtualFiles[path] = (_virtualFiles.TryGetValue(path, out var current) ? current : string.Empty) + content;
        return new ApiCallResult(true, null, "Virtual file appended.");
    }

    private ApiCallResult IsFile(object?[] args)
    {
        var path = args.FirstOrDefault()?.ToString() ?? string.Empty;
        return new ApiCallResult(true, _virtualFiles.ContainsKey(path));
    }

    private static ApiCallResult EncodeBase64(object?[] args)
    {
        var input = args.FirstOrDefault()?.ToString() ?? string.Empty;
        var output = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
        return new ApiCallResult(true, output);
    }

    private static ApiCallResult DecodeBase64(object?[] args)
    {
        var input = args.FirstOrDefault()?.ToString() ?? string.Empty;
        var output = Encoding.UTF8.GetString(Convert.FromBase64String(input));
        return new ApiCallResult(true, output);
    }

    private static ApiCallResult Hash(object?[] args)
    {
        var input = args.FirstOrDefault()?.ToString() ?? string.Empty;
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return new ApiCallResult(true, Convert.ToHexString(bytes));
    }

    private ApiCallResult CreateInstance(object?[] args)
    {
        var className = args.FirstOrDefault()?.ToString() ?? "Folder";
        var instance = _dataModel.CreateInstance(className);
        return new ApiCallResult(true, instance);
    }

    private static ApiCallResult CloneInstance(object?[] args)
    {
        if (args.FirstOrDefault() is not RobloxInstance source)
        {
            return new ApiCallResult(false, null, "Clone requires RobloxInstance argument.");
        }

        return new ApiCallResult(true, source.Clone());
    }

    private ApiCallResult TrackObject(object?[] args)
    {
        if (args.FirstOrDefault() is not RobloxInstance source)
        {
            return new ApiCallResult(false, null, "track requires RobloxInstance argument.");
        }

        _cache.Add(source);
        return new ApiCallResult(true, _cache.Count, "Object tracked in simulation cache.");
    }

    private ApiCallResult EchoSocket(object?[] args)
    {
        var payload = args.FirstOrDefault()?.ToString() ?? string.Empty;
        _webSocketEcho.Enqueue(payload);
        return new ApiCallResult(true, payload, "Echo from simulated websocket.");
    }
}
