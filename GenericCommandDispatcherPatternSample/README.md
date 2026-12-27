# Loyalty Point System Console App

A complete, runnable .NET 8 console application demonstrating the **generic API client / command dispatcher** pattern from the original code.

## Features
- Generic `ExecuteAsync<TRequest, TResponse>` method that dispatches based on an enum
- Support for **AddPoint** and **ViewBalance** operations
- Simulated backend (in-memory balances) so the app runs without a real API
- Clear demo flow in `Program.cs`

## How to run

1. Make sure you have the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed.
2. Open a terminal in this folder.
3. Run:

```bash
dotnet run
```

## Project structure

```
LoyaltyPointConsoleApp/
├── LoyaltyPointConsoleApp.csproj
├── Program.cs                  # Entry point + demos
└── LoyaltyServices.cs          # Models, enum, services
```

## Notes
- The original `isEnableService` flag is preserved and can be toggled.
- HTTP calls are simulated for the demo. Replace the simulation methods with real `HttpClient` calls when you connect to a backend.
- Request/response models are fully populated with useful properties.
