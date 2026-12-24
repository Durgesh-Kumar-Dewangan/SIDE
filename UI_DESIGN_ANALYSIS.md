# Screen Studio — UI & Visual Design Analysis (`UI_DESIGN_ANALYSIS.md`)

**Evidence Base:** Direct inspection of full-resolution 1080p frames from `v-recording`, `v-zoom-editing`, `v-background`, `v-shadow`, `v-cursor-size`, `v-presets`, `v-filler-words`, `v-edit-transcript`, plus uploaded screenshots (`192217`, `192610`, `192902`, `192922`, `192956`).

> **Note:** Screens **not present** in any reference material (Main Project Dashboard, Export Dialog, Preferences/Settings Window, Share Link Viewer, Command Menu `⌘K` Popover, Context Menus outside transcript selection) are explicitly marked as **Not Observed**.

---

## 1. Visual Identity & Design Language

- **Overall Aesthetic:** Sleek, dark-first macOS-native studio aesthetic balancing restrained dark slate surfaces with vibrant indigo/violet primary accents and high-contrast functional lane colors in the timeline.
- **Color Palette (Visual Approximation from Frames):**
  - **Window Chrome / Top Titlebar:** Near-black obsidian (`~#08080D`–`#0C0C12`)
  - **Canvas Stage Backdrop:** Pure/near-black void (`~#05050A`) so recorded wallpapers and rounded drop shadows pop crisply
  - **Inspector Panel Surface:** Elevated dark slate/indigo-black (`~#12121A`–`#161622`) with subtle translucent borders (`~rgba(255,255,255,0.08)`)
  - **Control / Card Surface:** Slightly lighter charcoal (`~#1E1E2B`–`#242434`)
  - **Primary Accent (CTA, active toggles, sliders, zoom track, active sidebar dot):** Electric violet-indigo (`~#5B3DF5`–`#6344FF`, matching `#4121f4` observed in hero editor HTML!)
  - **Secondary Timeline Colors:**
    - **Clip Track & Cut Badges:** Warm amber/gold gradient (`~#C98212` → `#E5A21E`) with crisp white waveform overlay
    - **Zoom Track:** Royal violet/purple pill (`~#5D4BFF`–`#7B61FF`)
    - **Mask Track:** Muted rose/magenta pill (`~#8E4367`–`#B55380`)
  - **Text Hierarchy:** Crisp white (`#FFFFFF`) for headings/active labels, cool muted gray (`~#9A9AA8`) for helper captions and inactive tabs, subtle white pill highlight for selected segmented controls.
- **Typography:**
  - Website CSS declares: `BlinkMacSystemFont, -apple-system, "SF Pro Display", "SF Pro", Inter, sans-serif` (native macOS SF Pro feel inside desktop app).
  - Numeric readouts (timecodes `0:01.00`, zoom `1.3×`, dimensions `1277 × 861`, durations `17s · 1x`) use clean tabular/aligned sans-serif figures.
- **Iconography:**
  - Website uses Google `Material Symbols Rounded` (referenced in `<link>` for `#more` grid icons) plus crisp inline stroke SVGs (`stroke-width: 1.8–2.6`, rounded caps/joins).
  - Desktop app uses clean monochrome outline icons (~16–18px) inside right rail, left canvas toolbar, and top toolbar; active icon lights up bright white with a tiny **purple indicator dot** on its right edge.
- **Corner Radii & Elevation:**
  - Generous macOS-style rounded corners on floating panels, popovers, recording bar (pill-capsule radius), inspector sub-cards, timeline segment pills, and preview canvas cards.
  - Soft ambient drop shadows separate floating toolbars, dropdown menus, and the active preview window from the canvas.

---

## 2. Screen-by-Screen UI Breakdown

### 2.1 Main Dashboard / Project Browser
- **Status:** **Not Observed** in any uploaded screenshot or video.
- *Only indirect clue:* Editor titlebar includes a **Folder icon** (next to traffic lights) and a **Trash icon**, and the recording bar includes a **Folder icon** (observed in `v-cursor-size` at `00:04`).

### 2.2 Recording Interface (Floating Bar + Window Overlay)
*(Observed in `v-recording-h265_fc104c7a.mp4`, `v-cursor-size` at `00:04`)*
- **Floating Recording Bar:** Horizontal dark translucent frosted-glass capsule centered near bottom of screen.
  - **Left:** Circular white Close button (`×`).
  - **Group 1 — Capture Target (vertical icon + stacked text label):** `Display`, `Window`, `Area`, `Device`. Active mode highlights with a rounded translucent box.
  - **Divider**
  - **Group 2 — Inputs (horizontal icon + label):**
    - Camera selector (`No camera` when off; device name when active)
    - Microphone selector (`No microphone` when off; truncated name e.g. `Scarlett 2i2 ...` with **live thin horizontal audio level meter bar** along the bottom edge when active)
    - System Audio selector (`Sound from 0 apps` / `No system audio`)
  - **Divider**
  - **Group 3 — Utilities:**
    - Folder icon *(observed in `v-cursor-size` `00:04`, absent in `v-recording`; likely recent recordings/projects shortcut — exact tooltip unconfirmed)*
    - Settings gear icon + downward chevron (`⚙ ⌄`)
- **Selection Dropdown Menus:** Native dark frosted macOS popovers opening above/below the clicked pill with crisp dividers, blue hover highlights, checkmarks (`✓`), and submenu arrows (`▸`).
- **Window Highlight Overlay:** Unselected desktop dims softly; target window receives a crisp outline with:
  - Centered app icon + app name (`Logic Pro`)
  - Dimension readout (`1277 × 861`) + compact `Resize` button (with resize-arrows icon)
  - Primary purple **`Start recording`** split button (`Start recording` | `⌄` chevron)
  - Edge floating pill: **`Adjust recording area`**
- **Floating Webcam Preview:** Rounded-square live camera preview floating in bottom-right of screen with no bulky frame.
- **Speaker Notes (Teleprompter) Floating Window:** *(Observed in `Screenshot_2026-12-24_192922_40c91f6a.png`)*
  - Compact vertical translucent dark window with muted grayscale macOS traffic lights (top-left), Play/auto-scroll button (`▷`) and Settings gear (`⚙`) (top-right).
  - Compact floating popover under gear icon containing 3 labeled sliders (`Prompter Speed`, `Notepad opacity`, `Font size` + `Reset`).

### 2.3 Video Editor — Overall Layout & Geometry
*(Observed in `v-zoom-editing`, `v-filler-words`, `v-presets`, `v-background`, `v-shadow`, `v-cursor-size`, `Screenshot_2026-12-24_192902`)*

Classic 4-region non-linear editing layout inside a dark macOS window:

```
┌────────────────────────────────────────────────────────────────────────────┐
│ ● ● ●  [Folder] [Trash]    ProjectName.screenstudio    [⌘] [↶] [↷] [Presets⌄] [Export] │
├──────────────────────────────────────────────────┬────┬────────────────────┤
│   [Aspect⌄] [Crop] [Reel mode]   [Preview Full⌄] [🔍-][🔍+] │ R  │                    │
│  ┌─┐                                             │ I  │                    │
│  │ │     ┌──────────────────────────────┐        │ G  │   Inspector /      │
│  │L│     │                              │        │ H  │   Active Sub-      │
│  │E│     │        Video Preview         │        │ T  │   Editor Panel     │
│  │F│     │           Canvas             │        │    │   (Style, Cursor,  │
│  │T│     │                              │        │ I  │   Camera, Zoom,    │
│  └─┘     └──────────────────────────────┘        │ C  │   Mask, Transcript)│
│                                                  │ O  │                    │
│ [✂]      0:01.00   |◁  ◯▷  ▷|   0:39.21  [≡] 1× ─●─ │ N  │                    │
├──────────────────────────────────────────────────┴────┴────────────────────┤
│  Ruler:      0:05           0:10           0:15           0:20             │
│  [Clip  17s · 1x]  (0.3s✂)  [Clip  9s · 1x]  (2s✂)  [Clip  5s · 1x]        │
│  [     Zoom  🔍 1.3×  Auto     ]                                           │
│  Masks:  [ Mask · Highlight 50% ]  [ Mask · Sensitive data ]               │
└────────────────────────────────────────────────────────────────────────────┘
```

### 2.4 Top Editor Toolbar
- **Left:** macOS window traffic lights, Folder icon, Trash icon.
- **Center:** Document title rendered as `<Name>.screenstudio` (`Linear Triage.screenstudio`, `Hermes Showcase.screenstudio`, `iPhone recording.screenstudio`, `Raycast.screenstudio`, `X.screenstudio`, `v-loupe.screenstudio`, `highlight.screenstudio`).
- **Right:**
  - Command menu button (`⌘` icon in circle)
  - Undo (`↶`) & Redo (`↷`) buttons (dimmed when unavailable)
  - Vertical divider
  - `Presets ⌄` button (sparkle burst icon)
  - Primary purple **`Export`** button (white upload-box icon + bold label)

### 2.5 Top macOS Application Menu Bar
*(Partially visible in `Screenshot_2026-12-24_192902_c431653d.png` — Beta build)*
- **`Screen Studio Beta` | `File` | `Edit` | `Record` | `Export` | `View` | `Window` | `Debug`** *(note: `Debug` menu may be exclusive to Beta builds)*.

### 2.6 Video Preview Canvas & Toolbars
- **Top Utility Strip (above preview frame):**
  - Left group: Aspect ratio dropdown (`Auto ⌄`, `Wide 16:9 ⌄`, `Portrait 4:5 ⌄`), `Crop` button (crop icon), conditional **`Reel mode`** button (mobile icon — appears when vertical/portrait ratio is selected).
  - Right group: `Preview quality Full ⌄` (cluster/resolution icon), Canvas zoom out (`🔍−`), Canvas zoom in (`🔍+`).
- **Left Floating Action Pill Toolbar (along left edge of canvas):**
  - **4 icons** in screen-only projects (`v-zoom-editing`):
    1. Zoom (`🔍`)
    2. Zoom+ (`🔍+`) *(exact distinction between icon 1 & icon 2 — e.g. Classic vs Loupe zoom, or Add Zoom variants — not explicitly shown)*
    3. Sensitive Data Mask (rounded box with inner barred/cutout icon)
    4. Highlight Mask (rounded box with highlighted corner)
  - **9 icons** when webcam is recorded (`v-filler-words`): adds 5 camera/layout quick-switch icons between the Zoom group and Mask group (Camera Overlay, Split Screen, Side/Cutout layout, Fullscreen Camera, Cutout silhouette).
- **Interactive Canvas Overlays:**
  - When adding a mask: full-width dark pill banner `"Drag to select the area for the new highlight mask"`, cursor becomes crosshair (`+`).
  - When editing a mask: crisp 8-point drag handle bounding box (4 corners + 4 edge midpoints).
  - Bottom toast feedback: dark rounded pill overlay e.g. `"Removed 3.0s — ⌘Z to undo"`.

### 2.7 Right Sidebar Icon Rail (Vertical Tab Navigation)
**Observed order (top to bottom, 9 icons):**
1. **Style / Background & Frame** (rounded square with corner ticks) — *Confirmed*
2. **Cursor** (pointer arrow) — *Confirmed*
3. **Camera / Layout** (screen + person overlay) — *Confirmed*
4. **Face / Tracking? (corner-bracket square)** — *Icon visible; dimmed in screen-only projects; panel never opened in videos (likely Face Tracking / Camera Enhancement or Framing)*
5. **Captions** (speech bubble with horizontal lines) — *Icon visible; panel never opened*
6. **Transcript** (quote marks + horizontal lines) — *Confirmed (`v-filler-words`, `v-edit-transcript`)*
7. **Audio** (speaker icon) — *Icon visible; panel never opened*
8. **Keyboard Shortcuts** (`⌘` command symbol) — *Icon visible; panel never opened*
9. **Animations / Motion** (Bezier curve icon) OR **Device Frame** (iPhone icon — seen at bottom of rail in `v-presets` when recording an iOS device!)

*Active indicator:* Bright white icon + small glowing purple dot to its right.

### 2.8 Inspector Panel Component Patterns
- **Sub-Editor Header:** Full-width rounded secondary pill button with back arrow (e.g. `← Close Zoom editor`, `← Close Mask editor`, `← Close Transcript editor`).
- **Segmented Controls / Tab Pills:** Horizontal strip with subtle dark border around active tab (`Wallpaper | Gradient | Color | Image | Unsplash`, `Classic | Directional`, `Sensitive Data | Highlight`).
- **Sliders:** Thin purple-filled track + circular violet-white knob + right-aligned **`Reset`** button. Dragging reveals a live floating dark numeric badge underneath the knob (`55%`, `4.3`, `24.0`).
- **Toggle Switches:** iOS/macOS capsule switches, muted gray when off, bright purple (`~#6344FF`) when on.
- **Color Inputs:** Rounded square swatch + monospace hex field (`#C33764`, `#1D2671`, `#4776E6`, `#000000`) + optional sparkle randomize icon button.
- **2D XY Position Pad:** Rounded dark rectangle containing a circular draggable ring handle (`Inset position`).
- **8-Dot Anchor Grid:** 3×3 perimeter grid with **no center dot** (`Camera Position`) using purple radial glow on the selected dot.
- **Layout Thumbnail Cards:** Visual mini-previews (`Camera overlay`, `Split screen`, `Camera cutout`) with bold white border when selected.

### 2.9 Timeline & Transport Controls
- **Transport Bar (centered directly above timeline ruler):**
  - Left edge: Scissors split button (`✂`)
  - Center: Current timecode (`0:01.00`), Skip back (`|◁`), Circular Play/Pause (`◯▷`), Skip forward (`▷|`), Total duration (`0:39.21`)
  - Right cluster: Audio/waveform toggle icon, Playback speed button (`1x`), Timeline zoom slider (track + circular handle)
- **Timeline Ruler:** Sparse time markers (`0:05`, `0:10`, `0:15`, `0:20`) with tiny dot sub-ticks.
- **Dual Playheads:**
  - **Active Playhead:** Vertical violet/blue hairline capped by a purple teardrop dot.
  - **Hover / Scrub Preview Playhead:** Vertical faint gray hairline capped by a gray circle dot.
- **Tracks (Stacked vertically):**
  1. **Clip Track (Amber/Gold):** Rounded rectangular clip pills displaying subtle audio waveform + centered label `Clip` and duration/speed (`3s · 1x`, `17s · 1x`). White vertical trim bars appear on selected/hovered edges. **Cut Junction Badges** float above seams as yellow teardrop pins (`0.3s ✂`, `2s ✂`, `1s ✂`, `0.4s ✂`).
  2. **Zoom Track (Purple/Violet):** Rounded violet bars displaying `Zoom`, `🔍 1.3×`, mouse icon `Auto`, left/right white trim handles. Hovering empty space shows a translucent purple **`+`** pill to insert a zoom.
  3. **Masks Track (Rose/Pink):** Labeled `Masks` on left margin. Rounded pink bars displaying `Mask`, swatch + `Highlight 50%` / `Highlight 76%` / `Sensitive data`. Hovering empty space shows a pink **`+`** block to insert an adjacent mask.

### 2.10 Popovers & Context Menus Observed
- **Presets Popover (`v-presets`):** Anchored right below `Presets ⌄` button; vertical list of saved presets with `Matches project` subtle badge, hover tooltip `Click to apply`, per-item gear icon (`⚙`), warning note text, bottom inline creation row (`New preset name...` + purple `Create new preset` button).
- **Transcript Selection Menu (`v-edit-transcript`):** Floating dark rounded card beside highlighted text with icon + label rows: `Cut video`, `Cut transcript`, `Play`. Hovering struck-through cut text shows `Restore`, `Play`.
- **Recording Bar Dropdowns (`v-recording`):** Frosted native macOS menus.

### 2.11 Settings Screen & Export Interface
- **Status:** **Not Observed** in any uploaded video or screenshot. Only referenced textually on the website (MP4 720p/1080p/4K up to 60fps, GIF up to 1080p, Shareable links 1080p 60fps up to 30 min, Shared projects up to 20 GB, `.srt` export, Clipboard copy, Privacy/analytics toggle).

---

## 3. Interaction & Motion Design Observations

- **Spring / Physics Feel:** Zoom transitions, layout morphs (e.g., Fullscreen → Split screen → PiP Overlay → Cutout), and cursor paths all use smooth, damped ease/spring motion rather than linear keyframes.
- **Optics-Based Motion Blur:** Fast transitions apply directional blur along velocity vectors (`v-motion-blur`, `v-shadow` intro).
- **Responsive Tooltips & Live Value Feedback:** Sliders pop numeric readouts directly under the thumb during drags; transcript buttons display explanatory dark floating tooltips on hover (`Remove 2 filler words`, `Tighten 2 pauses`).
- **Non-Destructive Visual Affordances:** Disabled masks dim out in the timeline rather than disappearing; deleted transcript text stays visible with strikethrough when `Show deleted text` is enabled; cut clip seams display yellow duration badges so users can see/restore removed time.
- **Direct Manipulation:** On-canvas mask dragging/resizing (8 handles), 2D XY pad for `Inset position`, drag-to-trim edges on timeline clips/zooms/masks with bidirectional `◁|▷` arrows.
