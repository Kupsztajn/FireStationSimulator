FireSimulator
=============

Overview
--------
FireSimulator is a small desktop simulation that models an emergency dispatch system for fire and local threat incidents. It demonstrates station/vehicle dispatching, pluggable dispatch strategies, and a simple UI for visualizing incidents and unit movements. The project is implemented in C# targeting .NET 8 and follows a modular structure to make it easy to extend and experiment with different dispatch policies.

Key features
------------
- Random incident generation (fire vs. local threats) and lifecycle handling
- Pluggable dispatch strategies via `Patterns/Strategy` (`IDispatchStrategy`, `FireDispatchStrategy`)
- Station and vehicle modeling in `Core` and `Models` (e.g. `CommandCenter`, `FireStation`, `Vehicle`, `Incident`)
- Observer pattern to notify stations of new incidents (`Patterns/Observer`)
- Simple Windows Forms UI for simulation control and map rendering (`UI/SimulatorForm.cs`, `UI/MapRenderer.cs`)
- Utilities for coordinate handling and constants in `Utils`

Repository structure (high level)
--------------------------------
- `FireSimulator/Core` — core simulation logic and orchestration (e.g. `CommandCenter`, `FireStation`, `FireStationCollection`)
- `FireSimulator/Models` — domain models (e.g. `Incident`, `Vehicle`, `Coordinates`, `IncidentType`)
- `FireSimulator/Patterns` — behavior patterns used across the simulator
  - `Strategy` — dispatch strategy definitions and implementations
  - `Observer` — observable/observer helpers used to notify stations
  - `Iterator` — collection iteration utilities for stations
  - `State` — vehicle state machine definitions
- `FireSimulator/UI` — Windows Forms UI and map rendering
- `FireSimulator/Utils` — constants and conversion helpers

Main components and responsibilities
------------------------------------
- `CommandCenter` (`FireSimulator/Core/CommandCenter.cs`): orchestrates incidents, selects stations/vehicles to dispatch, tracks active incidents and statistics, and notifies observers.
- `FireStation` (`FireSimulator/Core/FireStation.cs`): represents a station with a fleet of `Vehicle` objects and handles dispatch operations.
- `FireStationCollection` (`FireSimulator/Core/FireStationCollection.cs`): container and iterator support for stations.
- `Incident` (`FireSimulator/Models/Incident.cs`): represents an incident (type, location, report time, id, flags like false alarm).
- `Vehicle` (`FireSimulator/Models/Vehicle.cs`): models individual response units and their state transitions.
- `IDispatchStrategy` / `FireDispatchStrategy` (`FireSimulator/Patterns/Strategy`): encapsulate logic for how many vehicles to send per incident type.
- `SimulatorForm` / `MapRenderer` (`FireSimulator/UI`): provide a simple user interface to visualize the simulation and interact with it.
- `Constants` / `CoordinateConverter` (`FireSimulator/Utils`): configurable constants and helper functions for coordinate math.

Build and run (Windows PowerShell, .NET 8)
------------------------------------------
Prerequisites
- .NET SDK 8.x installed and available in PATH. The repository contains `global.json` to select the SDK if required.
- Windows PowerShell (the commands below assume PowerShell on Windows).

From the repository root run:

# restore and build
dotnet restore
dotnet build FireSimulator.sln -c Debug

# run the GUI application from the project
dotnet run --project FireSimulator --configuration Debug

Alternatively, run the compiled executable after building (PowerShell):
& ".\FireSimulator\bin\Debug\net8.0-windows\FireSimulator.exe"

Basic usage
-----------
- Launch the application as shown above to open the simulation UI.
- Use the UI controls to start/pause incident generation and observe vehicle dispatches on the map.
- The application raises random incidents by default (70% local threat, 30% fire in the current setup). Modify generation logic in `CommandCenter.GenerateRandomIncident()` if needed.

Configuration
-------------
- Simulation geographic bounds and other constants are located in `FireSimulator/Utils/Constants.cs`.
- Dispatch rules live in classes implementing `IDispatchStrategy` (see `FireDispatchStrategy.cs`). To change how many vehicles are sent for different incident types, update or replace the strategy implementation and wire it into `Program.cs`.

Extending the simulator
-----------------------
- Add a new dispatch strategy: create a class that implements `Patterns/Strategy/IDispatchStrategy` and update `Program.cs` to use it when constructing the `CommandCenter`.
- Add new incident types: update `Models/IncidentType.cs`, adjust any strategy or UI logic that depends on incident types, and add handling in `CommandCenter` if necessary.
- Add persistence or logging: introduce a new service class and integrate it with `CommandCenter` event callbacks (`IncidentOccurred`, `StatsUpdated`).

Testing and smoke runs
----------------------
- There are no automated unit tests included in this repository. For a quick smoke run:
  1. Build the solution (`dotnet build FireSimulator.sln`)
  2. Run the application (`dotnet run --project FireSimulator`)
  3. Start the simulation and confirm that incidents are generated and vehicles are dispatched.

Contribution
------------
Contributions are welcome. Suggested workflow:
1. Fork the repository and create a feature branch.
2. Make small, focused changes and include tests where appropriate.
3. Open a pull request describing the change and why it helps.

Style
- Follow common C# conventions (PascalCase for types/methods, camelCase for private fields, etc.).

