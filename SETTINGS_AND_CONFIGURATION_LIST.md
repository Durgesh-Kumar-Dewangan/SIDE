# Screen Studio — Settings & Configuration List (`SETTINGS_AND_CONFIGURATION_LIST.md`)

A consolidated reference of every **observed or explicitly documented** setting, toggle, slider, selector, and configuration value across the official website, videos, and screenshots.

> **Legend:** `Exact UI` = directly read from video/screenshot · `Website Only` = named on website without visible control widget · `Unobserved` = menu/arrow visible but contents not shown.

---

## 1. Recording Bar & Capture Settings

| Setting / Option | Control Type | Values / Options | Default / Notes | Source |
|---|---|---|---|---|
| Capture Mode | Segmented icon buttons | `Display`, `Window`, `Area`, `Device` | — | Exact UI (`v-recording`) |
| Window Resize | Action button + size readout | Exact pixel dims shown (`1277 × 861`) + `Resize` | Preset dimensions list unobserved | Exact UI (`v-recording`) |
| Camera Device | Dropdown menu | Connected devices (e.g. `ILCE-7CM2 (default)`), `Don't record camera` | Default system camera marked `(default)` | Exact UI (`v-recording`) |
| Max camera resolution | Submenu (`▸`) | *Submenu options not shown* | Inside camera dropdown | Unobserved (`v-recording`) |
| Hide camera preview | Menu toggle | On / Off | Inside camera dropdown | Exact UI (`v-recording`) |
| Microphone Device | Dropdown menu | Connected mics (e.g. `MacBook Pro Microphone (default)`, `Scarlett 2i2 USB`), `Don't record microphone` | Default system mic marked `(default)` | Exact UI (`v-recording`) |
| Reduce noise and normalize volume | Menu toggle | On / Off | Recording-time mic option | Exact UI (`v-recording`) |
| Disable auto gain control | Menu toggle | On / Off | Recording-time mic option | Exact UI (`v-recording`) |
| System Audio Mode | Dropdown radio | `Record system audio from all apps`, `Record system audio from selected apps`, `Don't record system audio` | Per-app checklist lists running apps | Exact UI (`v-recording`) |
| Start recording dropdown (`⌄`) | Split button submenu | *Contents not shown* | Attached to purple `Start recording` button | Unobserved (`v-recording`) |
| Recording bar Settings (`⚙ ⌄`) | Popover menu | *Contents not shown* | Far right of recording bar | Unobserved (`v-recording`) |
| Hide desktop icons | Recording utility | On / Off | Hides desktop files during recording | Website + Screenshot (`192902`) |
| Countdown | Setting | *Exact durations not shown* | Pre-recording countdown | Website Only (`#more`) |
| Global record shortcut | Shortcut setting | *Default keybinding not shown* | Start/stop from anywhere | Website Only (`#more`) |
| Crash recovery autosave | Automatic behavior | Every `2 seconds` | Fixed interval stated on website | Website Only (`#recording`) |

## 2. Speaker Notes (Teleprompter) Settings
*(Observed in `Screenshot_2026-12-24_192922_40c91f6a.png`)*

| Setting | Control Type | Notes | Source |
|---|---|---|---|
| Auto-scroll playback | Play icon button (`▷`) | Top-right of Speaker Notes window | Exact UI |
| `Prompter Speed` | Slider | Speedometer icon | Exact UI |
| `Notepad opacity` | Slider | Half-circle contrast icon | Exact UI |
| `Font size` | Slider + `Reset` | `AA` icon | Exact UI |

## 3. Canvas & Aspect Ratio Controls

| Setting | Control Type | Values / Options | Source |
|---|---|---|---|
| Aspect ratio | Dropdown | `Auto`, `Wide 16:9`, `Portrait 4:5`, `Square 1:1` *(website)*, `Vertical 9:16` *(website)* | Exact UI + Website |
| Crop | Toolbar button | Opens crop tool *(interior controls not shown)* | Exact UI (`filler_04.3`, `bg_01.5`) |
| Reel mode | Toggle button / tabs | `Off`, `Instagram`, `TikTok`, `YouTube` *(appears on vertical/portrait ratios)* | Exact UI (`v-presets`) + Website |
| Preview quality | Dropdown | `Full` *(other options not shown)* | Exact UI (all editor frames) |
| Canvas zoom | Buttons | Zoom out (`🔍−`), Zoom in (`🔍+`) | Exact UI (top canvas bar) |

## 4. Style, Background, Inset & Shadow Settings

| Setting | Control Type | Values / Details | Source |
|---|---|---|---|
| Background Type | Segmented tabs | `Wallpaper`, `Gradient`, `Color`, `Image`, `Unsplash` | Exact UI (`v-background`) |
| Wallpaper Category | Filter pills | `★` (Favorites), `macOS`, `Spring`, `Sunset`, `Radiant` *(more may exist past scroll)* | Exact UI (Screenshot `192902`) |
| Pick random wallpaper | Action button | Randomly selects wallpaper | Exact UI (Screenshot `192902`) |
| Background Gradient | 2× Color swatch + Hex + Randomize | e.g. `#C33764`, `#1D2671` + sparkle randomize button | Exact UI (`v-background`) |
| Gradient Hue | Slider | Palette icon | Exact UI (`v-background`) |
| Background Color | Color swatch + Hex + Randomize | e.g. `#4776E6` + sparkle randomize button | Exact UI (`v-background`) |
| Background Image | Dropzone | Click, drag-drop, or `⌘V` while hovering | Exact UI (`v-background`) |
| Background blur | Slider | Shown under `Image` tab | Exact UI (`v-background`) |
| Unsplash Photos | Search input + Refresh (`↻`) + Grid | Attributed photo results | Exact UI (`v-background`) |
| Padding | Slider + `Reset` | Outer padding around screen capture | Exact UI (`v-background`) |
| Inset (enabled) | Toggle switch | "Add inset around the screen." | Exact UI (`v-shadow`) |
| Inset size | Slider + `Reset` | Numeric tooltip (observed `4.3`–`24.0`) | Exact UI (`v-shadow`) |
| Inset color | Color swatch + Hex | Observed `#000000` | Exact UI (`v-shadow`) |
| Inset opacity | Slider + `Reset` | Controls inset frame transparency | Exact UI (`v-shadow`) |
| Inset position | 2D XY Pad + `Reset` | Draggable circle handle offsets inset frame | Exact UI (`v-shadow`) |
| Shadow strength | Slider + `Reset` | Numeric tooltip (observed `55%`) | Exact UI (`v-shadow`) |
| Shadow style | Segmented toggle | `Classic`, `Directional` | Exact UI (`v-shadow`) |
| Shadow angle / distance / softness | *Not scrolled into view* | Described on website `#style` | Website Only |

## 5. Cursor Settings

| Setting | Control Type | Values / Details | Source |
|---|---|---|---|
| Cursor size | Slider + `Reset` | Scales cursor non-destructively | Exact UI (`v-cursor-size`) |
| Cursor style | 6 icon tiles | Classic pointer, alt pointer, dot/circle, custom illustrated pack, solid white/light pointer, dark outlined pointer | Exact UI (`v-cursor-size`) |
| Variant *(sub-row)* | 7 icon tiles | Appears for illustrated pack: yellow cartoon arrow, blue arrow, red arrow, red dot, yellow hand, yellow pencil, red rocket | Exact UI (`v-cursor-size`) |
| Always use pointer cursor | Toggle switch | "Don't change cursor, even if selecting text, etc." | Exact UI (`v-cursor-size`) |
| Hide cursor if not moving | Toggle switch | Fades resting cursor | Exact UI (`v-cursor-size`) |
| Loop cursor position | Toggle switch | "Near the end of the video, cursor will move back to its initial position" | Exact UI (`v-cursor-size`) |
| Loop cursor position duration | Slider + `Reset` | Nested card visible when loop is ON | Exact UI (`v-cursor-size`) |
| Hide cursor | Toggle switch | Crossed-eye icon; hides cursor entirely | Exact UI (`v-cursor-size`) |
| Click effect | Section header | *Individual style controls scrolled below fold* (circle / ripple advertised) | Exact UI header + Website |
| Click sounds | *Unobserved* | Optional click sound playback | Website Only (`#more`) |
| Smooth cursor / Motion blur | *Controls not shown* | Demonstrated in output videos | Website + Video output |

## 6. Camera & Layout Settings

| Setting | Control Type | Values / Details | Source |
|---|---|---|---|
| Hide camera | Toggle switch | Turns camera layer on/off | Exact UI (`v-presets`) |
| Default layout | Visual card picker | `Camera overlay`, `Split screen`, `Camera cutout` *(plus `Fullscreen camera` & `Screen only` in left rail/site)* | Exact UI (`v-presets`) |
| Camera Position | 8-dot anchor grid | Top-L/C/R, Mid-L/R, Bottom-L/C/R (**no center dot**) | Exact UI (`v-presets`) |
| Hide during silence | *Not shown* | Auto-hides webcam when speaker stops talking | Website Only (`#camera`) |
| Face tracking | *Not shown* | Local face-centering crop | Website Only (`#camera`) |
| Camera looks & strength | *Not shown* | Color grading presets + strength | Website Only (`#more`) |
| Sharpen | *Not shown* | Webcam sharpening | Website Only (`#more`) |

## 7. Zoom Editor Settings

| Setting | Control Type | Values / Details | Source |
|---|---|---|---|
| Zoom style | Picker button | `Classic` *(plus `Loupe` advertised/demonstrated)* | Exact UI (`v-zoom-editing`) |
| Instant animation | Toggle switch | "If enabled, the zoom will be applied without any animation." | Exact UI (`v-zoom-editing`) |
| Zoom position | Picker button | `Auto` ("Zoomed camera will automatically keep mouse cursor visible.") | Exact UI (`v-zoom-editing`) |
| Zoom level | Slider | Numeric zoom factor shown on timeline pill (e.g. `1.3×`) | Exact UI (`v-zoom-editing`) |

## 8. Mask Editor Settings

| Setting | Control Type | Values / Details | Source |
|---|---|---|---|
| Mask type | Segmented toggle | `Sensitive Data`, `Highlight` | Exact UI (`v-zoom-editing`) |
| Focus the timeline on the mask start | Action button | Jumps playhead/timeline view to mask start | Exact UI (`v-zoom-editing`) |
| Highlight mask opacity | Slider + `Reset` | Reflected on timeline pill (e.g. `50%`, `76%`) | Exact UI (`v-zoom-editing`) |
| Disable | Toggle switch | Keeps mask on timeline without applying it | Exact UI (`v-zoom-editing`) |

## 9. Transcript, Captions & Audio Settings

| Setting | Control Type | Values / Details | Source |
|---|---|---|---|
| Remove filler words | Action button | `"Remove N filler words"` — cuts `"um"`, `"uh"`, etc. | Exact UI (`v-filler-words`) |
| Tighten pauses | Action button | `"Tighten N pauses"` — shortens pauses leaving breath (`1.9s` → `0.2s`) | Exact UI (`v-filler-words`) |
| Show deleted text | Toggle switch | "Keep cut words visible as strikethrough so they can be restored." | Exact UI (`v-filler-words`) |
| Transcription engine | *Settings UI not shown* | Local (Whisper or Apple speech recognition) vs optional Cloud transcription | Website Only (`#privacy`) |
| Caption style & animation | *Settings UI not shown* | Multiple text & animation styles | Website Only (`#captions`) |
| Audio enhancement mode | Segmented tabs *(website widget)* | `Standard`, `Noise reduction`, `Podcast` (`Beta`) | Exact UI (website/recording) |
| Background music / AI voiceover | *Settings UI not shown* | Looping music track; script-based cloud voiceover | Website Only (`#more`, `#privacy`) |

## 10. Presets, Timeline, Export & Preferences

| Setting | Control Type | Values / Details | Source |
|---|---|---|---|
| New preset name | Text input + button | `"New preset name..."` + `Create new preset` | Exact UI (`v-presets`) |
| Preset management gear (`⚙`) | Per-row button | *Menu contents not opened* (likely Update/Rename/Delete/Share) | Unobserved (`v-presets`) |
| Clip speed | Indicator (`1x`) | Observed on clips & transport bar *(speed options menu not shown)* | Exact UI (`v-zoom-editing`) |
| Timeline zoom | Slider | Horizontal zoom slider right of transport bar | Exact UI (`v-zoom-editing`) |
| Export MP4 Resolution | *Dialog not shown* | `720p`, `1080p`, `4K` | Website Only (`#sharing`) |
| Export MP4 Frame Rate | *Dialog not shown* | Up to `60 fps` | Website Only (`#sharing`) |
| Export Compression Preset | *Dialog not shown* | Referenced in website RSC payload | Website Only |
| Export GIF | *Dialog not shown* | Up to `1080p` looping GIF | Website Only (`#sharing`) |
| Export Transcript | *Dialog not shown* | `.srt` file matching edited video | Website Only (`#more`) |
| Shareable Link Spec | *Dialog not shown* | `1080p` at `60 fps`, max `30 minutes`, privacy/access toggle, comments, view counts toggle | Website Only (`#sharing`, `#more`) |
| Shared Project Package | *Dialog not shown* | Single file up to `20 GB` | Website Only (`#sharing`) |
| Usage Analytics | App Settings toggle | Opt-out toggle ("turn them off in Settings anytime") | Website Only (`#privacy`) |
