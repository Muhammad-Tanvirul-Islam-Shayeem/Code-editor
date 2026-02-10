namespace LuauStudioSimulator.App.Services.Api;

public interface IApiSimulationLayer
{
    ApiCallResult Invoke(string namespaceName, string functionName, params object?[] args);
}
