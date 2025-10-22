# SystemChecker (DesktopApp + WorkerService)

This repository contains two .NET 8 projects:
- DesktopApp — UI (Avalonia)
- WorkerService — background system checks (BackgroundService)

## How to run this solution

Prerequisites
- Visual Studio 2022 with .NET 8 SDK installed
- (Optional) dotnet CLI

From Visual Studio
1. Open the solution.
2. Right-click the solution → __Set Startup Projects__.
3. Choose __Multiple startup projects__, set DesktopApp and WorkerService to __Start__, and click OK.
4. Start debugging with __Debug > Start Debugging__ (F5) or run without debugger with __Debug > Start Without Debugging__ (Ctrl+F5).

From the command line
- Build: dotnet build 
- Run DesktopApp: dotnet run --project ./DesktopApp/DesktopApp.csproj
- Run WorkerService: dotnet run --project ./WorkerService/WorkerService.csproj

You can run both projects in separate terminals to emulate simultaneous behavior.

## Approach & assumptions

Architecture
- DesktopApp is the UI layer; WorkerService runs periodic checks using a BackgroundService.
- The Repository class creates and uses a local SQLite database automatically on first use.

Data storage
- DB file: `%LOCALAPPDATA%/systemchecker.db` (Environment.SpecialFolder.LocalApplicationData).
- Schema (auto-created if missing):
- user_login: id, username, passwordHash, isLoggedIn
- system_status: id, bluetoothStatus, usbStatus, firewallStatus, lastUpdated
- Repository responsibilities:
- Create DB and schema if absent
- Register users and validate login by comparing stored passwordHash
- SetLoginStatus and IsLoggedIn (current implementation updates/reads all rows or the first row)

Key assumptions
- Single-user or single-session model (SetLoginStatus updates all rows; IsLoggedIn reads the first record).
- Passwords are stored as hashes (HashHelper should handle hashing and salting).
- Lightweight SQLite access: each DB operation opens its own connection.
