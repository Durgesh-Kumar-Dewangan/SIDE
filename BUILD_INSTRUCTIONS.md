# Build Instructions — ScreenStudio for Windows (`BUILD_INSTRUCTIONS.md`)

> **Important:** This project targets **Windows 10 (2004 / Build 19041+) and Windows 11** using **C#, .NET 10, and WinUI 3 (Windows App SDK)**. It **cannot** be compiled or executed inside a Linux container.

---

## 1. Prerequisites (Windows 10/11 Machine)

1. **Operating System:** Windows 10 Version 2004 (Build 19041) or later, or Windows 11 (recommended for per-app WASAPI loopback capture, which requires Build 20348+).
2. **.NET 10 SDK:** Install the latest .NET 10 SDK (`dotnet --version` should report `10.0.x`).
3. **Visual Studio 2026 (or 2022 17.12+ with .NET 10 support)** with workloads:
   - *.NET desktop development*
   - *Windows application development* (WinUI 3 / Windows App SDK C# templates)
4. **Windows SDK:** Windows 10/11 SDK (`10.0.19041.0` or newer; `10.0.22621.0` recommended).
5. **Developer Mode (optional for unpackaged/debug):** Enable **Developer Mode** in Windows Settings → *System → For developers* if running packaged MSIX debugging.
6. **FFmpeg (for Milestones 7+ export):** Install `ffmpeg` on `PATH` (e.g., `winget install Gyan.FFmpeg`) or configure its path in the app's **Settings → Export**.

---

## 2. Solution Location

All Windows source code lives inside:

```
windows/
├── ScreenStudio.sln
├── Directory.Build.props
├── Directory.Packages.props
└── src/
    ├── ScreenStudio.Core/
    ├── ScreenStudio.Editor/
    ├── ScreenStudio.Effects/
    ├── ScreenStudio.Capture/
    ├── ScreenStudio.Audio/
    ├── ScreenStudio.Camera/
    ├── ScreenStudio.Rendering/
    ├── ScreenStudio.Export/
    ├── ScreenStudio.App/
    └── ScreenStudio.Tests/
```

---

## 3. Command-Line Restore, Build & Test (Windows)

Run from PowerShell in the `windows/` directory:

```powershell
# 1. Restore NuGet packages (Central Package Management)
dotnet restore ScreenStudio.sln

# 2. Build all pure .NET 10 core/editor/effects libraries + run unit tests
dotnet test src/ScreenStudio.Tests/ScreenStudio.Tests.csproj -c Debug

# 3. Build the full WinUI 3 application (x64)
dotnet build src/ScreenStudio.App/ScreenStudio.App.csproj -c Debug -p:Platform=x64

# 4. Run the WinUI 3 application
dotnet run --project src/ScreenStudio.App/ScreenStudio.App.csproj -p:Platform=x64
```

### Optional: Testing Only Cross-Platform Libraries on Linux/macOS
If `.NET 10 SDK` is installed on Linux/macOS, the 4 non-Windows projects compile and pass tests directly:
```bash
dotnet test windows/src/ScreenStudio.Tests/ScreenStudio.Tests.csproj
```

---

## 4. Visual Studio Instructions

1. Open `windows/ScreenStudio.sln` in Visual Studio.
2. Set **`ScreenStudio.App`** as the Startup Project.
3. Choose configuration **`Debug`** and platform **`x64`** (not `Any CPU` — WinUI 3 requires explicit architecture `x64` or `arm64`).
4. Press **F5** to build and launch.
5. Open **Test Explorer** to run `ScreenStudio.Tests`.

---

## 5. First-Time Package Version Check

`Directory.Packages.props` uses Central Package Management with current .NET 10 / Windows App SDK versions. If NuGet reports a newer patch version for `Microsoft.WindowsAppSDK`, `CommunityToolkit.Mvvm`, `Microsoft.Extensions.Hosting`, or `xunit`, update the single centralized version entry in `windows/Directory.Packages.props`.
