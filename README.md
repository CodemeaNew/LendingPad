# LendingPad Repository

## Overview
This repository contains the LendingPad project, which is structured as a .NET solution. It includes multiple projects such as `WebApi`, `Core`, `Data`, `Common`, and `BusinessEntities`. The solution is designed to be cross-platform, but some tasks may require specific configurations depending on the operating system.

## Repository Structure
- **BusinessEntities/**: Contains entity classes such as `User`, `Branch`, and others.
- **Common/**: Includes shared utilities and helper classes.
- **Core/**: Implements core services and factories.
- **Data/**: Contains repository implementations and data-related configurations.
- **WebApi/**: Hosts the ASP.NET Web API project, including controllers, configurations, and views.

## Prerequisites
- **.NET SDK**: Ensure you have the .NET SDK installed. You can download it from [Microsoft's .NET website](https://dotnet.microsoft.com/).
- **Homebrew**: For macOS users, Homebrew is recommended for managing dependencies.

## Building the Solution
To build the solution, navigate to the root directory and run the following commands:

```bash
# Build all projects except WebApi
cd /Users/hazel/LendingPad

dotnet build BusinessEntities/BusinessEntities.csproj -c Debug
dotnet build Common/Common.csproj -c Debug
dotnet build Core/Core.csproj -c Debug
dotnet build Data/Data.csproj -c Debug
```

## Running the Web API
On macOS, you can run the Web API using the following steps:

1. Navigate to the `WebApi` directory:
   ```bash
   cd /Users/hazel/LendingPad/WebApi
   ```

2. Build and run the Web API:
   ```bash
   dotnet run
   ```

## Windows-Specific Instructions
For Windows users, a PowerShell script is provided to simplify running the Web API:

1. Open PowerShell and navigate to the `scripts` directory:
   ```powershell
   cd /Users/hazel/LendingPad/scripts
   ```

2. Run the helper script:
   ```powershell
   ./run-webapi.ps1
   ```

This script builds the solution and launches IIS Express to host the Web API.

## Troubleshooting on macOS
- **Chocolatey Commands Fail**: If you encounter errors like `command not found` when running `choco`, it means Chocolatey is not installed. Chocolatey is a Windows-specific package manager and is not supported on macOS.
- **Homebrew Issues**: If a Homebrew command fails, ensure Homebrew is installed and updated:
  ```bash
  brew update && brew upgrade
  ```

## Contribution Guidelines
1. Fork the repository.
2. Create a new branch for your feature or bug fix.
3. Commit your changes with clear messages.
4. Submit a pull request for review.

## License
This project is licensed under the MIT License. See the LICENSE file for details.