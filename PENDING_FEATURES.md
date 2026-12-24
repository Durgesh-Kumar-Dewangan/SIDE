# Pending Features (`PENDING_FEATURES.md`)

Consolidated checklist mapped directly from `COMPLETE_FEATURE_INVENTORY.md` to Milestones 2–10. Every documented Screen Studio feature is accounted for.

---

## Milestone 2 — Screen Recording Engine (`ScreenStudio.Capture`)
- [ ] Whole display capture (`Windows.Graphics.Capture` monitor capture) `[V+W]`
- [ ] Single window capture with dimmed backdrop highlight overlay + app icon/name/dimensions readout `[V+W]`
- [ ] Custom rectangular area capture + interactive `Adjust recording area` overlay `[V+W]`
- [ ] Decoupled OS cursor exclusion (`GraphicsCaptureSession.IsCursorCaptureEnabled = false`) + high-precision `WH_MOUSE_LL` telemetry writer (`cursor.bin`) `[W]`
- [ ] One-click `Resize recorded window` exact dimensions presets (`SetWindowPos`) `[V+W]`
- [ ] `Hide desktop icons` toggle during recording (`SysListView32` show/hide with crash-safe restore) `[V+W]`
- [ ] Pause and resume recording inside a single session `[W]`
- [ ] Pre-recording countdown timer `[W]`
- [ ] Global start/stop recording hotkey (`RegisterHotKey`) `[W]`
- [ ] Crash recovery autosave flushing chunks & manifest every 2 seconds + recovery prompt `[W]`
- [ ] Speaker notes live auto-scroll playback + persistent exclusion from capture (`WDA_EXCLUDEFROMCAPTURE`) `[V+W]`

## Milestone 3 — Audio & Webcam Recording (`ScreenStudio.Audio`, `ScreenStudio.Camera`)
- [ ] WASAPI microphone enumeration, selection, and PCM capture `[V+W]`
- [ ] Live hardware microphone level metering bar in floating recording bar `[V]`
- [ ] Recording-time mic processing (`Reduce noise and normalize volume`, `Disable auto gain control`) `[V]`
- [ ] System audio loopback capture — all apps `[V+W]`
- [ ] System audio per-app capture — process loopback checklist (Win 10 20348+ / Win 11) `[V+W]`
- [ ] Webcam device enumeration, `Max camera resolution` negotiation, and capture via `MediaCapture` `[V+W]`
- [ ] Floating rounded-square live webcam self-view during recording setup (`Hide camera preview` toggle) `[V]`
- [ ] Click sound effects playback / mixing `[W]`

## Milestone 4 — Video Editor & Media Playback (`ScreenStudio.Editor`, `ScreenStudio.Rendering`)
- [ ] External video file import (`.mp4`, `.mkv`, `.mov`, `.webm`) into `.wstudio` project `[W]`
- [ ] Live decoded video playback synchronized with timeline playhead & cut segments `[V+W]`
- [ ] Real audio waveform extraction and rendering inside amber `Clip` lane `[V]`
- [ ] Drag-to-resize trim handles on Clips, Zooms, and Masks in timeline `[V+W]`
- [ ] Click/drag scrubbing with dual playheads (active purple + hover gray ghost) `[V]`
- [ ] Interactive `Crop` editor overlay `[V+W]`
- [ ] Variable clip playback speed selector & automatic `Speed up typing` detection `[W]`
- [ ] Project bundle Trash/Restore and Folder reveal in File Explorer `[V]`

## Milestone 5 — Automatic Zoom & Cursor Effects (`ScreenStudio.Effects`, `ScreenStudio.Rendering`)
- [ ] Automatic zoom generation from decoupled mouse click/activity telemetry `[V+W]`
- [ ] GPU `Classic` zoom full-frame smooth pan/zoom shader with spring physics `[V+W]`
- [ ] GPU `Glass Loupe` circular magnifying lens shader with refraction & chromatic aberration rim `[V+W]`
- [ ] Smart framing avoiding webcam overlay during zoom `[W]`
- [ ] Optics-based directional motion blur HLSL shader `[V+W]`
- [ ] High-resolution cursor sprite renderer (6 styles + 7 illustrated variants) `[V+W]`
- [ ] Live cursor click animations (circle/ripple) `[V+W]`
- [ ] Smooth cursor movement & loop cursor return wired to live playback `[V+W]`
- [ ] Upscaling / debanding pass during high zoom (DirectML/ONNX super-res or CAS fallback; note proprietary `6.5× Clarity` macOS model unavailable) `[V+W]`

## Milestone 6 — Camera Effects & Background Customization (`ScreenStudio.Camera`, `ScreenStudio.Rendering`)
- [ ] Smooth animated GPU morphing between all 5 camera layouts (`Fullscreen`, `Split`, `Overlay`, `Screen only`, `Cutout`) `[V+W]`
- [ ] On-device webcam background removal (`Camera cutout`) via ONNX Runtime + DirectML `[V+W]`
- [ ] `Hide during silence` webcam auto-toggle driven by voice activity detection `[W]`
- [ ] Local `Face tracking` dynamic framing crop `[W]`
- [ ] `Camera looks` color grading presets + strength slider `[W]`
- [ ] Webcam `Sharpen` shader without edge halos `[W]`
- [ ] Live `Unsplash` photo search API integration (requires user/server Unsplash API key config) + attribution `[V+W]`
- [ ] Drag-and-drop & `Ctrl+V` clipboard image loading for Background Image + GPU Gaussian `Background blur` `[V+W]`
- [ ] Interactive 2D XY pad dragging for `Inset position` + full `Shadow` angle/distance/softness shaders `[V+W]`
- [ ] On-canvas drag-to-draw mask creation with 8 draggable resize/move handles + `Sensitive Data` blur/inpaint shader `[V+W]`
- [ ] Bundled original curated wallpapers (`★`, `macOS`-style, `Spring`, `Sunset`, `Radiant`) `[V+W]`
- [ ] iPhone / iPad device bezel mockup frames (for imported mobile videos) `[V+W]`

## Milestone 7 — Rendering & Export Engine (`ScreenStudio.Export`)
- [ ] Offscreen Direct3D 11 frame compositor feeding raw frames to FFmpeg stdin/pipe
- [ ] MP4 export (`720p`, `1080p`, `4K`, up to `60 fps`) with HW encoder detection (`h264_nvenc`, `h264_qsv`, `h264_amf`, `libx264` fallback) & compression presets `[W]`
- [ ] GIF export (up to `1080p`, palette-optimized looping GIF) `[W]`
- [ ] Copy finished video to Windows clipboard `[W]`
- [ ] Export editable `.wstudio` project package (zip/folder up to 20 GB) `[W]`
- [ ] Background music track looping & audio enhancement DSP (`Noise reduction`, `Podcast`) applied on export `[V+W]`
- [ ] Export progress bar, ETA, cancellation, and open-in-Explorer action

## Milestone 8 — Transcription, Captions, Settings & Shortcuts
- [ ] Local on-device speech-to-text transcription (`Whisper.net` / ONNX) producing word-level timestamps `[V+W]`
- [ ] Animated on-canvas & exported captions rendering with customizable style presets `[V+W]`
- [ ] Keyboard shortcut keystroke recorder & on-screen overlay rendering (`⌘` / `Ctrl` panel) `[W]`
- [ ] Command menu (`Ctrl+K`) searchable quick-action overlay `[V+W]`
- [ ] Shareable team presets import/export JSON `[W]`
- [ ] Full persisted Preferences / Settings dialog wiring (global hotkey, default folders, FFmpeg path, analytics opt-out) `[W]`
- [ ] Auto-reflow verification across `Auto`, `16:9`, `1:1`, `4:5`, `9:16` + live `Reel mode` safe zones `[V+W]`

## Milestone 9 — Integration Testing, Optimization & Bug Fixing
- [ ] End-to-end record → edit → render → verify pipeline tests on Windows 10 & Windows 11
- [ ] GPU memory profiling for 4K 60 fps captures and multi-layer effects
- [ ] High-DPI & multi-monitor capture scaling fixes
- [ ] Accessibility, tooltips, keyboard focus navigation audit

## Milestone 10 — Packaging & Installer
- [ ] MSIX / self-contained Windows x64 installer packaging
- [ ] Optional FFmpeg binary license check & bundling strategy
- [ ] Release verification checklist & user guide

## Platform-Limited / External-Backend Items (Tracked Honestly)
- [ ] **iOS device recording via USB** `[V+W]` — Requires proprietary Apple USB media protocols (`usbmuxd`/CoreMediaIO) unavailable natively on Windows; deferred pending viable open-source/third-party bridge evaluation.
- [ ] **Cloud features (Shareable links, Private links, Timestamped comments, View counts, Cloud STT, AI voiceover)** `[W]` — Require a hosted backend server and third-party cloud services; intentionally excluded from offline-first local Windows app unless a backend is requested later.
- [ ] **Proprietary `6.5× Clarity` macOS upscaling model** `[V+W]` — Cannot be extracted or replicated verbatim; will provide an independent DirectML/shader upscaler fallback in Milestone 5/7.
