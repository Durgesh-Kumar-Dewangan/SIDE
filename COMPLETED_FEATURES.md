# Completed Features (`COMPLETED_FEATURES.md`)

> **Verification Legend:**
> - **Implemented & Statically Validated** — Full C# / XAML code written and validated structurally (XML, `.sln`, project references, namespaces) on Linux. **NOT yet compiled or runtime-tested on Windows 10/11** due to missing .NET 10 SDK / WinUI 3 toolchain on this host.
> - **Verified on Windows** — Compiled, unit-tested, and visually verified running on Windows 10/11. *(None yet — awaiting Windows build environment.)*

---

## Milestone 1 — Foundation, Core Logic & Reference-Matched UI Shell

### Solution & Architecture (`Implemented & Statically Validated`)
- 10-project .NET 10 solution (`/windows/ScreenStudio.sln`) with `Directory.Build.props` and `Directory.Packages.props` (Central Package Management).
- Strict separation: pure `net10.0` domain/editor/effects/test assemblies vs `net10.0-windows10.0.19041.0` platform assemblies (`Capture`, `Audio`, `Camera`, `Rendering`, `Export`, `App`).
- `Microsoft.Extensions.Hosting` DI container bootstrapping in `ScreenStudio.App/App.xaml.cs`.
- `CommunityToolkit.Mvvm` ViewModel layer (`ObservableObject`, commands, property change notifications).

### Domain Models & Pure Core Logic (`ScreenStudio.Core`, `Editor`, `Effects` — `Implemented & Statically Validated`)
- Complete `.wstudio` project bundle schema (`StudioProject`, `TimelineClip`, `CutJunction`, `ZoomSegment`, `MaskSegment`, `TranscriptSegment`, `TranscriptWord`, `CaptionStyle`, `BackgroundSettings`, `InsetSettings`, `ShadowSettings`, `CursorSettings`, `CameraSettings`, `AudioSettings`, `RecordingConfiguration`, `SpeakerNotesSettings`, `PresetDefinition`, `AppSettings`).
- Generic undo/redo command stack (`IUndoRedoService` / `UndoRedoService`) with composite command support and toast notification messages.
- Preset matching engine (`PresetService`): exact-match detection (`Matches project`), apply preset, create/rename/delete/duplicate preset, explicit manual-update semantics.
- Timeline editing engine (`TimelineEditorService`): non-destructive clip trim, split at playhead, delete range with automatic cut-junction duration badges (`0.3s`, `1.0s`, `2.0s`), add/move/trim zoom blocks, add/move/trim/disable masks, segment insertion.
- Transcript editing engine (`TranscriptEditorService`): `Remove filler words`, `Tighten pauses` (shortens long gaps leaving configurable breath padding), `Cut video` (`Delete`), `Cut transcript only` (`Ctrl+Delete`), `Restore` cut segments, `Show deleted text` toggle state, `.srt` subtitle export generator.
- Effects math engine (`EffectsEngine`): spring-damped zoom curve evaluator, cursor smoothing (EMA filter), idle cursor fade opacity evaluator, loop-cursor return interpolation, click ripple decay, 5-layout bounding-rect solver (`Fullscreen`, `Split`, `Overlay`, `ScreenOnly`, `Cutout`), 8-dot perimeter camera anchor calculator (no center dot), mask highlight/sensitive-data geometry resolver.
- Keyboard shortcut registry (`ShortcutRegistry`): confirmed bindings mapped to Windows equivalents (`Ctrl+K` Command menu, `Ctrl+Z` Undo, `Delete` Cut video, `Ctrl+Delete` Cut transcript only, `Ctrl+V` Paste background image) + configurable Global Record shortcut slot.
- Project JSON persistence (`ProjectStore`) using `System.Text.Json`.

### Dark-First WinUI 3 UI Shell (`ScreenStudio.App` — `Implemented & Statically Validated`)
- Studio dark theme resource dictionary matching documented colors (`#05050A`, `#08080D`, `#12121A`, `#1E1E2B`, `#5B3DF5`, amber Clip track `#C98212`→`#E5A21E`, purple Zoom track `#5D4BFF`→`#7B61FF`, rose Mask track `#8E4367`→`#B55380`).
- **Main Dashboard View:** Project list/cards, New Recording launcher, Open/Import `.wstudio` action, Settings access.
- **Floating Recording Bar Window:** Close (`×`), Capture mode selector (`Display | Window | Area | Device`), Camera dropdown (with `Max camera resolution`, `Hide camera preview`, `Don't record camera`), Mic dropdown (with live level bar visual + `Reduce noise and normalize volume`, `Disable auto gain control`, `Don't record microphone`), System Audio dropdown (All apps / Selected apps / Don't record), Folder shortcut, Settings (`⚙`), `Start recording` split button.
- **Speaker Notes (Teleprompter) Window:** Translucent dark window with `Play` auto-scroll toggle, `Prompter Speed`, `Notepad opacity`, `Font size` + `Reset`, and Win32 `WDA_EXCLUDEFROMCAPTURE` hook helper.
- **Video Editor Shell:**
  - Top toolbar: Folder, Trash, centered `<Name>.wstudio`, Command menu (`Ctrl+K`), Undo/Redo, `Presets ⌄` flyout (`Matches project`, `Click to apply`, per-row gear menu, manual-update warning, `New preset name...` + `Create new preset`), purple `Export` button.
  - Canvas top utility strip: Aspect ratio dropdown (`Auto`, `Wide 16:9`, `Square 1:1`, `Portrait 4:5`, `Vertical 9:16`), `Crop`, conditional `Reel mode` (`Off`/`Instagram`/`TikTok`/`YouTube`), `Preview quality Full`, Canvas zoom `−`/`+`.
  - Adaptive left floating canvas toolbar (4 icons in screen-only mode; 9 icons when camera layer present).
  - Preview stage with interactive visual representation of background, padding, inset border, shadow, screen card, camera layout (positioned via 8-dot anchor grid), active mask box, reel safe-area chrome, and toast overlay (`"Removed X.Xs — Ctrl+Z to undo"`).
  - 9-icon right sidebar rail with active purple indicator dot and dynamic inspector switcher:
    1. Style (`Wallpaper`, `Gradient`, `Color`, `Image`, `Unsplash`, `Padding`, `Inset` with size/color/opacity/XY pad, `Shadow` with strength & `Classic | Directional`)
    2. Cursor (`Cursor size`, 6 style tiles + 7 illustrated variants, `Always use pointer cursor`, `Hide cursor if not moving`, `Loop cursor position` + duration, `Hide cursor`, `Click effect` header)
    3. Camera (`Hide camera`, `Default layout` visual cards, 8-dot `Camera Position` anchor grid — no center dot)
    4. Face / Camera Enhance (enabled when camera present, dimmed when absent — matches observed UI)
    5. Captions
    6. Transcript (`← Close Transcript editor`, `Remove N filler words`, `Tighten N pauses`, inline editable words, `Cut video`/`Cut transcript`/`Restore`/`Play` actions, `Show deleted text` toggle)
    7. Audio (`Standard`, `Noise reduction`, `Podcast`)
    8. Shortcuts
    9. Motion / Device Frame
    - Contextual sub-editors: **Zoom Editor** (`Zoom style`, `Instant animation`, `Zoom position`, `Zoom level`) and **Mask Editor** (`Mask type`, `Focus timeline on mask start`, `Highlight mask opacity`, `Disable`).
  - Bottom Multi-Lane Timeline & Transport: Scissors split, current/total timecode, Skip back/Play-Pause/Skip forward, waveform toggle, speed selector (`1x`), timeline zoom slider, ruler, active & hover playhead guides, amber `Clip` lane with cut junction badges, purple `Zoom` lane with `+` insertion button, rose `Masks` lane with `+` insertion button.
- **Export Dialog Shell** & **Settings View Shell** wired to real ViewModels and `SettingsService`/`ExportService` contracts.
- **Unit Test Suite (`ScreenStudio.Tests`):** xUnit tests covering undo/redo, presets, timeline editing, transcript editing, `.srt` export, effects math, and layout solver.

*(No runtime recording/FFmpeg/Direct3D backend features are claimed complete yet — those are scheduled in Milestones 2–8 and tracked in `PENDING_FEATURES.md`.)*
