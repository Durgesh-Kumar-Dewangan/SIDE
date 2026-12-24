# Project Architecture — ScreenStudio for Windows (`PROJECT_ARCHITECTURE.md`)

**Independent Windows Implementation** targeting **Windows 10 (2004 / Build 19041+) and Windows 11**, built with **C#, .NET 10, WinUI 3 (Windows App SDK), MVVM, Dependency Injection, Windows Graphics Capture, WASAPI, Direct3D 11 / Direct2D, Media Foundation, and FFmpeg**.

> **Independence Notice:** All code, schemas, file formats (`.wstudio` project bundle), and vector icons are independently designed and authored from behavioral and UI observations documented in the Turn 1 research deliverables. No proprietary source code or protected assets are copied.

---

## 1. Ten-Project Solution Layout (`/windows/ScreenStudio.sln`)

| # | Project | Target Framework | Responsibility | Key Dependencies |
|---|---|---|---|---|
| 1 | `ScreenStudio.Core` | `net10.0` | Domain models, `.wstudio` project schema, enums, settings, undo/redo command stack, preset engine, keyboard shortcut definitions, service interfaces, serialization | None (pure domain, cross-platform testable) |
| 2 | `ScreenStudio.Capture` | `net10.0-windows10.0.19041.0` | Monitor/Window/Area enumeration, Windows Graphics Capture (`GraphicsCaptureItem`), raw cursor stream capture (`WH_MOUSE_LL` / raw input), OS cursor exclusion, window resizing (`SetWindowPos`), desktop icon hiding, speaker-notes capture exclusion (`WDA_EXCLUDEFROMCAPTURE`), 2-second crash-recovery chunk flushing | `Core` |
| 3 | `ScreenStudio.Audio` | `net10.0-windows10.0.19041.0` | WASAPI microphone capture, live RMS/peak metering, WASAPI loopback (all apps + per-app process loopback via `ActivateAudioInterfaceAsync` on Win 10 20348+/Win 11), recording-time noise/AGC flags, audio enhancement pipeline interfaces (`Standard`, `NoiseReduction`, `Podcast`) | `Core` |
| 4 | `ScreenStudio.Camera` | `net10.0-windows10.0.19041.0` | Webcam enumeration & capture via `Windows.Media.Capture.MediaCapture` / Media Foundation, resolution negotiation, frame delivery, camera cutout segmentation interface, face-tracking framing interface, color looks & sharpen interfaces | `Core` |
| 5 | `ScreenStudio.Editor` | `net10.0` | Non-destructive timeline editing engine (clip split/trim/cut junction computation), zoom block management, mask block management, transcript-synced editing (filler removal, pause tightening, `CutVideo` vs `CutTranscript`, restore), auto-aspect-ratio reframing, project persistence service, undoable commands | `Core` |
| 6 | `ScreenStudio.Effects` | `net10.0` | Pure math/simulation engines: spring & Bezier zoom evaluator, cursor path smoothing (EMA/One-Euro), idle-fade curve, loop-cursor interpolation, click ripple state, optics-based motion blur vector calculator, 5-layout geometry solver (Fullscreen, Split, Overlay, Screen Only, Cutout), 8-dot anchor solver, mask opacity/rect interpolation | `Core` |
| 7 | `ScreenStudio.Rendering` | `net10.0-windows10.0.19041.0` | GPU frame compositor contracts using Direct3D 11 / Direct2D / Win2D (background wallpaper/gradient/color/image/blur, rounded screen card, inset border, classic/directional shadow, zoom/loupe lens shader, cursor sprite + motion blur + ripples, masks, camera layouts, captions, shortcut badges, reel safe-zone overlay) | `Core`, `Effects`, `Editor` |
| 8 | `ScreenStudio.Export` | `net10.0-windows10.0.19041.0` | FFmpeg CLI process orchestration & encoding presets (MP4 `720p`/`1080p`/`4K` up to `60 fps` with `h264_nvenc`/`h264_qsv`/`h264_amf`/`libx264`, GIF up to `1080p`), `.srt` subtitle writer, Windows clipboard copy hook, editable project package export, progress/cancellation reporting | `Core`, `Editor`, `Rendering` |
| 9 | `ScreenStudio.App` | `net10.0-windows10.0.19041.0` | WinUI 3 desktop application, Generic Host DI container, dark-first studio theme (`#05050A` / `#08080D` / `#12121A` / `#5B3DF5`), MVVM ViewModels, Main Dashboard, Floating Recording Bar, Speaker Notes window, Full Editor Shell (top toolbar, canvas + toolbars, 9-icon right rail + inspector panels, multi-lane timeline, presets popover), Export & Settings views | All projects except `Tests` |
| 10 | `ScreenStudio.Tests` | `net10.0` | xUnit unit tests covering `Core`, `Editor`, and `Effects` (undo/redo, presets matching, transcript cutting, cut junction badges, cursor smoothing, spring zoom math, layout solver, `.wstudio` JSON round-trip, `.srt` formatting) | `Core`, `Editor`, `Effects` |

---

## 2. Dependency Graph

```
ScreenStudio.Core  (no dependencies)
  ├── ScreenStudio.Editor
  ├── ScreenStudio.Effects
  ├── ScreenStudio.Capture   (Windows API)
  ├── ScreenStudio.Audio     (Windows API)
  ├── ScreenStudio.Camera    (Windows API)
  ├── ScreenStudio.Rendering (Windows API) ──► Effects, Editor
  └── ScreenStudio.Export    (Windows API) ──► Editor, Rendering

ScreenStudio.App (WinUI 3)
  └── Core, Editor, Effects, Capture, Audio, Camera, Rendering, Export

ScreenStudio.Tests (xUnit)
  └── Core, Editor, Effects
```

Keeping `Core`, `Editor`, `Effects`, and `Tests` on pure `net10.0` guarantees core business logic and math remain cleanly decoupled from WinUI 3 and Windows-only APIs.

---

## 3. Decoupled Recording Data Architecture (`.wstudio` Bundle)

Mirroring the core architectural insight documented in `COMPLETE_PRODUCT_RESEARCH.md`:

```
MyRecording.wstudio/
├── project.json          # Full non-destructive timeline, style, cursor, camera, zoom, mask, transcript, preset state
├── media/
│   ├── screen.mkv        # Raw screen capture (OS cursor excluded) — flushed incrementally every 2s for crash recovery
│   ├── webcam.mkv        # Optional synchronized webcam stream
│   ├── mic.wav           # Optional microphone PCM stream (48 kHz)
│   └── sysaudio.wav      # Optional system audio loopback PCM stream (48 kHz)
├── telemetry/
│   ├── cursor.bin        # Timestamped (x, y, cursorType, buttonState, clickEvent) decoupled from video frames
│   └── keystrokes.bin    # Optional keyboard events for shortcut overlay visualization
├── recovery/
│   └── manifest.json     # Updated every 2s during active capture for power-loss recovery
└── assets/
    └── custom-bg.*       # Imported/pasted background image if used
```

Because cursor telemetry is decoupled from video frames, **cursor size, style, illustrated variants, smoothing, motion blur, idle hiding, end-looping, click ripples, and automatic zoom** are all evaluated **non-destructively in real time** during preview and export.

---

## 4. Windows Platform API Mapping

| Capability | Reference (macOS) | Windows 10 / 11 API / Technology | OS Requirement / Notes |
|---|---|---|---|
| Screen / Window / Area Capture | `ScreenCaptureKit` | `Windows.Graphics.Capture` (`Direct3D11CaptureFramePool`, `GraphicsCaptureSession.IsCursorCaptureEnabled = false`) | Win 10 1903+ (`IsCursorCaptureEnabled` requires Win 10 2004 / Build 19041+) |
| Global Cursor Telemetry | macOS event tap | `SetWindowsHookEx(WH_MOUSE_LL)` + `GetCursorInfo` + `QPC` monotonic timestamp sync | Win 10/11 |
| Global Hotkey (Start/Stop) | macOS global hotkey | `RegisterHotKey` / `WM_HOTKEY` | Win 10/11 |
| Window Highlight & Exact Resize | Accessibility / CGWindow | `EnumWindows`, `DwmGetWindowAttribute(DWMWA_EXTENDED_FRAME_BOUNDS)`, `SetWindowPos` | Win 10/11 |
| Hide Desktop Icons | Finder desktop toggle | `FindWindow("Progman"/"WorkerW")` → `SHELLDLL_DefView` → `SysListView32` `ShowWindow(SW_HIDE/SW_SHOW)` | Win 10/11 |
| Speaker Notes Capture Exclusion | `NSWindow.sharingType = .none` | `SetWindowDisplayAffinity(hwnd, WDA_EXCLUDEFROMCAPTURE)` | Win 10 2004+ (Build 19041+) |
| Microphone Capture & Metering | CoreAudio / AVAudioEngine | WASAPI (`IAudioClient`, `IAudioCaptureClient`, `MMDeviceEnumerator`) | Win 10/11 |
| System Audio (All Apps) | ScreenCaptureKit audio | WASAPI loopback (`AUDCLNT_STREAMFLAGS_LOOPBACK`) | Win 10/11 |
| System Audio (Per-App) | ScreenCaptureKit app filter | Process Loopback Capture (`AUDIOCLIENT_PROCESS_LOOPBACK_PARAMS` via `ActivateAudioInterfaceAsync`) | **Win 10 Build 20348+ / Win 11** |
| Webcam Capture | AVFoundation | `Windows.Media.Capture.MediaCapture` / Media Foundation | Win 10/11 |
| GPU Composition & Shaders | Metal / CoreImage | Direct3D 11 + Direct2D + HLSL pixel shaders (Loupe refraction, directional motion blur, rounded mask, drop shadow) | Win 10/11 |
| Local Transcription | Whisper / Apple Speech | Local Whisper (`Whisper.net` / `ONNX Runtime`) in Milestone 8 | Win 10/11 (optional model download) |
| Camera Cutout (BG Removal) | Vision person segmentation | `ONNX Runtime` (DirectML GPU acceleration) segmentation model in Milestone 6 | Win 10/11 |
| Face Tracking | Vision face detector | `Windows.Media.FaceAnalysis.FaceDetector` or ONNX model in Milestone 6 | Win 10/11 |
| Video/GIF Encoding | VideoToolbox | `FFmpeg` subprocess with HW encoders (`h264_nvenc`, `h264_qsv`, `h264_amf`) falling back to `libx264` / `palettegen` GIF | External FFmpeg binary bundled/PATH |
| Clarity Upscaling (`6.5×`) | Custom CoreML model | Planned as DirectML/ONNX super-resolution shader or bicubic+CAS sharpening fallback (clearly flagged — macOS proprietary model is unavailable) | Milestone 7 |
| iOS USB Device Recording | QuickTime / CoreMediaIO | **Platform Limitation:** Requires Apple USB muxing (`usbmuxd`/QuickTime protocol not natively available on Windows). Documented honestly as deferred/external-driver feature. | See `KNOWN_ISSUES.md` |
| Cloud Features (Links, Shared Projects, Cloud STT, AI VO) | Screen Studio Cloud | **Out of Scope / Optional:** No proprietary backend server exists; local-only equivalents (local `.wstudio` zip export, local `.srt`, local transcription) prioritized. | See `KNOWN_ISSUES.md` |

---

## 5. MVVM & Dependency Injection Flow (`ScreenStudio.App`)

- **`App.xaml.cs`** builds a `Microsoft.Extensions.Hosting.IHost` registering:
  - Singletons: `IProjectStore`, `IPresetService`, `ISettingsService`, `IShortcutRegistry`, `IUndoRedoService`, `INavigationService`, `ICaptureCoordinator`, `IAudioCaptureService`, `ICameraCaptureService`, `IExportService`, `IRenderPipeline`.
  - Transient / Scoped ViewModels: `ShellViewModel`, `DashboardViewModel`, `RecordingBarViewModel`, `SpeakerNotesViewModel`, `EditorViewModel`, `StyleInspectorViewModel`, `CursorInspectorViewModel`, `CameraInspectorViewModel`, `ZoomInspectorViewModel`, `MaskInspectorViewModel`, `TranscriptInspectorViewModel`, `CaptionsInspectorViewModel`, `AudioInspectorViewModel`, `ShortcutsInspectorViewModel`, `MotionInspectorViewModel`, `PresetsViewModel`, `TimelineViewModel`, `ExportDialogViewModel`, `SettingsViewModel`.
- **Observable State:** Uses `CommunityToolkit.Mvvm` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`).
- **UI Navigation:**
  - `DashboardView` — Project library (create/open/import `.wstudio`, launch Recording Bar, open Settings)
  - `RecordingBarWindow` — Translucent floating capsule (`Display | Window | Area | Device`, Camera/Mic/System Audio selectors, Folder, `⚙`, `Start recording`)
  - `SpeakerNotesWindow` — Floating teleprompter excluded from capture (`Play`, `Prompter Speed`, `Notepad opacity`, `Font size`)
  - `EditorView` — Reference-matched 4-region editor (Top Toolbar, Canvas + Top Strip + Left Adaptive Rail, 9-icon Right Sidebar Rail + Inspector Panel Switcher, Bottom Multi-Lane Timeline + Transport)
  - `ExportDialog` — Resolution (`720p`/`1080p`/`4K`), FPS (up to `60 fps`), format (`MP4`/`GIF`/`.srt`/Project Package), hardware encoder option
  - `SettingsView` — General, Capture defaults, Global shortcut, Audio/STT engine, FFmpeg path, Privacy/Analytics opt-out

---

## 6. Color Tokens & Typography (`Styles/StudioTheme.xaml`)

Derived from `UI_DESIGN_ANALYSIS.md`:
- `CanvasVoidBrush`: `#05050A`
- `TitlebarBrush`: `#08080D`
- `InspectorSurfaceBrush`: `#12121A`
- `PanelBorderBrush`: `#1AFFFFFF` (~10% white subtle border)
- `ControlSurfaceBrush`: `#1E1E2B`
- `ControlHoverBrush`: `#2A2A3B`
- `AccentBrush`: `#5B3DF5` (Hover: `#6B50FF`, Bright dot/toggle: `#6344FF`)
- `ClipTrackBrush`: `#C98212` → `#E5A21E` (amber/gold)
- `ZoomTrackBrush`: `#5D4BFF` → `#7B61FF` (royal violet)
- `MaskTrackBrush`: `#8E4367` → `#B55380` (rose/magenta)
- `CutBadgeBrush`: `#EAB308` (yellow teardrop)
- `TextPrimaryBrush`: `#FFFFFF`
- `TextSecondaryBrush`: `#9A9AA8`
- `TextMutedBrush`: `#6C6C7B`
- Font Family: `Segoe UI Variable Text`, `Inter`, `Segoe UI` (with tabular numeric styling for timecodes and dimension readouts).
