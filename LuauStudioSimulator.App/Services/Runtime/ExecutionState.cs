namespace LuauStudioSimulator.App.Services.Runtime;

public enum ExecutionState
{
    Idle,
    Running,
    Paused,
    Completed,
    Stopped,
    TimedOut,
    Failed
}
