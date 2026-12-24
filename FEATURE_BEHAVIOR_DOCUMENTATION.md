# Screen Studio — Feature Behavior Documentation (`FEATURE_BEHAVIOR_DOCUMENTATION.md`)

This document describes **what each feature does, where it lives in the UI, how the user activates it, available settings, exact behavior, final visual result, and verification source** (`Video`, `Screenshot`, or `Website Only`).

---

## 1. Recording & Capture

### 1.1 Capture Target Selection (`Display` / `Window` / `Area` / `Device`)
- **Source:** Video (`v-recording` `00:00–00:18`) + Website (`#recording`, `#devices`)
- **Location:** Left group of the floating recording bar.
- **Activation:** Click one of the four mode buttons.
- **Behavior & Result:**
  - `Display`: Records an entire monitor *(selection UI not shown)*.
  - `Window`: Dims desktop backdrop, highlights hovered app window, displays app icon, name, current size (e.g. `1277 × 861`), `Resize` button, `Adjust recording area` floating pill, and purple `Start recording` split button.
  - `Area`: Custom rectangular screen capture region *(drag UI not shown)*.
  - `Device`: Records USB-connected iPhone or iPad with no app installed on the device (`v-iphone`, `v-ipad`).

### 1.2 Camera Selection & Preview
- **Source:** Video (`v-recording` `00:03–00:06`) + Website (`#recording`, `#camera`)
- **Location:** Recording bar (`No camera` / active camera pill).
- **Available Settings (observed in dropdown):** Connected camera list (default marked), `Max camera resolution ▸` *(submenu not opened)*, `Hide camera preview`, `Don't record camera`.
- **Behavior & Result:** Selecting a camera spawns a live rounded-square self-view floating at the bottom-right of the screen.

### 1.3 Microphone & System Audio Capture
- **Source:** Video (`v-recording` `00:07–00:14`) + Website (`#recording`, RSC payload)
- **Location:** Recording bar (`No microphone`, `Sound from 0 apps` / `No system audio`).
- **Available Settings:**
  - Mic dropdown: input list, `Reduce noise and normalize volume`, `Disable auto gain control`, `Don't record microphone`.
  - System Audio dropdown: `Record system audio from all apps`, `Record system audio from selected apps`, `Don't record system audio`, checklist of running apps.
- **Behavior & Result:** Active mic pill displays a real-time thin horizontal level bar at the bottom edge. Per-app audio captures sound strictly from checked apps while muting others.

### 1.4 Recording Utilities (`Resize recorded window`, `Hide desktop icons`, `Speaker notes`)
- **Source:** Video (`v-recording` `00:16–00:18`), Screenshots (`192902`, `192922`), Website (`#recording`)
- **Behavior & Result:**
  - `Resize recorded window`: Resizes the targeted window cleanly to an exact consistent dimension via `Resize` button next to pixel readout (`1277 × 861`).
  - `Hide desktop icons`: Hides desktop files/folders during recording so only the clean wallpaper shows around the window.
  - `Speaker notes`: Opens a private translucent teleprompter window excluded from the final capture, with `Play` auto-scroll (`▷`), `Prompter Speed`, `Notepad opacity`, `Font size`, and `Reset`.

### 1.5 Independent Cursor Recording & Crash Recovery
- **Source:** Website Only (`#faq`, `#recording`, `#more`)
- **Behavior:** Screen video is captured *without* the OS cursor baked in; cursor coordinates/events are recorded separately in sync, enabling post-recording cursor sizing, smoothing, style swaps, motion blur, hiding, and looping. Takes are flushed to disk every 2 seconds for crash/power-loss recovery.

### 1.6 Pause/Resume, Countdown, Global Shortcut & External Video Import
- **Source:** Website Only (`#more`)
- **Behavior:** Pause/resume keeps everything in one recording session; countdown adds pre-roll seconds; global shortcut starts/stops from anywhere on macOS; imported videos open in the same editor *(exact UI/limitations — e.g. whether imported videos support cursor effects — not documented)*.

---

## 2. Zoom & Visual Clarity

### 2.1 Automatic & Manual Zoom (`Classic` vs `Loupe`)
- **Source:** Videos (`v-classic-zoom`, `v-zoom-editing` `00:14–00:18`, `v-cursor-size` `00:00`, `v-layouts-story` `00:15`, `v-iphone` `00:03–00:05`), Screenshot (`192217`), Website (`#focus`)
- **Location:** Timeline **Zoom** lane (purple pill) + Right sidebar **Zoom editor** (`← Close Zoom editor`) + Left canvas toolbar (`🔍` / `🔍+`).
- **Activation:** Automatically generated from clicks/activity, or manually added by clicking the purple `+` pill on the timeline Zoom lane.
- **Available Settings (observed):**
  - `Zoom style`: `Classic` (full-frame smooth pan/zoom) or `Loupe` (circular glass magnifying lens with slight refractive edge & chromatic aberration).
  - `Instant animation`: Toggle — skips zoom-in/out easing animation.
  - `Zoom position`: `Auto` (tracks cursor automatically to keep it visible) *(manual target UI not shown)*.
  - `Zoom level`: Slider (`1.3×` shown on timeline pill).
- **Behavior & Result:** Zoom segments display `Zoom · 🔍 1.3× · Auto` with draggable left/right trim edges. Transitions apply smooth spring easing (unless `Instant animation` is on) and directional motion blur.

### 2.2 Smart Framing & Real-Time Clarity Upscaler (`6.5×`)
- **Source:** Screenshot (`192610`), Website (`#focus`)
- **Behavior:** Smart framing balances zooms so the webcam doesn't cover the cursor. The on-device real-time upscaler (trained on 5,000+ generated macOS screenshots and SwiftUI apps) keeps text and UI vectors sharp when zoomed heavily (up to `6.5×` shown in comparison). Debanding is also noted as local post-processing.

---

## 3. Camera, Webcam Layouts & Framing

### 3.1 Five Switchable Camera Layouts
- **Source:** Videos (`v-layouts-story` `00:00–00:19`, `v-presets` `00:00–00:04`), Website (`#camera`)
- **Location:** Left canvas floating toolbar (when camera present, 9-icon rail) + Right sidebar Camera panel (`Default layout` cards).
- **Modes & Behavior:**
  1. `Fullscreen camera`: Speaker fills frame; captions sit center-bottom.
  2. `Split screen`: Screen and speaker shown side-by-side (16:9) or stacked (vertical).
  3. `Camera overlay`: Rounded-rectangle or circular PiP positioned via the **8-dot anchor grid** (perimeter only; no center dot).
  4. `Screen only`: Webcam smoothly hides.
  5. `Camera cutout`: On-device background removal composites the presenter silhouette directly over the screen foreground.
- **Available Settings (observed):** `Hide camera` toggle, `Default layout` visual card picker (`Camera overlay`, `Split screen`, `Camera cutout`), `Camera Position` 8-dot anchor grid.

### 3.2 Hide During Silence, Face Tracking, Camera Looks & Sharpen
- **Source:** Website Only (`#camera`, `#more`)
- **Behavior:** `Hide during silence` hides camera during pauses and restores it on speech; `Face tracking` keeps face centered locally; `Camera looks` applies color grading with adjustable strength; `Sharpen` enhances webcam detail without edge halos. *(Exact sliders/thresholds not shown.)*

---

## 4. Cursor Effects & Motion

### 4.1 Cursor Size, Style, Variants & Visibility
- **Source:** Video (`v-cursor-size` `00:00–00:04`), Website (`#motion`, `#more`)
- **Location:** Right sidebar **Cursor** panel (2nd rail icon).
- **Available Settings:**
  - `Cursor size` slider + `Reset` (website notes system cursors swap to sharp high-res assets when enlarged).
  - `Cursor style`: 6 primary tiles (classic/rounded macOS pointers, circle/dot, illustrated pack, dark/light pointers). Selecting illustrated pack reveals **`Variant`** row with 7 colorful icons (yellow arrow, blue arrow, red arrow, red dot, hand, pencil, rocket).
  - `Always use pointer cursor` toggle (prevents switching to I-beam/text cursor).
  - `Hide cursor if not moving` toggle (fades away idle cursor until moved).
  - `Hide cursor` toggle (hides cursor entirely).
- **Behavior & Result:** Changes apply non-destructively in real time to the captured cursor metadata track.

### 4.2 Loop Cursor Position
- **Source:** Video (`v-cursor-size`), Website (`#motion`, `#more`)
- **Settings:** `Loop cursor position` toggle + nested `Loop cursor position duration` slider + `Reset`.
- **Behavior & Result:** Smoothly animates the cursor back to its initial position before the video ends so GIFs/videos loop seamlessly.

### 4.3 Smooth Cursor Movement, Motion Blur & Click Effects
- **Source:** Videos (`smooth-cursor-movement`, `v-motion-blur`, `v-click-effects`), Website (`#motion`, `#more`)
- **Behavior & Result:** Smooths jittery cursor paths into steady glides; adds optics-based motion blur during rapid camera/cursor moves; draws quiet circular ripple animations on clicks. Optional `Click sounds` advertised on website *(settings UI below fold/unshown)*.

---

## 5. Timeline & Transcript Editing

### 5.1 Clip Trimming, Splitting & Cut Badges
- **Source:** Video (`v-zoom-editing` `00:00–00:13`), Website (`#editing`, `#more`)
- **Location:** Bottom Timeline (`Clip` amber lane) + Scissors (`✂`) button at far left.
- **Behavior & Result:** Dragging white end handles trims clips non-destructively; splitting/cutting creates distinct segments displaying duration + speed (e.g. `3s · 1x`) with yellow teardrop cut badges (`0.5s ✂`, `1.0s ✂`, `2s ✂`) showing exact removed time. Hovering timeline shows a faint gray secondary preview playhead alongside the active purple playhead.

### 5.2 Edit by Transcript, Filler Words & Pause Tightening
- **Source:** Videos (`v-filler-words` `00:00–00:04`, `v-edit-transcript` `00:00–00:03`), Website (`#editing`)
- **Location:** Right sidebar **Transcript** panel (`← Close Transcript editor`, 6th rail icon).
- **Activation & Controls:**
  - `Remove N filler words` button: cuts detected filled pauses (`"um"`, `"uh"`, etc.) out of video.
  - `Tighten N pauses` button: shrinks long pauses (e.g. `1.9s` / `1.4s` → `0.2s`), leaving a natural breath on each side.
  - Highlighting text opens floating popover: `Cut video`, `Cut transcript`, `Play`.
  - Hovering cut text opens popover: `Restore`, `Play`.
  - `Type to correct the text` inline editing.
  - `Show deleted text` toggle keeps cut words visible as strikethrough for easy restoration.
- **Behavior & Result:** Every cut syncs instantly to the amber Clip track with yellow cut badges and triggers a bottom toast: `"Removed 3.0s — ⌘Z to undo"`.

### 5.3 Captions & Aspect Ratio Reframing (`Reel mode`)
- **Source:** Videos (`v-aspect-wide`, `v-layouts-story`, `smooth-cursor-movement`, `v-presets`), Website (`#aspect-ratio`, `#captions`)
- **Behavior:** Changing aspect ratio (`Auto`, `Wide 16:9`, `Square 1:1`, `Portrait 4:5`, `Vertical 9:16`) automatically re-aims zooms, rearranges layouts, and repositions captions/shortcuts. `Reel mode` (toggled beside aspect ratio on vertical projects) previews `Instagram`, `TikTok`, or `YouTube` Shorts UI overlays so key content stays uncovered.

---

## 6. Styling, Backgrounds & Masks

### 6.1 Backgrounds, Padding, Shadow & Inset
- **Source:** Videos (`v-background` `00:00–00:08`, `v-shadow` `00:00–00:06`), Screenshot (`192902`), Website (`#style`)
- **Location:** Right sidebar **Style** panel (1st rail icon).
- **Behavior & Result:**
  - `Wallpaper`: Curated gradient/macOS sets (`★`, `macOS`, `Spring`, `Sunset`, `Radiant`, etc.), `Pick random wallpaper`, Black Pixel Studio attribution.
  - `Gradient`: Dual hex color stops, randomizer sparkle button, `Hue` slider, preset swatch grid.
  - `Color`: Solid hex color + randomizer sparkle button.
  - `Image`: Click/drop/`⌘V` paste + `Background blur` slider.
  - `Unsplash`: Keyword search + refresh button + attributed photo grid.
  - `Padding`: Slider + `Reset` controls margin between window and canvas border.
  - `Inset`: Toggle + `Inset size` (`4.3`–`24.0`), `Inset color` (`#000000`), `Inset opacity`, `Inset position` 2D XY pad (adds tinted semi-transparent glass frame around recorded window).
  - `Shadow`: Strength slider (`55%`) + `Reset`, mode toggle `Classic` | `Directional` *(angle, distance, softness sliders advertised on website; not scrolled into view)*.

### 6.2 Masks (`Sensitive Data` & `Highlight`)
- **Source:** Videos (`v-zoom-editing` `00:18–00:31`, `v-mask-sensitive`, `v-mask-highlight`), Website (`#masks`)
- **Location:** Left canvas toolbar (bottom 2 icons), Timeline **Masks** lane (rose/pink), Right sidebar **Mask editor** (`← Close Mask editor`).
- **Activation & Controls:** Click toolbar icon → top banner reads `"Drag to select the area for the new highlight mask"` → drag crosshair box on canvas. Adjust box with 8 handles. Settings: `Mask type` (`Sensitive Data` | `Highlight`), `Focus the timeline on the mask start`, `Highlight mask opacity` slider + `Reset`, `Disable` toggle.
- **Behavior & Result:**
  - `Sensitive Data`: Covers private UI data (emails, API keys) using a soft UI-blended blur matching surrounding surface colors.
  - `Highlight`: Dims the rest of the frame according to opacity (`50%`, `76%`) while keeping the selected rectangle crisp and bright.

### 6.3 Presets
- **Source:** Video (`v-presets` `00:00–00:04`), Website (`#style`)
- **Location:** Top toolbar `Presets ⌄` button.
- **Behavior & Result:** Instant one-click restyling across aspect ratio, layout, camera shape/position, and frame styling (`Matches project` badge indicates active match). Presets are **explicitly manual-update** (*"Presets are not auto-updated..."*) — modifying a project after applying requires updating via the preset's gear icon (`⚙`).

### 6.4 iPhone & iPad Device Mockups
- **Source:** Videos (`v-iphone`, `v-ipad`, `v-presets`), Website (`#devices`)
- **Behavior & Result:** USB-recorded iOS devices wrap automatically inside matching hardware bezels (e.g. Dynamic Island iPhone, iPad Pro) and support the exact same zooms (Classic & Loupe), captions, presets, and timeline editing.

---

## 7. Export, Sharing & Cloud Workflows *(Website Only)*
- **MP4 Export:** 720p, 1080p, or 4K up to 60 fps via macOS hardware encoder, with compression presets.
- **GIF Export:** Optimized looping GIFs up to 1080p for docs/READMEs/changelogs.
- **Copy to Clipboard:** Paste rendered video directly into Slack, Linear, or documents.
- **Export Transcript (`.srt`):** Time-synced subtitle file reflecting timeline cuts.
- **Shareable Links:** Uploads 1080p 60 fps video (max 30 min) for browser playback with optional `Private links`, timestamped `Comments`, and toggleable `View counts`. User prompted before first upload.
- **Shared Projects:** Single downloadable editable package up to 20 GB containing zooms, cuts, and layouts.
- **Cloud Transcription & AI Voiceover:** Optional cloud services; cloud transcription deletes audio post-processing; AI voiceover sends typed script to generate replaceable speech.
