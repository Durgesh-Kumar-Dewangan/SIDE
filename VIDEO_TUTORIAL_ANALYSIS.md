# Screen Studio — Video Tutorial & Media Analysis (`VIDEO_TUTORIAL_ANALYSIS.md`)

**Scope:** Analysis of all **21 uploaded MP4 files** (**20 unique videos**; `v-recording-h265_fc104c7a.mp4` and `v-recording-h265__1__fc104c7a.mp4` are byte-identical duplicates with MD5 `2d55832807fa`) plus **5 uploaded PNG screenshots**.

> **Important Note:** All 19 official website clips are silent (`no audio` stream). Only `Screen_Recording_2026-12-24_193036_de66479a.mp4` contains an audio track (`AAC 48 kHz stereo`). Most clips are short UI feature demonstrations (1.9s–31.8s) rather than narrated full-length tutorials.

---

## 1. Uploaded Media Inventory & Technical Metadata

| # | Filename | MD5 (12) | Duration | Resolution & Codec | FPS | Audio | Category |
|---|---|---|---|---|---|---|---|
| 1 | `hero-recording_5b12c8d3.mp4` | `2cc830daf903` | 5.55s | 1920×1080 H.264 | 60 | None | Output demo (Hero) |
| 2 | `v-recording-h265_fc104c7a.mp4` | `2d55832807fa` | 19.68s | 1920×1080 HEVC | 60 | None | UI demo (Recording bar) |
| 3 | `v-recording-h265__1__fc104c7a.mp4` | `2d55832807fa` | 19.68s | 1920×1080 HEVC | 60 | None | **Exact duplicate of #2** |
| 4 | `v-zoom-editing-h265_9eb79e94.mp4` | `4b2fbf26f6f5` | 31.80s | 1578×1080 HEVC | 60 | None | UI demo (Timeline, Zoom, Masks) |
| 5 | `v-classic-zoom-h265_b04de28c.mp4` | `922c1a854703` | 4.65s | 1920×1080 HEVC | 60 | None | Output demo (Classic zoom) |
| 6 | `v-layouts-story-h265_2c9cbc2f.mp4` | `1a769c53d48f` | 19.72s | 1920×1080 HEVC | 60 | None | Output demo (5 Camera layouts + Loupe) |
| 7 | `v-aspect-wide-h265_061d80ff.mp4` | `2ca865e53317` | 5.95s | 1920×1080 HEVC | 60 | None | Output demo (16:9 Wide + captions) |
| 8 | `v-motion-blur-h265_55294f1b.mp4` | `2f5bc9602b45` | 2.85s | 1920×1080 HEVC | 60 | None | Output demo (Motion blur) |
| 9 | `smooth-cursor-movement_c5440dab.mp4` | `7fa5166384eb` | 5.08s | 1280×720 H.264 | 60 | None | Output demo (Smooth cursor + captions) |
| 10 | `v-click-effects-h265_d6af7eb1.mp4` | `3c846855a665` | 3.13s | 1920×1080 HEVC | 60 | None | Output demo (Click effects) |
| 11 | `v-cursor-size-h265_3d4feb75.mp4` | `97709d62e963` | 4.67s | 1920×1080 HEVC | 60 | None | UI demo (Cursor panel + Loupe) |
| 12 | `v-background-h265_4ee73457.mp4` | `6d6e763b2d42` | 8.75s | 1920×1080 HEVC | 60 | None | UI demo (Background panel) |
| 13 | `v-shadow-h265_30566f3d.mp4` | `51ca9bee47cb` | 7.17s | 1920×1080 HEVC | 60 | None | UI demo (Inset & Shadow panel) |
| 14 | `v-presets-h265_087f7989.mp4` | `30555e461017` | 5.27s | 1920×1080 HEVC | 60 | None | UI demo (Presets popover & Camera Position) |
| 15 | `v-edit-transcript-h265_d5abe4bb.mp4` | `15585e1b7852` | 4.45s | 1656×1080 HEVC | 60 | None | UI demo (Transcript selection cut/restore) |
| 16 | `v-filler-words-h265_64cb46c8.mp4` | `2bffc35dfcb6` | 4.73s | 1656×1080 HEVC | 60 | None | UI demo (Filler words & pauses) |
| 17 | `v-mask-sensitive-h265_a08d7e45.mp4` | `e4760b12cb99` | 3.15s | 1920×1080 HEVC | 60 | None | Output demo (Sensitive data mask) |
| 18 | `v-mask-highlight-h265_9931f7f8.mp4` | `c60b0577cc71` | 1.93s | 1920×1080 HEVC | 60 | None | Output demo (Highlight mask) |
| 19 | `v-iphone-h265_5a1e92b7.mp4` | `df1332a9b4ca` | 6.27s | 1920×1080 HEVC | 60 | None | Output demo (iPhone bezel + Loupe) |
| 20 | `v-ipad-h265_8e750cd8.mp4` | `cd0cd81ac8b5` | 5.60s | 1920×1080 HEVC | 60 | None | Output demo (iPad bezel + classic zoom) |
| 21 | `Screen_Recording_2026-12-24_193036_de66479a.mp4` | `f929eff62f76` | 8.50s | 758×746 H.264 | 30 | AAC 48kHz 2ch | Website screen recording (Audio enhancer widget) |

### Uploaded Screenshots
- `Screenshot_2026-12-24_192217_cdd22dcd.png` (`1715×662`) — Product Hunt feature carousel (`Glass Loupe`, `Split Screen`, partial `Edit by transcript`).
- `Screenshot_2026-12-24_192610_cf4af894.png` (`1301×715`) — Clarity `6.5× upscale` before/after comparison (`Original` vs `Enhanced`).
- `Screenshot_2026-12-24_192902_c431653d.png` (`1337×741`) — `Hide desktop icons` split comparison showing full **Screen Studio Beta** editor window + `Wallpaper` preset panel + translucent macOS menu bar.
- `Screenshot_2026-12-24_192922_40c91f6a.png` (`1347×737`) — `Speaker notes` floating teleprompter window + settings popover (`Prompter Speed`, `Notepad opacity`, `Font size`, `Reset`).
- `Screenshot_2026-12-24_192956_e750eb15.png` (`977×752`) — `Enhance audio quality` widget screenshot (`Standard`, `Noise reduction`, `Podcast Beta`).

---

## 2. Detailed Frame-by-Frame Video Breakdowns

### 2.1 `v-recording-h265_fc104c7a.mp4` (19.68s) — Recording Bar & Setup Workflow
*(Duplicate file `v-recording-h265__1__fc104c7a.mp4` has identical frames.)*
- **00:00:** Floating dark translucent recording bar appears: circular Close (`×`) button, divider, capture mode buttons (`Display`, `Window`, `Area`, `Device`), divider, `No camera`, `No microphone`, `Sound from 0 apps`, Settings gear icon with chevron (`⚙ ⌄`).
- **00:01–00:02:** User clicks `Window`; backdrop dims and `Logic Pro` window highlights with app icon, title `Logic Pro`, dimensions `1277 × 861`, `Resize` button, purple `Start recording` button, and floating `Adjust recording area` pill above the window edge.
- **00:03–00:04:** User clicks `No camera`. Native-style macOS dropdown opens showing:
  - `ILCE-7CM2 (default)` (highlighted blue)
  - Second camera entry partially obscured by cursor (appears to end in `ibe Camera` — likely `Vibe Camera`, unconfirmed prefix)
  - Divider → `Max camera resolution ▸` (submenu arrow; contents not opened)
  - `Hide camera preview`
  - Divider → `✓ Don't record camera`
- **00:05–00:06:** Camera is selected; rounded-square live camera preview floats in bottom-right corner over wallpaper.
- **00:07–00:08:** User clicks `No microphone`. Dropdown opens showing:
  - `MacBook Pro Microphone (default)`, `ILCE-7CM2`, `Microsoft Teams Audio`, `Scarlett 2i2 USB`, `Vibe Microphone`, `ZoomAudioDevice`
  - Divider → `Reduce noise and normalize volume`
  - `Disable auto gain control`
  - Divider → `✓ Don't record microphone`
- **00:09–00:11:** `Scarlett 2i2 USB` is selected; button label updates to `Scarlett 2i2 ...` with a **live horizontal audio level meter bar** along its bottom edge.
- **00:12–00:14:** User clicks `Sound from 0 apps`. Dropdown opens showing:
  - `Record system audio from all apps`
  - `✓ Record system audio from selected apps`
  - `Don't record system audio` (highlighted blue)
  - Running apps list: `App Store`, `Arc`, `Claude`, `Finder`, `Logic Pro`, `Safari`, `Slack` (user selects `Logic Pro`).
- **00:15–00:18:** Cursor hovers `Start recording` split-button (`Start recording` | `⌄` chevron) centered inside the `Logic Pro` window overlay next to the `Resize` button (`1277 × 861` + resize-arrows icon). Note: Settings gear (`⚙ ⌄`) dropdown is **never opened** in this video.
- **00:19:** Wide desktop view showing `Logic Pro` centered cleanly on purple macOS wallpaper.

### 2.2 `v-zoom-editing-h265_9eb79e94.mp4` (31.80s) — Timeline, Zoom & Mask Editing
Project shown: `Hermes Showcase.screenstudio` (screen-only recording, no webcam).
- **00:00–00:03:** User drags left trim handle of the amber/gold `Clip` bar in the timeline. Bidirectional arrow cursor (`◁|▷`) appears while trimming; a **yellow teardrop scissors badge** grows dynamically (`0.5s ✂` → `1.0s ✂`) showing exact trimmed duration.
- **00:04–00:07:** User cuts/splits the timeline and selects a middle clip segment (`Clip · 3s · 1x`), showing left/right white vertical trim handles. Clicking/cutting creates a yellow cut badge (`2s ✂`) between segments.
- **00:08–00:10:** User hovers further right along the clip; a **ghost secondary playhead line** (gray circle dot) tracks mouse hover separately from the **active playhead** (purple/blue circle dot).
- **00:11–00:13:** User trims a second clip (`4s · 1x` → `3s · 1x`), updating the cut badge (`0.5s ✂` → `1.0s ✂`).
- **00:14–00:16:** Hovering below the clip track inside the Zoom lane displays a **purple `+` block button**. Clicking creates a **`Zoom`** pill displaying `🔍 1.3×` + mouse icon `Auto`, with vertical trim handles.
- **00:17–00:18:** Clicking the Zoom pill opens the **Zoom editor** in the right sidebar (`← Close Zoom editor`):
  - `Zoom style` button: `Classic`
  - `Instant animation` toggle ("If enabled, the zoom will be applied without any animation.")
  - `Zoom position` button: `Auto` (sparkle icon; "Zoomed camera will automatically keep mouse cursor visible.")
  - `Zoom level` slider ("How close to zoom on the cursor during phase...")
  - Note: On the left floating canvas toolbar (screen-only mode), **4 icons** are visible: `🔍` (Zoom), `🔍+` (Zoom+), Sensitive Data mask icon, Highlight mask icon.
- **00:18–00:21:** User clicks the 4th left-rail icon (Highlight mask). Top banner appears over preview: **`Drag to select the area for the new highlight mask`**. Cursor turns into a crosshair (`+`). User drags a rectangle over the page.
- **00:22:** **Mask editor** opens in the right sidebar (`← Close Mask editor`):
  - `Mask type`: `Sensitive Data` | `Highlight` (selected)
  - Button: `Focus the timeline on the mask start`
  - `Highlight mask opacity` slider + `Reset`
  - `Disable` toggle ("When disabled, the mask will not be applied, but it will still be present in the timeline.")
  - On canvas: 8-handle bounding box (4 corner circles + 4 edge midpoint circles). Everything outside the box dims cleanly.
  - Timeline adds a labeled **`Masks`** lane below `Zoom` with a rose/pink mask pill.
- **00:23–00:24:** User drags/moves the mask pill in the timeline. Hovering right next to an existing mask displays a **pink `+` ghost button** to add an adjacent mask.
- **00:25–00:27:** Second mask created showing **`Sensitive data`** label with solid swatch. First mask shows **`Highlight 50%`** label. User trims its left/right handles (`◁|▷`).
- **00:28–00:31:** User drags the second mask back adjacent to the first; `+` button appears in the gap. Final frame shows full editor with `Clip`, `Zoom`, and `Masks` tracks aligned.

### 2.3 `v-presets-h265_087f7989.mp4` (5.27s) — Presets Popover & Camera Layout Switch
Project shown: `iPhone recording.screenstudio` (with webcam + iPhone frame).
- **00:00:** Right sidebar Camera/Layout panel partially visible:
  - `Hide camera` toggle (Off)
  - `Default layout` card picker showing 3 visual cards: **`Camera overlay`**, **`Split screen`**, **`Camera cutout`**
  - `Camera Position` anchor grid: **8 dots** arranged around the perimeter of a 3×3 grid (no center dot). Bottom-right dot selected (purple glow).
  - Right icon rail shows **9 icons** (notice the bottom icon is a **device/phone icon** for device-frame projects, replacing or accompanying motion icon).
- **00:01:** User clicks **`Presets ⌄`** in top toolbar. Popover displays:
  - `1. Youtube` (`Matches project` badge + gear icon `⚙`)
  - `2. TikTok (round camera)` (gear icon)
  - `3. Instagram (no camera)` (gear icon)
  - `raw recording` (gear icon)
  - Helper notice: *"Presets are not auto-updated. If you apply preset and then modify project settings - remember to update presets to reflect those changes."*
  - Input: `New preset name...` + purple button **`Create new preset`**
- **00:02:** User hovers `2. TikTok (round camera)` (tooltip: **`Click to apply`**). Preview switches to **`Portrait 4:5`** aspect ratio + **`Reel mode`** button appears next to it; camera morphs to a **circle centered at the bottom** of the iPhone bezel (`Camera Position` dot moves to Bottom-Center!).
- **00:03:** User selects `3. Instagram (no camera)`. Camera disappears; iPhone sits centered on `Portrait 4:5` canvas with `Reel mode` button visible.
- **00:04:** User hovers `raw recording` (`Matches project` badge moves to `raw recording`). Aspect ratio toolbar shows **`Auto ⌄`**, **`Reel mode`**.

### 2.4 `v-background-h265_4ee73457.mp4` (8.75s) — Background Customization
Project shown: `Raycast.screenstudio` (screen-only recording).
- **00:00:** Initial macOS wallpaper behind Raycast settings window.
- **00:01:** Right sidebar **Background** panel (`Style` icon active with purple dot). Source tab row (horizontally scrollable): **`Wallpaper` | `Gradient` | `Color` | `Image` | `Unsplash`**.
  - On `Gradient` tab: `Background Gradient` with two color swatch hex inputs (`#C33764`, `#1D2671`) + sparkle randomize icon button + **`Hue`** slider (palette icon) + preset gradient swatch grid (2+ rows visible).
- **00:02:** On `Color` tab: `Background Color` swatch + hex input (`#4776E6`) + sparkle randomize icon button. Below Background section: **`Padding`** slider + **`Reset`** button.
- **00:03:** On `Image` tab: `Background Image` dropzone labeled **`Click to select, drop image, or press ⌘ V while hovering.`** + **`Background blur`** slider.
- **00:04–00:07:** On `Unsplash` tab: `Unsplash Photos` search bar (typed `rain`, then `forrest`) + refresh/cycle icon button (`↻`) + photo grid with attribution overlays (`Photo by Nick Nice`, `Photo by Dealbex Ganzorig`). Clicking a photo immediately updates the canvas backdrop.
- **00:08:** Final preview rendered with forest wallpaper behind Raycast window.

### 2.5 `v-shadow-h265_30566f3d.mp4` (7.17s) — Inset & Shadow Controls
Project shown: `X.screenstudio`.
- **00:00:** Transition blur into editor.
- **00:01–00:03:** Right sidebar scrolled to **`Shadow`** section:
  - Slider with live floating numeric tooltip (`55%`) + `Reset` button
  - Segmented toggle: **`Classic`** | **`Directional`**
  - Directly above `Shadow`: **`Inset position`** 2D interactive XY pad (rounded rectangle with draggable circle dot) + `Reset` button.
- **00:04–00:05:** Scrolled up to **`Inset`** section:
  - Toggle switch (`On`) — *"Add inset around the screen."*
  - **`Inset size`** slider with live numeric tooltip (`4.3` → `24.0`) + `Reset`
  - **`Inset color`** swatch + hex input (`#000000`)
  - **`Inset opacity`** slider + `Reset`
  - **`Inset position`** 2D XY pad (moves translucent dark border frame offset relative to the recorded screen window!).
- **00:06:** Final rendered preview showing thick semi-transparent black inset frame around tweet card.

### 2.6 `v-cursor-size-h265_3d4feb75.mp4` (4.67s) — Cursor Panel & Loupe Zoom Showcase
Project shown: `v-loupe.screenstudio` (note: also features the **floating recording bar** overlaid at bottom of preview canvas, captured inside the source screen recording!).
- **00:00–00:03:** Right sidebar **Cursor** panel active (pointer arrow icon with purple dot):
  - **`Cursor size`** slider + `Reset`
  - **`Cursor style`** row (6 tiles):
    1. Classic outlined macOS pointer
    2. Rounded/alt macOS pointer
    3. Circle / dot pointer
    4. Illustrated/cartoon cursor pack — **reveals `Variant` sub-row with 7 icons**: yellow cartoon arrow, blue pointer/arrow, red arrow, red dot, yellow hand, yellow pencil, red rocket!
    5. Solid white/dark-outline macOS pointer
    6. Outlined dark macOS pointer
  - **`Always use pointer cursor`** toggle — *"Don't change cursor, even if selecting text, etc."*
  - **`Hide cursor if not moving`** toggle
  - **`Loop cursor position`** toggle (ON) — *"Near the end of the video, cursor will move back to its initial position"*
    - Nested panel: **`Loop cursor position duration`** — *"How long before the end of the recording to reset position of the mouse"* + slider + `Reset`
  - **`Hide cursor`** toggle (with crossed-eye icon)
  - **`Click effect`** section header visible at very bottom (settings scrolled below fold).
- **00:00–00:01:** Simultaneously demonstrates the **Glass Loupe zoom** magnifying the enlarged yellow cartoon cursor with subtle spherical distortion and chromatic aberration edge fringing!
- **00:04:** Shows full canvas with enlarged outlined cursor.

### 2.7 `v-filler-words-h265_64cb46c8.mp4` (4.73s) — Automated Filler Word & Pause Removal
Project shown: `Linear Triage.screenstudio` (webcam + screen recording).
- **00:00–00:01:** Right sidebar **Transcript editor** (`← Close Transcript editor`, heading `Edit by transcript`):
  - Button **`Remove 2 filler words`** (audio-wave-minus icon) — tooltip: **`Cut every detected filled pause ("um", "uh"...) out of the video`**
  - Button **`Tighten 2 pauses`** (bars-pinch icon) — tooltip: **`Shorten every long pause, keeping a natural breath on each side`**
  - Transcript body shows dotted underlines on candidate words (`so`, `um` in purple accent) and pause pills (`... 1.9s`, `... 1.4s`).
- **00:02–00:03:** User hovers/clicks `Tighten 2 pauses`.
- **00:04:** Full editor window after applying cuts:
  - Pause badges shrink from `... 1.9s` / `... 1.4s` → **`... 0.2s`**.
  - `um` words appear struck through / dimmed.
  - Timeline clips split into 4 segments (`17s · 1x`, `9s · 1x`, `5s · 1x`, trailing cut) with yellow cut teardrop badges (`0.3s ✂`, `2s ✂`, `1s ✂`, `0.4s ✂`).
  - Bottom toast banner appears: **`Removed 3.0s — ⌘Z to undo`**.
  - Visible below transcript: keyboard hint **`Type to correct the text — ⌫ cuts words out of the video, ⌘⌫ cuts them from the transcript only.`** and toggle **`Show deleted text`** (*"Keep cut words visible as strikethrough so they can be restored."*).
  - Left floating canvas toolbar displays **9 icons** (since webcam is present).

### 2.8 `v-edit-transcript-h265_d5abe4bb.mp4` (4.45s) — Manual Text Selection Cut & Restore
Project shown: `Linear Triage.screenstudio`.
- **00:00–00:01:** User highlights a sentence (`"Hey, so today I will show you how we, how we. Oh, okay, let me start again."`) in blue selection highlight.
- **00:02:** Floating context toolbar appears beside selected text with **3 actions**:
  - **`Cut video`** (scissors icon; tooltip: *"Cut this part out of the video"*)
  - **`Cut transcript`** (list-minus icon — removes from captions/transcript only without cutting video)
  - **`Play`** (play triangle)
- **00:03:** Cut sentence appears dimmed/strikethrough. Hovering a cut span displays a 2-action popover: **`Restore`** (undo-arrow icon) and **`Play`**.

### 2.9 `v-layouts-story-h265_2c9cbc2f.mp4` (19.72s) — Camera Layout Transitions & Captions
Output demo matching the 5 interactive chapters on the website (`#camera`):
- **00:00–00:02:** **Fullscreen camera** — Speaker fills 16:9 frame; bottom-center dark translucent rounded caption pill (`"Hi team, quick sprint"`).
- **00:02–00:05:** **Split screen** — Recorded app window on left, speaker cropped vertically on right over dark background; animated caption pill spans center-bottom (`"update. Last"`, `"14 and these three passed"`, `"review this morning."`).
- **00:06–00:12:** **Camera overlay** — Rounded-rectangle webcam PiP in bottom-right corner over zoomed app screen while speaker drags Kanban cards.
- **00:12–00:16:** **Screen only** — Camera steps away cleanly. At **00:15–00:16**, a circular **Glass Loupe zoom** magnifies the Assignees section with crisp refraction edge.
- **00:17–00:19:** **Camera cutout** — Speaker's webcam background is removed locally; speaker stands cleanly overlaid in bottom-right foreground over the recorded window.

### 2.10 `v-classic-zoom-h265_b04de28c.mp4` (4.65s) — Classic Zoom Demo
- Smooth full-frame zoom-in on a pricing slider interaction (`resend.com`), smoothly panning with the cursor and zooming back out over a landscape wallpaper backdrop.

### 2.11 `hero-recording_5b12c8d3.mp4` (5.55s) — Hero Recording Demo
- Very similar `resend.com` pricing slider interaction showing smooth classic zoom, cursor glide, and full-frame zoom-out revealing browser window chrome, padding, and shadow.

### 2.12 `v-aspect-wide-h265_061d80ff.mp4` (5.95s) — Wide 16:9 Layout + Captions Demo
- **00:00–00:01:** Split layout: dark app window left, webcam right, rounded dark caption pill (`"Fix"`, `"Fix the failing tests."`).
- **00:02–00:04:** Transitions to centered app window with automatic zoom into prompt input box and agent output.
- **00:05:** Smooth zoom-out revealing macOS desktop wallpaper and rounded window drop shadow.

### 2.13 `v-motion-blur-h265_55294f1b.mp4` (2.85s) — Optics-Based Motion Blur
- Extreme close-up of macOS Settings toggles (`⌘ Space` hotkey reset badge visible inside recorded app) showing directional optics-based motion blur during fast vertical camera/zoom transitions.

### 2.14 `smooth-cursor-movement_c5440dab.mp4` (5.08s) — Smooth Cursor Glide (Legacy 720p Demo)
- Older H.264 720p demo showing cursor gliding smoothly in Google Sheets (`Format → Number → Currency`) with rounded-rectangle webcam overlay at bottom-left and bottom-center caption pill (`"now"`, `"your numbers"`, `"apply the currency format."`).

### 2.15 `v-click-effects-h265_d6af7eb1.mp4` (3.13s) — Click Effects
- Notion `Changelog` table interaction showing a subtle expanding **circle/ripple click animation** under the pointer on mouse click (dates shown `2.16.3` / `Aug 3, 2023`, indicating an earlier capture reused on the new site).

### 2.16 `v-mask-sensitive-h265_a08d7e45.mp4` (3.15s) — Sensitive Data Mask Output
- Login form demo: the `Email` input field is seamlessly obscured by a soft **UI-blended blurred mask** that matches the surrounding white card background (`00:00–00:02`) even as the form animates (`Continue with passkey`).

### 2.17 `v-mask-highlight-h265_9931f7f8.mp4` (1.93s) — Highlight Mask Output
- Analytics report (`Washington, D.C. / How people are using Claude`): the `"Computer and Mathematical 18.5%"` card remains bright and crisp while all surrounding screen content dims softly.

### 2.18 `v-iphone-h265_5a1e92b7.mp4` (6.27s) — iPhone Device Frame & Loupe Zoom
- **00:00–00:01:** Dark titanium-style iPhone bezel with Dynamic Island (`09:41`, `Tue 9 Jan`) resting over monochrome wave wallpaper.
- **00:02:** Smooth tilt/zoom transition into iOS app (`My Flights`).
- **00:03–00:05:** iOS Control Center magnified through a circular **Glass Loupe** lens panning cleanly over Airplane Mode and Wi-Fi toggles.

### 2.19 `v-ipad-h265_8e750cd8.mp4` (5.60s) — iPad Device Frame & Classic Zoom
- **00:00–00:02:** Dark landscape iPad Pro bezel (`09:41 · Tue 9 Jan · 100%`) over monochrome dark gradient background.
- **00:03–00:04:** Smooth classic zoom into top-right comment popover (`Add a comment`).
- **00:05:** Smooth zoom back out to full iPad frame.

### 2.20 `Screen_Recording_2026-12-24_193036_de66479a.mp4` (8.50s, with Audio) — Website Audio Enhancer Widget
- Recorded directly off the Screen Studio homepage `#sound` section.
- **00:00–00:01:** `Standard` active — *"Your microphone as it was, with the keyboard and the room still in it."*
- **00:02–00:05:** User clicks `Noise reduction` — *"Background noise and room echo, reduced. Your voice stays the same."*
- **00:05–00:08:** User clicks `Podcast Beta` — *"Closer, fuller, and more even, as if you had a studio microphone."*
- Concentric multi-color glowing waveform rings pulse dynamically in sync with the playback voiceover.

---

## 3. Notable Features NOT Demonstrated in Any Uploaded Video

The following advertised features have **no UI or output walkthrough** in the 20 unique uploaded videos:
- Main project dashboard / project browser (open recent projects)
- Export modal / dialog (MP4 resolution/FPS/compression presets, GIF export, `.srt` transcript export, Clipboard copy)
- Shareable link upload flow, viewer page, comments, view counts, private links
- Shared project packaging / import / export (`.screenstudio` up to 20 GB)
- Command menu (`⌘K`) popover contents
- Application Preferences / Settings window (and Recording bar gear `⚙ ⌄` dropdown contents)
- Crop tool editor UI
- Captions styling / font / animation editor panel (only output captions appear in `v-layouts-story`, `v-aspect-wide`, and `smooth-cursor-movement`)
- Audio enhancement panel inside the desktop editor app (only shown on the website widget)
- AI voiceover panel & Background music track picker
- Keyboard shortcut overlay customization panel (`Show shortcuts`)
- Camera looks / color grading, Sharpen, Face tracking, and Hide during silence controls
- Speed up typing auto-detection UI
- Click sounds toggle / sound selection
- Countdown timer overlay & Pause/resume controls
- Import external video flow & Crash recovery prompt
