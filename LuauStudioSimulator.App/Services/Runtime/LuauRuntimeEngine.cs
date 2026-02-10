using System.Collections.ObjectModel;
using LuauStudioSimulator.App.Services.Api;

namespace LuauStudioSimulator.App.Services.Runtime;

/// <summary>
/// Safe scripted runtime that simulates line-by-line Luau execution.
/// This parser is intentionally simple and intended for educational stepping/debug flows.
/// </summary>
public sealed class LuauRuntimeEngine
{
    private readonly IApiSimulationLayer _api;
    private CancellationTokenSource? _cancellationTokenSource;

    public LuauRuntimeEngine(IApiSimulationLayer api)
    {
        _api = api;
    }

    public event Action<string>? PrintEmitted;
    public event Action<string>? WarnEmitted;
    public event Action<string>? ErrorEmitted;
    public event Action<int>? CurrentLineChanged;

    public ObservableCollection<ExecutionFrame> CallStack { get; } = new();
    public Dictionary<string, object?> Variables { get; } = new();

    public ExecutionState State { get; private set; } = ExecutionState.Idle;
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(3);

    public async Task<RuntimeExecutionResult> RunAsync(string script)
    {
        _cancellationTokenSource = new CancellationTokenSource(Timeout);
        State = ExecutionState.Running;

        try
        {
            var lines = script.Split(Environment.NewLine);
            for (var i = 0; i < lines.Length; i++)
            {
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                CurrentLineChanged?.Invoke(i + 1);
                StepLine(lines[i]);
                await Task.Delay(30, _cancellationTokenSource.Token);
            }

            State = ExecutionState.Completed;
            return new RuntimeExecutionResult(State, "Script completed in sandbox.");
        }
        catch (OperationCanceledException)
        {
            State = ExecutionState.TimedOut;
            return new RuntimeExecutionResult(State, "Execution timed out and was halted.");
        }
        catch (Exception ex)
        {
            State = ExecutionState.Failed;
            ErrorEmitted?.Invoke(ex.Message);
            return new RuntimeExecutionResult(State, "Execution failed in simulation runtime.");
        }
    }

    public RuntimeExecutionResult Step(string script, int lineNumber)
    {
        var lines = script.Split(Environment.NewLine);
        if (lineNumber < 1 || lineNumber > lines.Length)
        {
            return new RuntimeExecutionResult(ExecutionState.Failed, "Invalid line selected for step.");
        }

        State = ExecutionState.Paused;
        CurrentLineChanged?.Invoke(lineNumber);
        StepLine(lines[lineNumber - 1]);
        return new RuntimeExecutionResult(State, $"Executed line {lineNumber}");
    }

    public void Stop()
    {
        _cancellationTokenSource?.Cancel();
        State = ExecutionState.Stopped;
    }

    private void StepLine(string line)
    {
        var trimmed = line.Trim();
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("--"))
        {
            return;
        }

        if (trimmed.StartsWith("print("))
        {
            PrintEmitted?.Invoke(ExtractArgument(trimmed));
            return;
        }

        if (trimmed.StartsWith("warn("))
        {
            WarnEmitted?.Invoke(ExtractArgument(trimmed));
            return;
        }

        if (trimmed.StartsWith("error("))
        {
            ErrorEmitted?.Invoke(ExtractArgument(trimmed));
            throw new InvalidOperationException("Simulated Luau error raised.");
        }

        if (trimmed.StartsWith("api."))
        {
            InvokeApi(trimmed);
            return;
        }

        if (trimmed.Contains('='))
        {
            var parts = trimmed.Split('=', 2);
            Variables[parts[0].Trim()] = parts[1].Trim();
        }
    }

    private void InvokeApi(string expression)
    {
        // Example syntax: api.filesystem.writefile("a.txt","hello")
        var signature = expression.Replace("api.", string.Empty);
        var namespaceName = signature.Split('.')[0];
        var functionName = signature.Split('.')[1].Split('(')[0];
        var args = ExtractArgument(expression).Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim().Trim('"')).Cast<object?>().ToArray();

        var result = _api.Invoke(namespaceName, functionName, args);
        if (!result.Success)
        {
            WarnEmitted?.Invoke(result.Message ?? "Unknown API warning.");
        }
    }

    private static string ExtractArgument(string invocation)
    {
        var start = invocation.IndexOf('(');
        var end = invocation.LastIndexOf(')');
        if (start == -1 || end == -1 || end <= start)
        {
            return string.Empty;
        }

        return invocation[(start + 1)..end].Trim().Trim('"');
    }
}
