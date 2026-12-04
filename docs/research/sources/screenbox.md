# Screenbox: feature inventory (researched 2026-12-03)

**Product:** Screenbox Media Player by Tung Huynh, https://github.com/huynhsontung/Screenbox
**Current version:** **v0.25.1** (hotfix tagged 03 Dec 2026. Its only note: "fix(playback): prevent cold-start file activation from opening paused"). The latest release with full notes is **v0.25.0** (02 Dec 2026, marked "Latest" on the releases page when it was fetched). The Store catalog reports v0.25.1 as the latest release note, with the Store listing last updated 2026-12-04 01:45 UTC.
**License:** GPL-3.0, confirmed by the repo LICENSE and the Store catalog entry ("GNU General Public License v3.0").
**Price:** Free. No in-app purchases. Rated ESRB E. Store rating 4.4 from 122 ratings.

Key: "Not found" means the feature was looked for in the sources (UI strings, settings page, player controls, view models) and is absent. Treat these as absent unless a later release adds them.

| Area | Feature | Detail | Source URL |
|---|---|---|---|
| Engine | LibVLC / LibVLCSharp playback engine | Built on LibVLC. LibVLCSharp.UWP since v0.22; LibVLC 3.0.23 and LibVLCSharp 3.10.0 since v0.20; LibVLC.UWP updated again in v0.25.0. Plays most formats without add-ons. | https://github.com/huynhsontung/Screenbox ; https://github.com/huynhsontung/Screenbox/releases |
| Engine | App platform | A UWP app, .NET Native AOT since v0.21 (which nearly halved app size in v0.23), .NET 11 since v0.25.0. Video view uses Vortice.Windows (D3D11) since v0.22. | https://github.com/huynhsontung/Screenbox/releases |
| Engine | GPU swapchain fallback | Swapchain creation is resilient, with a WARP software fallback (v0.24). | https://github.com/huynhsontung/Screenbox/releases |
| Engine | Video upscaling method | Advanced setting: Bilinear (Linear), Point, or Super resolution (D3D11 upscaler). Desktop only. Needs a relaunch. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| Engine | Advanced mode and VLC arguments | The "Advanced mode" toggle lets you set global VLC command-line arguments (sanitized). In-player "Set playback options" passes per-media VLC options. Falls back to basic options if VLC rejects them. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/SettingsPageViewModel.cs ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml |
| Formats | File associations (video) | 3gp/3gpp/3g2/3gp2, avi, f4v, flv, swf, mkv, mpg/mpeg, m2t/ts, m2ts/mts, m4v, mp4/mpg4, mxf, ogv, ogm (v0.18.1), mov/qt, rm/rmvb, vob, webm, asf, wm, wmv, wtv | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Package.appxmanifest |
| Formats | File associations (audio) | aac/adts, ac3, aiff/aif/aifc, ape, dts, flac, mka, mid/midi, mp3, m4a, m4b, nist, ogg/oga, spx, opus, ra, weba, wav, wma, wv/wvc | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Package.appxmanifest |
| Formats | Playlist files | M3U/M3U8 file association. Playlists can be imported and exported as M3U8 (v0.18.3). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Package.appxmanifest ; https://github.com/huynhsontung/Screenbox/releases?page=2 |
| Formats | Open URL / network stream | The Open menu has File, Folder and URL items (access keys F, O, U). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/KeyboardResources.resw |
| UI | Fluent design UI | "Fluent Design user interface". Uses NavigationView, SettingsCards/Expanders, animated icons. | https://github.com/huynhsontung/Screenbox |
| UI | Mica / backdrop | The main page applies WinUI 2 `BackdropMaterial.ApplyToRootOrPageBackground` (Mica on Windows 11). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/MainPage.xaml |
| UI | App theme | Choose System default, Light or Dark (v0.15). High-contrast overrides on the player page. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml |
| UI | Custom title bar | Titlebar control (v0.18). The window title shows the current media name and dims when the window is inactive. | https://github.com/huynhsontung/Screenbox/releases?page=2 ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml |
| UI | Compact overlay / picture-in-picture | Always-on-top compact window, 240 px tall, width matched to the video's aspect ratio. Opened with Ctrl+M or a button (desktop only). | https://github.com/huynhsontung/Screenbox ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerControlsViewModel.cs |
| UI | Full screen | Entered with F, F11, a double-tap or double-click on the video, or a button. Esc exits (v0.18.3). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml.cs |
| UI | Mini-player | Minimizing the player leaves a small 128 px floating bar with a restore button while you browse the library (I key restores). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml |
| UI | Window auto-resize | Setting: Never / On launch / Always resize the window to the video's native resolution (default Never since v0.17). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs ; https://github.com/huynhsontung/Screenbox/releases?page=2 |
| UI | Window size presets | Keys 1/2/3/4 set the window to 50%, 100% or 150% of video size, or fill the screen. Ctrl+Plus/Minus resize about 10% per step. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs |
| UI | On-screen display (OSD) | Status badges for volume, speed, aspect ratio/scale, seek, track and chapter changes, and subtitle toggles. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs ; https://github.com/huynhsontung/Screenbox/releases |
| UI | Controls auto-hide | Hide delay of 1–5 s (v0.17). Toggle to show on-screen controls. The cursor hides along with the controls. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| UI | Remaining/elapsed time toggle | Clicking the time display switches between elapsed and remaining time. The choice persists. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerControlsViewModel.cs |
| UI | Drag and drop to play | Drop files anywhere in the window to play (v0.15). Dropping a subtitle file during playback loads it. Dragging over the queue button opens the queue so you can drop items into it. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml.cs |
| UI | Audio-only "now playing" view | Shows album art with a blurred, drifting acrylic background. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml |
| UI | Music visualizer (Lively) | Lively Wallpaper visualizers for audio-only playback. Import custom visuals. Pick one from the player title bar or Settings (v0.13). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml ; https://github.com/huynhsontung/Screenbox/releases?page=3 |
| UI | Multiple instances | Setting to allow several app windows or instances (v0.12.8). Desktop only. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| UI | Media properties dialog | Opened with Ctrl+I. Shows bit rate, resolution, length, file location and more. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/Resources.resw |
| UI | Open with / Open in File Explorer | Context menu entries (v0.18, v0.22). | https://github.com/huynhsontung/Screenbox/releases |
| UI | Search | App-wide search across songs, albums, artists, videos and playlists (playlists added in v0.24). Ctrl+F. | https://github.com/huynhsontung/Screenbox/releases ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/MainPage.xaml |
| Gestures | Tap action | Configurable single tap: None, Play/Pause, Rewind, Fast forward, Volume up/down, Speed up/down, Previous/Next track, Previous/Next chapter. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Gestures | Double tap / double click | Toggles full screen. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml.cs |
| Gestures | Swipe up/down/left/right actions | Each direction maps to any of the actions above (v0.19; track and chapter actions added in v0.23). A swipe needs at least 100 px of movement. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml ; https://github.com/huynhsontung/Screenbox/releases |
| Gestures | Slide horizontally to seek | Continuous scrub with a time OSD showing the signed change. Toggle in Settings. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Gestures | Slide vertically for volume | Continuous, DPI-scaled volume change. Toggle in Settings. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Gestures | Brightness gesture | Not found. Vertical slide controls volume only. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Gestures | Press and hold for fast playback | Holding plays at 2x, or 4x if already at 2x or faster, until release. Works for touch, mouse, the Space key and the gamepad (v0.19, v0.21). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs ; https://github.com/huynhsontung/Screenbox/releases |
| Gestures | Mouse wheel / trackpad | Vertical scroll changes volume by 2 per tick (trackpad direction inverted in v0.24). Horizontal scroll seeks about 10 s per detent. The wheel over the seek bar also seeks (v0.13). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs ; https://github.com/huynhsontung/Screenbox/releases?page=3 |
| Gestures | Pinch to zoom | Not found. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Keyboard | YouTube-style hotkeys | README: "YouTube inspired hotkey layout" (K, J, L, M, F, C, <, >, comma/period frame step, number jumps). See the shortcut table below. | https://github.com/huynhsontung/Screenbox ; https://github.com/huynhsontung/Screenbox/wiki/Keyboard-shortcuts |
| Keyboard | Access keys (Alt key tips) | Full access-key map for navigation, commands, player controls and menus (e.g. Alt then NH for Home). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/KeyboardResources.resw |
| Keyboard | Configurable seek step | Rewind and fast-forward steps of 5, 10, 15, 20 or 30 s (v0.19.2). Ctrl doubles the step; Shift uses 1/5 of it. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs |
| Keyboard | System media keys / SMTC | Play, Pause, Stop, Next, Previous, FF/RW ±10 s and seek from System Media Transport Controls. Status and position are reported back to Windows. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Playback | Playback speed | Presets 0.25, 0.5, 0.75, 1, 1.25, 1.5, 1.75, 2 and 4x, plus a custom speed control (v0.23). Range 0.25–4x; keyboard steps of 0.25. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml |
| Playback | Frame stepping | , and . step one frame back or forward while paused. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs |
| Playback | Jump to percentage | Numpad 0–9 jump to 0–90%. Home and End jump to the start and end. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs |
| Playback | Repeat modes | Off / All / One (Ctrl+R). | https://github.com/huynhsontung/Screenbox/wiki/Keyboard-shortcuts |
| Playback | A-B repeat | Not found. Only the Off/All/One repeat modes exist. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/Resources.resw |
| Playback | Shuffle | Shuffle toggle (Ctrl+S), plus "Shuffle and play" on library pages. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml |
| Playback | Resume position | Saves playback position history and can always restore it (v0.15). Both are toggles. Position history can be cleared. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| Playback | Volume boost | Maximum volume of 100, 125, 150 or 200%. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/SettingsPageViewModel.cs |
| Playback | Audio timing offset (audio delay) | Slider plus +/- buttons in milliseconds, under Audio "Options" in the track picker (v0.14). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/CompositeTrackPicker.xaml |
| Playback | Equalizer | Not found. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/Resources.resw |
| Playback | Keep screen awake | Keeps the display on while playing, buffering or opening. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Playback | Background audio playback | Declares the `backgroundMediaPlayback` capability. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Package.appxmanifest |
| Playback | Sleep timer | Not found. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/Resources.resw |
| Video | Aspect ratio | Fit, Fill (crop to fill), 16:9, 4:3, 21:9, 1.85:1, 1:1, or a custom W:H value. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml |
| Video | Video track selection | Choose among multiple video tracks (v0.16). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/CompositeTrackPicker.xaml |
| Video | Video adjustments (brightness/contrast/hue/saturation) | Not found. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/Resources.resw |
| Video | Frame capture / snapshot | "Save current frame" (Shift+S). Notifies you and offers to open the folder. Custom save folder (v0.21), falling back to Pictures if access is denied (v0.24). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerControlsViewModel.cs ; https://github.com/huynhsontung/Screenbox/releases |
| Subtitles | Load external subtitle | "Add subtitle" file picker filtered to subtitle formats. You can also drag a subtitle file onto the player. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/CompositeTrackPickerViewModel.cs |
| Subtitles | Auto-load matching subtitles | Searches the video's folder for matching subtitle files and adds them automatically. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/CompositeTrackPickerViewModel.cs |
| Subtitles | Remember preferred subtitle language | Auto-selects the subtitle that matches the last chosen language (v0.14.4). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/CompositeTrackPickerViewModel.cs ; https://github.com/huynhsontung/Screenbox/releases?page=2 |
| Subtitles | Subtitle delay (timing offset) | Millisecond slider plus +/- buttons under Subtitles "Options" (step 50 ms). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/CompositeTrackPicker.xaml |
| Subtitles | Subtitle track toggle and cycle hotkeys | C toggles a single subtitle track. Ctrl+C cycles forward and Ctrl+Shift+C cycles back. The OSD shows the track name. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerControlsViewModel.cs |
| Subtitles | Subtitle styling (font/size/colour) | Not found. The only route is VLC arguments in Advanced mode. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/CompositeTrackPicker.xaml |
| Audio | Audio track selection | Pick from a list in the Audio & Captions flyout. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/CompositeTrackPicker.xaml |
| Chapters | Chapter picker | Chapter button with a selectable list (v0.20). Chapter name shown next to the time (optional, v0.16). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml ; https://github.com/huynhsontung/Screenbox/releases |
| Chapters | Chapter navigation | Previous/next chapter can be assigned to tap or swipe gestures (v0.23). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs |
| Queue | Play queue | Dedicated page (Ctrl+Q) and in-player flyout. Supports move up/down, drag reordering and drop in the middle (v0.17), plus item count and total duration (v0.24). | https://github.com/huynhsontung/Screenbox/releases |
| Queue | Enqueue all files in folder | Setting: opening one file queues its neighbouring files. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| Queue | Add to queue | Context menu "Add to queue" (v0.17). | https://github.com/huynhsontung/Screenbox/releases?page=2 |
| Playlists | Playlist management | Create, rename and delete playlists. Add the queue or current media to a playlist. Drag-reorder items. Multi-select. Thumbnail collages (v0.25). | https://github.com/huynhsontung/Screenbox/releases ; https://github.com/huynhsontung/Screenbox/releases?page=2 |
| Playlists | M3U8 import/export | v0.18.3. | https://github.com/huynhsontung/Screenbox/releases?page=2 |
| Library | Music library | Songs, Albums, Artists and Folders views. Sorting is remembered (v0.22). Genre filter (v0.24). Album art. | https://github.com/huynhsontung/Screenbox/releases ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/KeyboardResources.resw |
| Library | Video library | Folders and all-videos views. | https://github.com/huynhsontung/Screenbox/tree/main/Screenbox/Pages |
| Library | Library locations | Add or remove Music and Video library folders (desktop). On Xbox, a toggle searches removable storage. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| Library | Indexing | "Use indexer for scanning" (Windows Search indexer) checkbox, "Refresh libraries", and a link to system indexing settings. Library cached in SQLite (v0.20). | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml ; https://github.com/huynhsontung/Screenbox/releases |
| Library | Recent files / Home | Home page shows recent media (reworked in v0.25 with queue sessions and playlists), with multi-select (v0.19). "Show recent" toggle and "Clear recent". | https://github.com/huynhsontung/Screenbox/releases ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| Network | Network browsing (DLNA/UPnP media servers) | The Network page browses Windows `KnownFolders.MediaServerDevices`, the OS-provided DLNA/UPnP media server folder. Uses the `privateNetworkClientServer` capability. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/NetworkPage.xaml.cs |
| Network | SMB shares | Not found as a dedicated feature. No SMB strings or code exist. Network drives are only reachable as the OS exposes them. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/Resources.resw |
| Casting | Chromecast | "Cast to a device" (Ctrl+K). Discovers renderers via the LibVLC renderer watcher; stop casting from the same menu. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/CastControlViewModel.cs ; https://github.com/huynhsontung/Screenbox |
| Platforms | Windows versions | Windows 10 1903 (build 18362, lowered in v0.23) and Windows 11. x64, x86 and ARM64. | https://storeedgefd.dsx.mp.microsoft.com/v9.0/products/9NTSNMSVCB5L?market=US&locale=en-us&deviceFamily=Windows.Desktop |
| Platforms | Xbox support | Device families: Desktop, Xbox, Team (Surface Hub) and Holographic. On Xbox: removable storage search and gamepad navigation. | https://storeedgefd.dsx.mp.microsoft.com/v9.0/products/9NTSNMSVCB5L?market=US&locale=en-us&deviceFamily=Windows.Desktop |
| Platforms | Gamepad controls | X play/pause (hold for fast playback), Y opens the queue, Menu opens the context menu, B hides controls or goes back. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml.cs |
| Platforms | Distribution | Microsoft Store (free), or `winget install screenbox -s winget`. | https://github.com/huynhsontung/Screenbox |
| Localisation | Languages | 30 languages in the Store listing (Arabic, Belarusian, Catalan, Chinese Simplified/Traditional, Czech, Dutch, English, Finnish, French, German, Greek, Hebrew, Hungarian, Indonesian, Italian, Japanese, Korean, Malay, Polish, Portuguese BR/PT, Romanian, Russian, Sinhala, Spanish, Turkish, Ukrainian, Vietnamese, ...). Translated via Crowdin. | https://storeedgefd.dsx.mp.microsoft.com/v9.0/products/9NTSNMSVCB5L?market=US&locale=en-us&deviceFamily=Windows.Desktop ; https://github.com/huynhsontung/Screenbox |
| Localisation | In-app language override | Setting to change the display language (v0.16). Needs a relaunch. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| Localisation | RTL support | Right-to-left layout and icon mirroring fixes (v0.13–v0.14.4). | https://github.com/huynhsontung/Screenbox/releases?page=3 |
| Accessibility | Screen reader support | Automation names throughout. Repeated narrator fixes (v0.14, v0.17, v0.19, v0.21). | https://github.com/huynhsontung/Screenbox/releases ; https://github.com/huynhsontung/Screenbox/releases?page=3 |
| Accessibility | High contrast and text scaling | High-contrast and text-size improvements (v0.12.8). HC theme overrides on the player. | https://github.com/huynhsontung/Screenbox/releases?page=3 ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml |
| Accessibility | Full keyboard navigation | Keyboard navigation improvements (v0.14), access keys, and tooltips that show shortcuts. | https://github.com/huynhsontung/Screenbox/releases?page=3 ; https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/KeyboardResources.resw |
| Settings | Settings page sections | Libraries, Personalization (theme, language), General (enqueue folder, frame capture location), Player (auto resize, volume boost, rewind/FF step, on-screen controls, gestures, audio visualizer), Advanced (upscaling, multiple instances, advanced mode/VLC args), Privacy (recent, playback position), About. | https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml |
| Privacy | Telemetry / crash reporting | Sentry error collection (v0.13). Logging through Sentry provider (v0.22). File paths removed from logs (v0.24). | https://github.com/huynhsontung/Screenbox/releases ; https://github.com/huynhsontung/Screenbox/releases?page=3 |
| License | Screenbox license | GPL-3.0 (open source). | https://github.com/huynhsontung/Screenbox |

## Keyboard shortcuts

All of these come from the wiki page (last edited 6 Oct 2024). Rows marked "src" were confirmed in, or added from, the current source (PlayerPage.xaml, PlayerControls.xaml, MainPage.xaml, view models).

| Shortcut | Action | Source |
|---|---|---|
| Space | Play/pause (hold for 2x/4x fast playback when the setting is enabled) | wiki; src PlayerPage.xaml.cs |
| K / P | Play/pause | wiki; src PlayerControls.xaml |
| Media Play/Pause key | Play/pause | wiki |
| Media Stop key | Stop | wiki |
| M | Mute/unmute (src: opens the volume button/flyout) | wiki; src PlayerControls.xaml |
| Media Next / Page Down / Shift+N | Next item in queue | wiki; src (Shift+N) |
| Media Previous / Page Up / Shift+P | Restart, or go to the previous item | wiki; src (Shift+P) |
| Left / Right | Seek -/+ 5 s (configurable step, 5–30 s) | wiki; src |
| Ctrl+Left / Ctrl+Right | Seek -/+ 10 s (2x the step) | wiki; src |
| Shift+Left / Shift+Right | Seek -/+ 1 s (1/5 of the step) | wiki; src |
| J / L | Seek back / forward (step) | wiki; src |
| . / , (while paused) | Next / previous frame | wiki; src |
| > (Shift+.) / < (Shift+,) | Speed +/- 0.25x | wiki; src |
| Home / End | Jump to start / end | wiki; src |
| Up / Down | Volume +/- 5% | wiki; src |
| + / - (and numpad +/-) | Volume +/- 5% | wiki; src |
| Numpad 1–9 | Jump to 10–90% | wiki; src |
| Numpad 0 | Jump to start | wiki; src |
| 1 / 2 / 3 / 4 | Window 50% / 100% / 150% of video / fill screen | wiki; src |
| Ctrl+Plus / Ctrl+Minus | Grow / shrink window about 10% | src (v0.14.4) |
| C | Audio & captions flyout (toggles the subtitle when only one track exists) | wiki; src |
| Ctrl+C / Ctrl+Shift+C | Cycle subtitle tracks forward / back | src |
| F / F11 | Toggle full screen | wiki (F); src (F11) |
| Esc | Exit full screen or compact overlay; in normal mode, hide controls | src |
| Ctrl+M | Toggle compact overlay (PiP) | wiki; src |
| Ctrl+S | Toggle shuffle | wiki; src |
| Ctrl+R | Cycle repeat Off/All/One | wiki; src |
| Ctrl+K | Cast menu | wiki; src |
| Ctrl+I | Media properties | wiki; src |
| Ctrl+O | Open files | wiki; src |
| Shift+S | Save current frame (snapshot) | src |
| I | Minimize player to mini-player / restore | src PlayerPage.xaml |
| Ctrl+E | Toggle navigation pane | src MainPage.xaml |
| Ctrl+F | Search | src MainPage.xaml |
| Ctrl+H | Home | src MainPage.xaml |
| Ctrl+U | Music library | src MainPage.xaml |
| Ctrl+D | Video library | src MainPage.xaml |
| Ctrl+N | Network | src MainPage.xaml |
| Ctrl+Q | Play queue | src MainPage.xaml |
| Ctrl+P | Playlists | src MainPage.xaml |
| Ctrl+G | Settings | src MainPage.xaml |
| Alt + access keys | Key tips, e.g. NH/NM/NV/NN/NQ/NP/NS for navigation; player Q, P, E, X, V, M, H, R, A, Y, F, O | src KeyboardResources.resw |
| Gamepad X / Y / Menu / B | Play-pause / queue / context menu / hide controls or back | src PlayerPage.xaml.cs |

## Caveats
- The Microsoft Store web page (apps.microsoft.com) renders client-side, so the fetch returned only its title. Store facts (version, languages, device families, rating, size) come from the Store's public catalog JSON endpoint (storeedgefd) for the same product ID, 9NTSNMSVCB5L.
- The releases page shows only day and month. Years are inferred from the Store catalog date (v0.25.1, 2026-12-03) and the order of releases.
- "Not found" rows (A-B repeat, equalizer, video adjustments, brightness gesture, subtitle styling, SMB, sleep timer, pinch zoom) were checked against the en-US UI string resource file and the relevant views and view models. They are absent as built-in UI. Some could still be reached through VLC arguments in Advanced mode.

## Sources (pages actually opened)
1. https://github.com/huynhsontung/Screenbox (README)
2. https://github.com/huynhsontung/Screenbox/releases (v0.19.0–v0.25.0)
3. https://github.com/huynhsontung/Screenbox/releases?page=2 (v0.14.4–v0.18.3)
4. https://github.com/huynhsontung/Screenbox/releases?page=3 (v0.12.6–v0.14.3)
5. https://github.com/huynhsontung/Screenbox/releases/tag/v0.25.1
6. https://github.com/huynhsontung/Screenbox/wiki
7. https://github.com/huynhsontung/Screenbox/wiki/Keyboard-shortcuts
8. https://apps.microsoft.com/detail/9NTSNMSVCB5L (title only; JS-rendered)
9. https://apps.microsoft.com/detail/9ntsnmsvcb5l?hl=en-US&gl=US (title only)
10. https://storeedgefd.dsx.mp.microsoft.com/v9.0/products/9NTSNMSVCB5L?market=US&locale=en-us&deviceFamily=Windows.Desktop (Store catalog data)
11. https://github.com/huynhsontung/Screenbox/tree/main/Screenbox.Core/ViewModels
12. https://github.com/huynhsontung/Screenbox/tree/main/Screenbox.Core
13. https://github.com/huynhsontung/Screenbox/tree/main/Screenbox/Strings/en-US
14. https://github.com/huynhsontung/Screenbox/tree/main/Screenbox/Pages
15. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/SettingsPageViewModel.cs
16. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerPageViewModel.cs
17. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerControlsViewModel.cs
18. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/PlayerElementViewModel.cs
19. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/CompositeTrackPickerViewModel.cs
20. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/NetworkPageViewModel.cs
21. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox.Core/ViewModels/CastControlViewModel.cs
22. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/Resources.resw
23. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/KeyboardResources.resw
24. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Strings/en-US/STORE.md
25. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml
26. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/PlayerPage.xaml.cs
27. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/MainPage.xaml
28. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/NetworkPage.xaml.cs
29. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Pages/SettingsPage.xaml
30. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/PlayerControls.xaml
31. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Controls/CompositeTrackPicker.xaml
32. https://raw.githubusercontent.com/huynhsontung/Screenbox/main/Screenbox/Package.appxmanifest
