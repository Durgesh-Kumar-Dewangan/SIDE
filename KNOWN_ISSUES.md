# Known Issues & Honest Limitations (`KNOWN_ISSUES.md`)

---

## 1. Environment & Build Verification Blockers (Critical)

| ID | Issue | Impact | Next Step |
|---|---|---|---|
| **ENV-01** | **Linux container has no .NET 10 SDK (`NO_DOTNET`)** | `dotnet restore`, `dotnet build`, and `dotnet test` could **not** be executed on this host. | Run `BUILD_INSTRUCTIONS.md` steps on Windows 10/11 (or CI with `windows-latest` runner). |
| **ENV-02** | **WinUI 3 / Windows App SDK / Direct3D / WASAPI / Windows Graphics Capture are Windows-only** | Cannot compile, launch, or visually screenshot-verify `ScreenStudio.App`, `Capture`, `Audio`, `Camera`, `Rendering`, or `Export` on Linux. | Verify visually and functionally on Windows 10/11 before starting Milestone 2. |

*Mitigation Applied:* All `.sln`, `.csproj`, `.xaml`, and `.cs` files have been statically validated via script for XML well-formedness, matching `x:Class` ↔ code-behind classes, GUID consistency, valid project reference graphs, and zero missing/broken internal references.

---

## 2. Unobserved Reference UI Screens (Design Approximation Flag)

Per `UI_DESIGN_ANALYSIS.md` and `COMPLETE_PRODUCT_RESEARCH.md`, the following screens were **not shown** in any uploaded screenshot or video, so Milestone 1 designs them cleanly to match the confirmed dark-first Screen Studio visual system:

- **Main Project Dashboard / Browser** (only Folder/Trash icons were observed)
- **Export Dialog** (specifications taken from website `#sharing`)
- **Application Preferences / Settings Window**
- **Command Menu (`Ctrl+K` / `⌘K`) Popover**
- **Crop Tool Editor Overlay**
- **Captions Customization Panel** (rail icon observed, interior unobserved)
- **Editor Audio Panel** (rail icon observed, widget seen on website)
- **Keyboard Shortcuts Overlay Panel** (rail icon observed, interior unobserved)
- **Motion / Bezier Panel** (rail icon observed, interior unobserved)
- **Recording Bar `⚙ ⌄` dropdown** and **`Start recording ⌄` split menu**
- **Preset row `⚙` context menu**
- **Shadow Angle / Distance / Softness sliders** (advertised on website; only Strength + `Classic | Directional` visible in `v-shadow`)

---

## 3. Genuine Platform / Technical Limitations

| ID | Feature | Honest Status |
|---|---|---|
| **PLAT-01** | **Per-App System Audio Capture** | Supported natively via WASAPI Process Loopback (`AUDIOCLIENT_PROCESS_LOOPBACK_PARAMS`), which requires **Windows 10 Build 20348+ (Windows Server 2022 / Windows 11)**. Older Windows 10 builds can only use all-apps loopback. |
| **PLAT-02** | **OS Cursor Exclusion in Capture** | `GraphicsCaptureSession.IsCursorCaptureEnabled` requires **Windows 10 Build 19041+ (2004)**. |
| **PLAT-03** | **Speaker Notes Capture Exclusion** | `WDA_EXCLUDEFROMCAPTURE` requires **Windows 10 Build 19041+ (2004)**. Older builds render a black rectangle instead of hiding the window. |
| **PLAT-04** | **iOS Device Recording over USB (`Device` mode)** | Relies on Apple's proprietary USB mux/QuickTime protocol not built into Windows. The `Device` tab is included in the architecture and UI cleanly marked as *unsupported on Windows without external companion bridge* rather than faked. |
| **PLAT-05** | **6.5× Clarity AI Upscaler** | Screen Studio's proprietary model trained on macOS/SwiftUI screenshots is unavailable. Planned Windows equivalent uses independent DirectML/ONNX upscaling or FidelityFX CAS sharpening fallback. |
| **PLAT-06** | **Cloud Services (Shareable Links, Cloud Transcription, AI Voiceover, Shared Team Presets)** | No backend server exists in this offline-first desktop project. Local equivalents (`.wstudio` package export, `.srt` export, local Whisper STT planned in Milestone 8) are prioritized. |
| **PLAT-07** | **Unsplash Live Search** | Real Unsplash photo search requires an API key configured in Settings (or user-supplied proxy). Milestone 1 displays clear configuration state instead of fake stock search results. |
| **PLAT-08** | **XAML NuGet Package Minor Versions** | Because `dotnet restore` could not run on Linux, NuGet package versions in `Directory.Packages.props` (`Microsoft.WindowsAppSDK`, `CommunityToolkit.Mvvm`, etc.) should be validated on first Windows restore and bumped if a newer stable patch is required for .NET 10. |

---

## 4. Milestone 1 Scope Clarification

In accordance with strict honesty rules:
- **Milestone 1** builds the **complete solution structure, DI container, MVVM layer, real pure-domain engines (`Core`, `Editor`, `Effects`), unit tests, and full reference-matched WinUI 3 UI shell**.
- **Native Windows hardware backends** (`Capture`, `Audio`, `Camera`, `Rendering`, `Export`) contain real architectural contracts and documented platform service implementations with explicit `NotSupportedException` / Milestone-tagged readiness status where hardware capture/encoding is scheduled in **Milestones 2–7** — **no fake recordings or dummy exports are disguised as working features**.
