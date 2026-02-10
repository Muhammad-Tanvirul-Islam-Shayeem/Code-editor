namespace LuauStudioSimulator.App.Services.Api;

public sealed record ApiCallResult(bool Success, object? Value = null, string? Message = null);
