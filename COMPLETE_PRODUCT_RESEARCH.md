# Screen Studio — Complete Product Research & Cross-Reference Synthesis (`COMPLETE_PRODUCT_RESEARCH.md`)

**Purpose:** Executive research synthesis and cross-reference analysis comparing the official Screen Studio website (`screen.studio`, v4) against all 21 uploaded videos (20 unique) and 5 screenshots. Intended solely as reference documentation for a future independent Windows application — **no code or new application design is included**.

---

## 1. Executive Product Summary

Screen Studio (v4) is a **dark-first, macOS-native, offline-first screen recording and automated demo-video editor** (`macOS Ventura 13.1+`, Apple Silicon optimized, built on `ScreenCaptureKit`).

Its **defining technical architecture** (explicitly documented in the website FAQ) is **decoupled cursor capture**:
1. Screen video is recorded **without** the OS mouse cursor baked into the frames.
2. Synchronized cursor position, click, and state metadata are recorded on a separate stream.
3. All cursor effects (size, style/variants, smoothing, motion blur, idle hide, end-of-clip looping, click ripples) and automatic zooms/re-framing are computed **non-destructively in post-production**.

Its **core value proposition** is turning raw screen captures into polished product demos, courses, and vertical social clips with minimal manual editing via:
- Automatic & manual **Classic / Glass Loupe** zooms + **6.5× real-time upscaling (Clarity)**
- **5 animated webcam/screen layouts** including local background removal (**Camera cutout**)
- **Edit-by-transcript** with one-click filler-word removal & pause tightening
- **Local audio enhancement** (`Standard`, `Noise reduction`, `Podcast Beta`)
- **Brand styling & presets** (wallpapers, gradients, color, image, Unsplash, padding, shadow, inset, iPhone/iPad frames)
- **Privacy & highlight masks**
- **1-click aspect ratio adaptation** (`Auto`, `16:9`, `1:1`, `4:5`, `9:16`) + social **Reel mode** safe-zone overlays

---

## 2. Commercial & Platform Facts (from Website HTML)

- **Pricing:** All features included in both plans:
  - **Monthly:** `$29 / month` (billed monthly)
  - **Yearly:** `$9 / month` (billed yearly)
  - **Education Discount:** `40% off` for students & educators
  - **Legacy One-Time Licenses:** Existing licenses remain valid (renewable for updates), no longer sold to new buyers.
- **Payment / Licensing:** Lemon Squeezy.
- **Windows Support:** Explicitly stated as **not planned** (*"No, and there are no near-future plans to add Windows support. Currently, Screen Studio only supports macOS."*).
- **Privacy Posture:** Offline-first. Recordings, projects, local transcripts (Whisper / Apple Speech), voice enhancement, face tracking, camera cutouts, debanding, upscaling, and encoding run on-device. Optional cloud features (Shareable links, Shared projects, Cloud transcription, AI voiceover) disclose before anything leaves the device. Usage analytics exclude recording content and can be disabled in Settings.

---

## 3. Cross-Reference Analysis: Website vs. Videos & Screenshots

### 3.1 Advertised on Website, **NOT** Demonstrated in Any Uploaded Asset
| Feature | Website Location | Gap Description |
|---|---|---|
| Export dialog (MP4 720p/1080p/4K 60fps, compression presets, GIF 1080p, `.srt`) | `#sharing`, `#more`, RSC | Zero export UI frames uploaded |
| Shareable links, Private links, Timestamped comments, View counts | `#sharing`, `#more` | `v-share-link-h265.mp4` referenced in HTML but not uploaded |
| Copy finished video to Clipboard | `#sharing` | No UI/demo |
| Shared editable projects (up to 20 GB) | `#sharing`, `#more` | No UI/demo |
| Captions customization panel (fonts, animation styles) | `#captions` | `v-captions-h265.mp4` not uploaded; only output captions appear in 3 videos |
| Command menu (`⌘K`) popover | `#more` | Button visible in editor, never opened |
| Application Preferences / Settings window | `#privacy` | Never shown |
| Recording bar gear menu (`⚙ ⌄`) & `Start recording ⌄` dropdown | `#recording` | Present on screen in `v-recording`, never opened |
| Pause & resume recording | `#more` | No UI/demo |
| Pre-recording Countdown | `#more` | No UI/demo |
| Global start/stop shortcut keybinding | `#more` | Keybinding never specified |
| Crash recovery UI (2-second autosave) | `#recording`, `#more` | No UI/demo |
| Import external video | `#more` | No UI/demo |
| Crop tool UI | `#more` | `Crop` button visible in editor, never opened |
| Speed up typing detection | `#more` | No UI/demo |
| AI voiceover | `#more`, `#privacy` | No UI/demo |
| Background music | `#more` | No UI/demo |
| Show keyboard shortcuts overlay & customization panel | `#more`, RSC | `⌘` icon visible on right rail, never opened |
| Hide during silence (webcam) | `#camera` | No UI/demo |
| Face tracking | `#camera` | No UI/demo |
| Camera looks (color grading) & Sharpen | `#more` | No UI/demo |
| Click sounds | `#more` | No UI/demo |
| Debanding | `#privacy` | No UI/demo |
| Square `1:1` & Vertical `9:16` demo videos + live `Reel mode` overlays | `#aspect-ratio` | Only `16:9` demo & `Portrait 4:5` preset preview seen |
| Shadow angle, distance, and softness sliders | `#style` | Only strength (`55%`) & `Classic | Directional` visible |
| `Resize recorded window` web graphic (`resize-window.webp`) | `#recording` | Only the `Resize` button inside `v-recording` overlay is seen |

### 3.2 Demonstrated in Videos/Screenshots, **NOT** Clearly Explained on Website
- **Full Editor Layout & Chrome:** Dual playhead (active purple vs hover gray), 4-icon vs 9-icon adaptive left canvas toolbar, 9-icon right sidebar rail, top toolbar `Folder`/`Trash`/`⌘`/`Undo`/`Redo`/`Presets`/`Export`, `.screenstudio` bundle naming.
- **Exact Cursor Style Pack:** 6 primary style tiles + 7 colorful illustrated **`Variant`** cursors (yellow arrow, blue arrow, red arrow, red dot, hand, pencil, rocket), `Always use pointer cursor`, `Hide cursor` (full hide), and nested `Loop cursor position duration` slider.
- **Recording Bar Details:** Live horizontal mic level meter bar inside mic pill, `Max camera resolution ▸`, `Hide camera preview`, `Reduce noise and normalize volume`, `Disable auto gain control`, and Folder icon shortcut (`v-cursor-size` `00:04`).
- **Speaker Notes Controls:** Exact sliders (`Prompter Speed`, `Notepad opacity`, `Font size` + `Reset`) and auto-scroll `Play` button.
- **Inset Frame Controls:** `Inset size` (`4.3`–`24.0`), `Inset color` (`#000000`), `Inset opacity`, and 2D XY pad `Inset position` (website only briefly mentions "inset").
- **Mask Editor Workflow:** Drag-to-draw banner + crosshair, 8-handle box editor, `Focus the timeline on the mask start`, `Highlight mask opacity` percentage badge (`50%`, `76%`), `Disable` non-destructive toggle, adjacent `+` insertion button on timeline.
- **Transcript Editing Nuances:** `Cut video` vs `Cut transcript` distinction, `Restore` popover, `Show deleted text` toggle, dotted underlines on candidate filler words, inline pause pills (`1.9s` → `0.2s`), `⌘⌫` vs `⌫` shortcuts, bottom toast `"Removed 3.0s — ⌘Z to undo"`.
- **Presets UX Detail:** Explicit warning that presets are **not auto-updated** after modifying a project; `Matches project` active indicator; `Portrait 4:5` aspect ratio option (not listed in website's Wide/Square/Vertical tabs!).
- **Camera Position Grid:** Specifically **8 perimeter dots** (no center dot).
- **Beta Menu Bar:** `Screen Studio Beta | File | Edit | Record | Export | View | Window | Debug`.
- **Wallpaper Attribution:** `"Those beautiful images were created by Black Pixel Studio"`; category pills (`★`, `macOS`, `Spring`, `Sunset`, `Radiant`); `Pick random wallpaper` button.
- **Background Image Paste:** `"Click to select, drop image, or press ⌘ V while hovering."`

### 3.3 Features Appearing Across Multiple Assets
- **Glass Loupe zoom:** `v-cursor-size` (`00:00–00:01`), `v-layouts-story` (`00:15–00:16`), `v-iphone` (`00:03–00:05`), `Screenshot_192217` (Product Hunt carousel).
- **Classic zoom:** `v-classic-zoom`, `hero-recording`, `v-zoom-editing`, `v-ipad`, `v-aspect-wide`, `v-mask-sensitive`.
- **Captions output:** `v-layouts-story`, `v-aspect-wide`, `smooth-cursor-movement`.
- **Camera layouts:** `v-layouts-story` (all 5), `v-presets` (Overlay, Split, Cutout, Hide), `v-aspect-wide` (Split/Centered), `smooth-cursor-movement` (Overlay), `Screenshot_192217` (Split Screen card).
- **Recording bar:** `v-recording` (duplicated upload), `v-cursor-size` (`00:04`, showing an additional folder icon).
- **Audio enhancer widget:** `Screenshot_192956` + `Screen_Recording_2026-12-24_193036`.

### 3.4 Differences, Ambiguities & Unclear Behaviors
1. **Aspect Ratios:** Website highlights 3 ratios (`Wide 16:9`, `Square 1:1`, `Vertical 9:16`), whereas `v-presets` explicitly shows **`Portrait 4:5`** and **`Auto`** inside the editor dropdown. Complete ratio list is unconfirmed.
2. **Recording Bar Folder Icon:** Appears in `v-cursor-size` (`00:04`) between audio selector and gear icon, but is **absent** in `v-recording` (`fc104c7a`). May reflect a newer/older app version or contextual state.
3. **Left Floating Canvas Toolbar Zoom Icons:** Top two icons show `🔍` and `🔍+`, but videos never hover/label them—exact distinction (e.g., Classic vs Loupe zoom insertion vs canvas zoom) is unconfirmed.
4. **Right Sidebar Icon #4 (corner-bracket square) & #9 (Bezier curve vs Phone):** Icon #4 is dimmed when no camera is present (strongly suggests Face Tracking / Camera Effects, unconfirmed). Icon #9 switches to a phone icon in `v-presets` (iPhone recording) vs Bezier curve in desktop recordings.
5. **Shadow Sliders:** Website copy states *"Set the shadow's angle, distance, and softness"*, whereas `v-shadow` only shows the `Shadow` strength slider (`55%`) and `Classic | Directional` toggle (angle/distance/softness may appear below scroll or only when `Directional` is enabled).
6. **Legacy vs Current Demo Captures:** `smooth-cursor-movement.mp4` (`720p H.264`) and `v-click-effects` (`Aug 3, 2023` Notion date) are older assets alongside newer v4 HEVC 1080p demos.
7. **Dual Recording-Time vs Post-Production Noise Reduction:** `v-recording` shows `Reduce noise and normalize volume` + `Disable auto gain control` in the mic dropdown, while the website `#sound` section shows `Standard`, `Noise reduction`, and `Podcast Beta`. It is unclear how the two interact (whether recording-time processing is separate/destructive vs non-destructive post-production).
8. **Missing Right-Side Text Cutoff in `v-zoom-editing`:** Slightly cropped frame (`1578×1080`) cuts off the exact numeric value of `Zoom level` slider tooltip and right ends of Zoom editor helper text.
9. **Preset Gear Menu (`⚙`) & Per-Preset Sync:** It is unclear what exact actions live inside the gear menu (`Update from project`, `Rename`, `Share`, `Duplicate`, `Delete`?).
10. **Sensitive Data Mask Mechanism:** `v-mask-sensitive` shows seamless UI-blended hiding, and `v-zoom-editing` shows a `Sensitive data` pill, but the exact blur/inpainting/pixelation parameters inside the Mask editor when `Sensitive Data` is toggled were not shown.

---

## 4. Document Index (Complete Deliverables)
1. `WEBSITE_ANALYSIS.md` — Homepage HTML, SEO, pricing, architecture, RSC payload, asset audit.
2. `VIDEO_TUTORIAL_ANALYSIS.md` — Technical metadata + frame-by-frame timestamped breakdown of all 21 MP4s (20 unique) and 5 PNGs.
3. `COMPLETE_FEATURE_INVENTORY.md` — Categorized master list of every discovered feature with verification tags (`[V+W]`, `[V]`, `[W]`).
4. `UI_DESIGN_ANALYSIS.md` — Colors, typography, layout diagrams, toolbars, side rails, timeline, popovers, interaction/motion design.
5. `FEATURE_BEHAVIOR_DOCUMENTATION.md` — Behavioral specs (location, activation, settings, result, source) per feature.
6. `SETTINGS_AND_CONFIGURATION_LIST.md` — Exact inventory of all observed toggles, sliders, tabs, dropdowns, and unobserved menus.
7. `KEYBOARD_SHORTCUTS.md` — Strictly verified shortcuts (`⌘K`, `⌘Z`, `⌫`, `⌘⌫`, `⌘V`) + missing/unspecified bindings.
8. `COMPLETE_PRODUCT_RESEARCH.md` — This executive synthesis, cross-reference matrix, and ambiguity register.
