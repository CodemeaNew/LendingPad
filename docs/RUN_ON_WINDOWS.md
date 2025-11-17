# Running the WebApi project (Windows)

This repository contains a classic ASP.NET MVC/Web API project (`WebApi`) that targets .NET Framework 4.7.2. That project and Visual Studio web tooling are Windows-only.

Quick steps to run the WebApi locally on Windows:

1. Ensure prerequisites are installed:
   - Visual Studio (recommended) or Visual Studio Build Tools with the **ASP.NET and web development** workload.
   - .NET Framework 4.7.2 Developer Pack (if not present).
   - IIS Express (comes with Visual Studio).

2. From a Windows PowerShell prompt, run the helper script included in `scripts/run-webapi.ps1`:

```powershell
# from repo root (adjust path as needed)
.\scripts\run-webapi.ps1 -SolutionRoot 'C:\path\to\LendingPad' -Port 49834
```

The script will:
- Build `SampleProject.sln` (Debug)
- Launch IIS Express with the `WebApi` project's physical path on the port specified (default 49834)

Notes:
- You cannot run the `WebApi` project on macOS using `dotnet` because it targets the full .NET Framework and depends on Visual Studio web targets.
- If you need cross-platform hosting, consider migrating to ASP.NET Core (non-trivial).
