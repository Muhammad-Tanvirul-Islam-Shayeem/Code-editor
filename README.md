# Luau Studio Simulator (WPF / MVVM)

Safe, offline, educational Roblox Luau playground simulator.

## Project Structure

```text
Code-editor/
├── LuauStudioSimulator.sln
└── LuauStudioSimulator.App/
    ├── App.xaml
    ├── App.xaml.cs
    ├── LuauStudioSimulator.App.csproj
    ├── Infrastructure/
    │   ├── ObservableObject.cs
    │   └── RelayCommand.cs
    ├── Models/
    │   ├── ConsoleEntry.cs
    │   ├── DrawingPrimitive.cs
    │   └── ScriptDocument.cs
    ├── Services/
    │   ├── Api/
    │   │   ├── ApiCallResult.cs
    │   │   ├── ApiSimulationLayer.cs
    │   │   └── IApiSimulationLayer.cs
    │   ├── Editor/
    │   │   └── LuauAutoCompleteProvider.cs
    │   ├── Roblox/
    │   │   ├── RobloxDataModel.cs
    │   │   ├── RobloxInstance.cs
    │   │   └── RobloxSignal.cs
    │   └── Runtime/
    │       ├── ExecutionFrame.cs
    │       ├── ExecutionState.cs
    │       ├── LuauRuntimeEngine.cs
    │       └── RuntimeExecutionResult.cs
    ├── Themes/
    │   └── DarkTheme.xaml
    ├── ViewModels/
    │   └── MainWindowViewModel.cs
    └── Views/
        ├── MainWindow.xaml
        └── MainWindow.xaml.cs
```

## Architecture Notes

- **MVVM First**: `MainWindowViewModel` owns UI state and commands.
- **Sandbox Runtime**: `LuauRuntimeEngine` performs deterministic line stepping with timeout cancellation.
- **Mock DataModel**: `RobloxDataModel` + `RobloxInstance` emulate `game`, `Workspace`, `Players`, `ReplicatedStorage`, `Lighting`, and `Camera`.
- **Safe API Layer**: `ApiSimulationLayer` implements offline stubs for filesystem, crypt, debug, metatable, instances, cache, websocket.

## Safety Rules

- No Roblox attachment.
- No exploit behavior.
- No bypassing security controls.
- All APIs are simulated or virtualized.
