# Screen Studio — Complete Feature Inventory (`COMPLETE_FEATURE_INVENTORY.md`)

**Legend (Verification Status):**
- **`[V+W]`** — **Confirmed in Video/Screenshot AND Advertised on Website**
- **`[V]`** — **Observed in Video/Screenshot UI** (details go beyond or weren't detailed on the website)
- **`[W]`** — **Advertised on Website Only** (no uploaded video/screenshot demonstrates the feature directly)

---

## 1. Screen Recording
- **Whole display recording** `[V+W]` — Capture entire monitor (`Display` mode in recording bar).
- **Single window recording** `[V+W]` — Capture a specific application window with app-icon overlay highlight (`Window` mode).
- **Custom area recording** `[V+W]` — Capture a selected region of the screen (`Area` mode; `Adjust recording area` floating button seen in `v-recording`).
- **iOS device recording via USB** `[V+W]` — Record iPhone or iPad directly over USB with nothing installed on the device (`Device` mode in recording bar).
- **Independent cursor data capture** `[W]` — Records screen ignoring OS cursor, separately captures precise synchronized cursor coordinates/state for post-production effects.
- **Pause and resume recording** `[W]` — Stop mid-take, tidy up, and continue inside the same recording.
- **Countdown before recording** `[W]` — Short pre-roll countdown before capture starts.
- **Global start/stop shortcut** `[W]` — Start and stop recordings from anywhere on macOS.
- **Native ScreenCaptureKit engine** `[W]` — Hardware-friendly macOS capture backend (macOS Ventura 13.1+).
- **Crash recovery / autosave every 2 seconds** `[W]` — Saves recording continuously to disk every 2s so power loss/crashes remain recoverable.
- **Import external video** `[W]` — Bring in video files recorded elsewhere and edit them like Screen Studio recordings.

## 2. Recording Configuration & Utilities
- **Resize recorded window** `[V+W]` — One-click exact window sizing with current dimensions display (`1277 × 861`) and `Resize` button beside the app name.
- **Adjust recording area pill** `[V]` — Floating pill displayed above the highlighted window during setup.
- **Start recording split button** `[V]` — Purple primary `Start recording` button with adjacent dropdown chevron (`⌄`) *(dropdown contents not shown)*.
- **Hide desktop icons** `[V+W]` — Hides files and folders on desktop during recording so only wallpaper shows.
- **Speaker notes / Teleprompter** `[V+W]` — Private floating window excluded from recording, with auto-scroll Play button (`▷`), `Prompter Speed`, `Notepad opacity`, `Font size`, and `Reset`.
- **Recording bar folder shortcut** `[V]` — Folder icon seen on recording bar (`v-cursor-size` `00:04`; exact function/tooltip unconfirmed).
- **Recording bar settings gear menu** `[V]` — Gear + chevron (`⚙ ⌄`) on right side of recording bar *(contents never opened in videos)*.

## 3. Audio Recording & Enhancement
- **Microphone input selection** `[V+W]` — Dropdown listing all mics (default labeled) plus `Don't record microphone`.
- **Live microphone level meter** `[V]` — Thin horizontal meter bar along the bottom edge of the active microphone pill in the recording bar.
- **Recording-time mic processing toggles** `[V]` — `Reduce noise and normalize volume` and `Disable auto gain control` options inside microphone dropdown.
- **System audio capture — all apps** `[V+W]` — `Record system audio from all apps`.
- **System audio capture — per-app selection** `[V+W]` — `Record system audio from selected apps` with checklist of running applications (`App Store`, `Arc`, `Claude`, `Finder`, `Logic Pro`, `Safari`, `Slack`).
- **Disable system audio** `[V+W]` — `Don't record system audio`.
- **Post-production Audio Enhancement modes** `[V+W]` — On-device voice processing widget with 3 modes:
  - `Standard` (raw mic)
  - `Noise reduction` (reduces background noise & room echo)
  - `Podcast Beta` (closer, fuller, leveled studio-like voice)
- **Background music track** `[W]` — Add a music track under voiceover, automatically looping to fit video length.
- **AI voiceover** `[W]` — Type a script to generate voiceover (cloud feature; editable later).
- **Click sounds** `[W]` — Optional soft sound effect triggered on mouse clicks.

## 4. Webcam Recording & Camera Effects
- **Webcam device selection** `[V+W]` — Dropdown listing connected cameras (default labeled) plus `Don't record camera`.
- **Max camera resolution submenu** `[V]` — `Max camera resolution ▸` submenu inside camera dropdown *(options inside not shown)*.
- **Hide camera preview** `[V]` — Toggle in camera dropdown to hide the floating self-view during recording.
- **Floating rounded-square camera preview** `[V]` — Live webcam preview in bottom-right corner before recording starts.
- **5 Camera / Screen Layouts** `[V+W]`:
  1. `Fullscreen camera`
  2. `Split screen` (side-by-side in wide; stacked in vertical)
  3. `Camera overlay` (rounded rectangle or circular PiP)
  4. `Screen only`
  5. `Camera cutout` (background removed, presenter stands in front of screen)
- **Animated layout transitions** `[V+W]` — Smooth animated morphing when switching layouts mid-video.
- **Hide camera toggle** `[V]` — Toggle inside Camera panel to hide webcam.
- **Default layout card picker** `[V]` — Visual thumbnails (`Camera overlay`, `Split screen`, `Camera cutout`).
- **Camera Position 8-dot anchor grid** `[V]` — Perimeter anchor positions (top/mid/bottom × left/right + top-center/bottom-center; no center dot).
- **On-device camera background removal (Cutout)** `[V+W]` — Local segmentation removing background behind presenter.
- **Hide during silence** `[W]` — Automatically hides camera when presenter stops speaking and brings it back when speaking resumes.
- **Face tracking** `[W]` — Automatically keeps camera framing centered on presenter's face as they move.
- **Camera looks (color grading)** `[W]` — Color grading presets for webcam with adjustable strength.
- **Camera sharpen** `[W]` — Crisper webcam detail without halos around edges or faces.
- **Selfie smart-avoidance** `[W]` — Slightly zooms out/repositions camera overlay so it doesn't cover the mouse cursor.

## 5. Video Editing & Transcript Editing
- **Edit by transcript** `[V+W]` — Transcript editor synced with video (`← Close Transcript editor`).
- **Type to correct transcript text** `[V]` — Text correction hint visible in transcript panel (`Type to correct the text`).
- **Delete text to cut video (`⌫`)** `[V+W]` — Cuts selected words/sentences out of video timeline.
- **Cut transcript only (`⌘⌫`)** `[V]` — Removes words from transcript/captions without cutting video.
- **Floating transcript selection menu** `[V]` — `Cut video`, `Cut transcript`, `Play`.
- **Restore cut transcript words** `[V]` — Hover menu shows `Restore` and `Play`; toggle **`Show deleted text`** keeps cut text visible as strikethrough.
- **One-click Remove filler words** `[V+W]` — `Remove N filler words` button cuts filled pauses (`"um"`, `"uh"`, etc.) with dotted underlines & purple highlight.
- **One-click Tighten pauses** `[V+W]` — `Tighten N pauses` shortens long pauses (e.g., `1.9s` / `1.4s` → `0.2s`), leaving a natural breath on each side.
- **Cut notification toast with undo** `[V]` — `"Removed 3.0s — ⌘Z to undo"`.
- **Aspect ratio switching** `[V+W]` — Dropdown (`Auto`, `Wide 16:9`, `Portrait 4:5`, plus website tabs `Square 1:1`, `Vertical 9:16`). Zooms, layouts, and captions auto-adjust.
- **Reel mode safe-area overlay** `[V+W]` — Previews Instagram, TikTok, or YouTube Shorts UI chrome over vertical videos (`Off`, `Instagram`, `TikTok`, `YouTube`).
- **Crop tool** `[V+W]` — Top canvas bar `Crop` button *(cropping editor UI not shown in videos)*.
- **Speed up typing detection** `[W]` — Automatically spots long typing stretches ready to speed up.
- **Speed adjustment (clips)** `[V+W]` — `1x` speed indicator on clips and transport bar *(other speed options/UI not shown)*.
- **Auto-generated on-device captions** `[V+W]` — Generated locally (Whisper or Apple Speech) or optional cloud transcript; displayed as animated bottom-center dark rounded pills in output demos.
- **Caption style & animation picker** `[W]` — Multiple caption text and animation styles *(UI not shown)*.
- **Show keyboard shortcuts overlay** `[W]` — Displays pressed keys on screen with customizable appearance *(UI not shown)*.

## 6. Timeline Editing
- **Trim clip ends** `[V+W]` — Drag left/right clip handles with bidirectional `◁|▷` indicator.
- **Split / cut clip (`✂`)** `[V+W]` — Scissors button on left edge of timeline ruler.
- **Dynamic cut junction badges** `[V]` — Yellow teardrop markers above seams showing exact removed duration (`0.3s ✂`, `0.5s ✂`, `1.0s ✂`, `2s ✂`).
- **Embedded audio waveform in clip track** `[V]` — Waveform rendered inside amber `Clip` segments.
- **Dual playheads (active vs hover preview)** `[V]` — Purple dot playhead for current frame + faint gray dot ghost line for hover position.
- **Multi-lane timeline** `[V]` — Dedicated stacked lanes: **Clip** (amber), **Zoom** (purple), **Masks** (rose/pink).
- **Inline lane `+` insertion blocks** `[V]` — Hovering empty space in Zoom or Masks lanes reveals a `+` pill to insert a segment.
- **Segment duration & metadata labels** `[V]` — e.g., `3s · 1x`, `Zoom · 1.3× · Auto`, `Mask · Highlight 50%`, `Mask · Sensitive data`.
- **Transport controls** `[V]` — Current timecode, Skip back (`|◁`), Play/Pause, Skip forward (`▷|`), Total duration, Audio/waveform button, Playback speed (`1x`), Timeline zoom slider.
- **Undo / Redo** `[V]` — Header toolbar buttons (`↶` / `↷`) and `⌘Z` shortcut.

## 7. Automatic & Manual Zoom
- **Automatic zoom on clicks/activity** `[V+W]` — Automatically zooms into cursor actions and moments that matter.
- **Manual zoom blocks on timeline** `[V+W]` — Insert, move, and trim zoom blocks directly on the Zoom track.
- **Two zoom styles: Classic zoom & Loupe zoom** `[V+W]` — `Classic zoom` (full-frame pan/zoom) and `Glass Loupe zoom` (circular magnifying lens with refractive/chromatic aberration rim).
- **Smart framing** `[W]` — Automatically avoids webcam covering cursor during zooms.
- **Zoom Editor controls** `[V]`:
  - `Zoom style` selector (`Classic` / Loupe)
  - `Instant animation` toggle (applies zoom without animation)
  - `Zoom position` (`Auto` cursor-following vs manual — exact manual target UI not shown)
  - `Zoom level` slider (`1.3×` shown on pill)
- **6.5× Real-time AI upscaler (Clarity)** `[V+W]` — On-device upscaler trained on 5,000+ macOS screenshots and SwiftUI apps for sharp text/UI when zoomed in.
- **Debanding enhancement** `[W]` — Listed under local on-device enhancements in Privacy section.

## 8. Cursor Effects
- **Post-record cursor size adjustment** `[V+W]` — `Cursor size` slider + `Reset`.
- **Sharp high-res system cursors** `[W]` — Swaps standard cursors to high-resolution versions when enlarged.
- **Cursor style picker (6 options)** `[V]` — Includes standard macOS pointers, dot/circle cursor, and illustrated custom pack.
- **Illustrated custom cursor `Variant` row (7 icons)** `[V]` — Cartoon arrow (yellow), blue pointer, red arrow, red dot, hand, pencil, rocket.
- **Always use pointer cursor** `[V]` — Toggle: *"Don't change cursor, even if selecting text, etc."*
- **Smooth cursor movement** `[V+W]` — Transforms shaky mouse movement into steady glides.
- **Optics-based cursor/screen motion blur** `[V+W]` — Natural directional blur during fast motion.
- **Click effects (circle/ripple)** `[V+W]` — Quiet expanding circle or ripple on mouse click (`Click effect` header visible in Cursor panel).
- **Hide cursor if not moving** `[V+W]` — Fades out resting cursor and brings it back on movement.
- **Hide cursor completely** `[V]` — Toggle in Cursor panel to hide cursor entirely.
- **Loop cursor position** `[V+W]` — Returns cursor smoothly to its starting position near end of video for seamless loops, with configurable **`Loop cursor position duration`** slider + `Reset`.

## 9. Background, Style & Visual Effects
- **Background source tabs (5)** `[V+W]`:
  1. `Wallpaper` (categories: Favorites `★`, `macOS`, `Spring`, `Sunset`, `Radiant`, etc., `Pick random wallpaper` button, Black Pixel Studio attribution)
  2. `Gradient` (2 hex color swatches + randomize sparkle button + `Hue` slider + preset swatch grid)
  3. `Color` (single hex swatch + randomize sparkle button)
  4. `Image` (click/drop/paste `⌘V while hovering` + `Background blur` slider)
  5. `Unsplash` (search input + refresh button + attributed photo grid)
- **Padding slider** `[V+W]` — Outer frame padding around recorded window + `Reset`.
- **Shadow controls** `[V+W]` — Strength slider (`55%`) + `Reset`, mode toggle (`Classic` | `Directional`). Website also describes shadow angle, distance, and softness *(not all scrolled into view in video)*.
- **Inset frame controls** `[V+W]` — Toggle (`On/Off`), `Inset size` slider (`4.3`–`24.0`) + `Reset`, `Inset color` hex picker (`#000000`), `Inset opacity` slider + `Reset`, `Inset position` 2D interactive XY pad + `Reset`.
- **iPhone & iPad device mockups** `[V+W]` — Realistic device bezels matching model/color (Dynamic Island iPhone, iPad Pro).

## 10. Masks (Privacy & Highlighting)
- **Two mask types** `[V+W]` — `Sensitive Data` (content-aware UI-blended blur/cover) and `Highlight` (dims rest of frame to emphasize target box).
- **On-canvas drag-to-draw mask creation** `[V]` — Crosshair tool with top instruction banner (`Drag to select the area for the new highlight mask`).
- **8-handle bounding box editor** `[V]` — Corner & edge midpoint drag handles.
- **Mask Editor panel controls** `[V]`:
  - `Mask type` segmented toggle (`Sensitive Data` | `Highlight`)
  - `Focus the timeline on the mask start` action button
  - `Highlight mask opacity` slider + `Reset` (percentage shown on timeline pill, e.g. `50%`, `76%`)
  - `Disable` toggle (hides effect while keeping mask on timeline)
- **Multiple & adjacent masks on timeline** `[V]` — `Masks` lane with `+` button to add consecutive masks.

## 11. Export, Sharing & Cloud Features
- **MP4 export (720p, 1080p, 4K up to 60 fps)** `[W]` — Hardware-encoded via Apple media engine; compression presets mentioned in RSC payload.
- **GIF export (up to 1080p)** `[W]` — Optimized looping GIFs for docs/READMEs/changelogs.
- **Copy finished video to clipboard** `[W]` — Paste directly into Slack, Linear, or docs.
- **Export transcript as `.srt`** `[W]` — Synced subtitle file matching the edited video.
- **Shareable links (1080p, 60 fps, up to 30 min)** `[W]` — Browser playback, optional privacy/access control (`Private links`), timestamped viewer `Comments`, optional `View counts`.
- **Share editable projects (up to 20 GB)** `[W]` — Single downloadable package including zooms, cuts, and layouts.
- **Cloud transcription (optional)** `[W]` — Audio deleted from server after transcript returns.

## 12. Project Management & Presets
- **`.screenstudio` project bundle format** `[V]` — Visible in editor titlebars (`Linear Triage.screenstudio`, `Raycast.screenstudio`, etc.).
- **Presets management popover** `[V+W]` — Create named presets (`New preset name...` + `Create new preset`), apply on click (`Click to apply`), `Matches project` active indicator, per-preset gear icon (`⚙`), manual-update warning note.
- **Shareable team presets** `[W]` — Share presets with teammates for brand consistency.
- **Project Folder & Trash quick buttons** `[V]` — Icons inside top-left editor titlebar.

## 13. User Interface, Settings & Preferences
- **Command menu (`⌘K`)** `[V+W]` — Icon button in editor top bar + `⌘K` shortcut advertised on website.
- **Preview quality selector** `[V]` — `Preview quality Full ⌄` dropdown above canvas *(other quality options not shown)*.
- **Canvas preview zoom controls** `[V]` — `🔍−` / `🔍+` buttons above preview canvas.
- **Application Preferences** `[W]` — Includes usage analytics opt-out toggle (exact preferences window not shown).
- **Privacy consent prompts** `[W]` — User is informed before any cloud upload leaves the Mac.
- **macOS menu bar** `[V]` — `Screen Studio Beta | File | Edit | Record | Export | View | Window | Debug` (from Beta screenshot).

## 14. Other / Miscellaneous
- **Apple Silicon native optimization** `[W]`
- **Offline-first architecture** `[W]`
- **Educational discount (40% off)** `[W]`
- **Affiliate program** `[W]`
- **Beta channel & public roadmap / feature hub** `[W]`
