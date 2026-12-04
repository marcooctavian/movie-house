# Feature matrix: HandBrake + Any Video Converter Ultimate + Screenbox → Movie House

> Phase 1 deliverable. Researched 3 Dec 2026 from each product's own documentation, release notes and source code.
> The full per-product inventories, with a source URL on every row, are in [`sources/`](sources/):
> [HandBrake](sources/handbrake.md) (207 rows), [Any Video Converter Ultimate](sources/any-video-converter-ultimate.md)
> (95 rows), [Screenbox](sources/screenbox.md) (80 rows and 43 shortcuts). This file merges them into one row per feature.

**Versions studied:** HandBrake **1.11.2** (7 Jun 2026) · Any Video Converter Ultimate **9.2.6** (29 Sep 2026) ·
Screenbox **0.25.1** (3 Dec 2026).

**Columns.** **HB** = HandBrake, **AVC** = Any Video Converter Ultimate, **SB** = Screenbox: ● has it, ◐ partial or
claim only (see note), blank = absent. **Movie House** = the phase Movie House ships it in: **MVP** (Phase 2), **v1** (Phase 3),
**Later** (Phase 4), **No** = deliberately not built (reason in the note).

## MVP scope (narrowed 3 Dec 2026)

The MVP holds only what the brief's Phase 2 list and its definition of done need: the player, single-file
conversion with the 10 goals, the queue with pause and crash recovery, GPU encoding, never overwriting originals,
the size estimate and ETA, and accessibility (costly to retrofit). Format coverage stays in the MVP because FFmpeg
provides it and the fixture suite must pass. Everything else moved to v1.

The 10 MVP goals: Make it smaller · Play on my phone · Play on my TV · Share on Discord (10 MB) · Send by email
(25 MB) · Upload to the web · Archive (high-quality AV1) · Keep as is, new container · Extract the audio · Convert
audio.

## Totals

| Movie House phase | Features |
| --- | --- |
| MVP | 66 |
| v1 | 111 |
| Later | 40 |
| No | 10 |
| **Total** | **227** |

## 1. Input and sources

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Open any file FFmpeg can demux (MKV, MP4, MOV, AVI, WebM, FLV, TS/M2TS, WMV, MPEG-PS, 3GP, OGG…) | ● | ● | ● | MVP | SB uses LibVLC; Movie House uses FFmpeg for both play and convert |
| Professional source codecs (ProRes, DNxHR, CineForm, XAVC, XDCAM) | ● | ◐ |  | v1 | Comes with FFmpeg; fixture-tested |
| Image sequences as input |  |  |  | v1 | Brief requirement; none of the three exposes it |
| Audio-only input (MP3, FLAC, WAV, AAC, OGG, Opus, APE, WMA…) | ● | ● | ● | MVP | |
| Drag-and-drop files and folders onto the window | ● | ● | ● | MVP | Folders: v1 |
| Drop onto the taskbar button |  |  |  | v1 | Brief requirement |
| Open folder / batch import | ● | ● | ● | v1 | |
| Recursive folder scan, with file-type exclusions | ● |  |  | v1 | |
| Open URL / network stream for playback |  |  | ● | v1 | |
| Title selection for multi-title sources (main feature detection) | ● | ● |  | v1 | With DVD/Blu-ray |
| Encode a range: chapters, seconds or frames | ● | ● |  | v1 | Movie House exposes this as *Trim* |
| Hardware decoding (NVDEC, QSV, AMF/D3D11VA) | ● |  | ● | MVP | Used for both playback and conversion |

## 2. DVD and Blu-ray

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| DVD, encrypted or not: disc, VIDEO_TS folder, ISO | ● | ◐ |  | v1 | AVC documents disc only; encrypted through libdvdcss (D-017) |
| Unencrypted Blu-ray: disc, BDMV folder, ISO | ● |  |  | v1 | libbluray |
| Angle selection | ● |  |  | v1 | |
| Skip duplicate titles / filter short titles | ● | ● |  | v1 | |
| Audio CD import |  | ● |  | Later | |
| Copy-protection or region-code removal |  | ◐ |  | v1 | AVC's DVD page claims "break DVD region codes". Movie House reads CSS-encrypted DVDs (DVD only) through libdvdcss (D-017); no Blu-ray decryption |
| Burn to DVD with menu templates (authoring) |  | ● |  | Later | Brief: Phase 4 |

## 3. Output containers

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| MP4 (with fast start) | ● | ● |  | MVP | Fast start always on |
| MKV | ● | ● |  | MVP | |
| WebM | ● | ● |  | MVP | |
| MOV | ● | ● |  | MVP | |
| AVI, TS/M2TS, MPEG, WMV/ASF, OGV, FLV |  | ● |  | v1 | Brief lists AVI and TS; others are cheap with FFmpeg |
| Audio-only containers (M4A, MP3, FLAC, WAV, OGG, Opus, M4R) |  | ● |  | MVP | |
| Remux without re-encoding ("fast conversion", stream copy) |  | ● |  | MVP | Goal *Keep as is, new container* |
| Preserve file timestamps |  | ● |  | v1 | |

## 4. Video encoders

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| H.264 software (x264) | ● | ● |  | MVP | Needs a GPL build (D-004) |
| H.265/HEVC software (x265, 8/10/12-bit) | ● | ● |  | MVP | Needs a GPL build (D-004) |
| AV1 software (SVT-AV1) | ● | ● |  | MVP | |
| VP9 (and VP8) | ● |  |  | v1 | VP8: v1 |
| ProRes | ● |  |  | v1 | *Edit-friendly* goal |
| DNxHR | ● |  |  | v1 | |
| MPEG-2 / MPEG-4 Part 2 | ● | ● |  | v1 | MPEG-2 is in the brief |
| FFV1 lossless | ● |  |  | v1 | *Archive* goal option |
| Theora | ● |  |  | No | Deprecated |
| GIF and animated WebP output |  | ● |  | v1 | Brief |

## 5. Hardware encoding

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| NVIDIA NVENC: H.264, HEVC, AV1 | ● | ◐ |  | MVP | AVC claims "GPU acceleration" without naming vendors |
| Intel Quick Sync: H.264, HEVC, AV1 | ● | ◐ |  | MVP | |
| AMD AMF/VCN: H.264, HEVC, AV1 | ● | ◐ |  | MVP | |
| Automatic detection, used by default | ◐ | ◐ |  | MVP | HB greys out unavailable presets; Movie House test-encodes and picks for you |
| Plain-words fallback to software when hardware fails |  |  |  | MVP | Movie House-specific (trust) |
| Hardware encoder multi-pass / advanced options | ● |  |  | v1 | In Advanced |
| Media Foundation encoders (Windows on ARM) | ● |  |  | Later | ARM64 build |
| Parallel encodes | ● | ◐ |  | v1 | AVC: parallel downloads only |

## 6. Quality and rate control

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Constant quality (RF / CRF / CQ) | ● | ● |  | MVP | Shown as the 5-step Size ↔ Quality control |
| Average bitrate | ● | ● |  | v1 | Advanced |
| Target file size | ◐ | ● |  | MVP | HB via bitrate; Movie House computes it (*Share on Discord*) |
| Multi-pass, turbo first pass | ● | ● |  | v1 | |
| Encoder speed presets, tunes, profiles, levels | ● |  |  | v1 | Advanced |
| Custom encoder option string | ● |  |  | v1 | Advanced |
| Bit depth 8/10/12 | ● |  |  | v1 | Auto (10-bit for HDR) |
| Frame rate: same as source, constant, peak | ● | ● |  | v1 | |
| Compress by percentage or target size, with strategy (keep FPS / resolution) |  | ● |  | v1 | *Make it smaller* |

## 7. HDR and colour

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| HDR10 static metadata passthrough | ● |  |  | v1 | |
| HDR10+ and Dolby Vision passthrough | ● |  |  | v1 | |
| HDR → SDR tone mapping on convert | ● | ◐ |  | MVP | *Play on my phone*, *Discord* |
| HDR tone mapping on playback |  |  | ◐ | MVP | libmpv/libplacebo; SB relies on LibVLC defaults |
| Colour space / matrix / range override | ● | ● |  | v1 | |

## 8. Filters and picture

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Automatic black-bar crop | ● |  |  | v1 | |
| Custom crop | ● | ● |  | v1 | |
| Scale / resolution limit / no upscaling | ● | ● |  | MVP | |
| Anamorphic modes, modulus | ● |  |  | v1 | |
| Aspect ratio change with letterbox, stretch or crop |  | ● |  | v1 | |
| Pad (add borders) | ● |  |  | v1 | |
| Rotate and flip | ● | ● |  | v1 | |
| Detelecine | ● | ● |  | v1 | |
| Interlace detection + deinterlace (yadif, bwdif, decomb) | ● | ● |  | v1 | Automatic, only when needed |
| Denoise (NLMeans, HQDN3D) | ● | ● |  | v1 | |
| Sharpen, deblock, chroma smooth | ● | ● |  | v1 | |
| Grayscale | ● |  |  | v1 | |
| Speed change |  | ● |  | v1 | |
| Simple visual effects / adjust |  | ◐ |  | Later | Undocumented in AVC |
| Video stabiliser |  | ◐ |  | Later | FFmpeg `vidstab` |

## 9. Audio when converting

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Encoders: AAC, MP3, Opus, Vorbis | ● | ● |  | MVP | FFmpeg's own AAC (no `libfdk_aac`, non-free) |
| Encoders: FLAC, ALAC, WAV/PCM | ● | ● |  | MVP | |
| Encoders: AC3, E-AC3 | ● |  |  | v1 | |
| TrueHD encoding | ● |  |  | Later | |
| Auto passthrough when compatible, with fallback encoder | ● | ● |  | MVP | |
| Track selection rules by language | ● |  |  | v1 | MVP: keep all or first |
| Keep, remove or add external audio tracks |  | ● |  | v1 | |
| Mixdown (mono, stereo, 5.1, Pro Logic II) | ● | ● |  | MVP | Automatic per goal |
| Sample rate, bitrate, VBR quality | ● | ● |  | v1 | Advanced |
| Gain, dynamic range compression, normalise | ● | ◐ |  | v1 | |
| Keep track names | ● |  |  | MVP | |

## 10. Subtitles when converting

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Keep subtitle tracks (soft): SRT, ASS, PGS, VobSub, CC | ● | ● |  | MVP | Per container limits handled automatically |
| Burn in one track (keeps ASS styling) | ● | ● |  | v1 | |
| Import external SRT / ASS | ● | ● |  | v1 | |
| Foreign-audio / forced subtitle search | ● |  |  | v1 | |
| Burn-in styling (font, size, colour, outline, background) |  | ● |  | v1 | |
| Export subtitle track to a file |  | ● |  | v1 | |
| Default and forced flags | ● |  |  | v1 | |

## 11. Chapters and metadata

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Keep chapter markers | ● |  |  | MVP | |
| Rename chapters; import/export CSV | ● |  |  | v1 | |
| Keep metadata (title, dates, cover art, location) | ● |  |  | MVP | |
| Edit metadata tags |  |  |  | Later | None of the three has it |

## 12. Presets and goals

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| One-click goals in plain words (*smaller, phone, TV, Discord, audio, GIF*) |  | ◐ |  | MVP | AVC has per-tool screens; Movie House's goals are its own design. *Make a GIF* arrives in v1 |
| Device presets (Apple, Android, TV, consoles, Chromecast, Roku…) | ● | ● |  | MVP | Inside the *phone* and *TV* goals; no separate device list at MVP |
| Social/web presets (Discord 10 MB, YouTube upload) | ● | ◐ |  | MVP | |
| Professional presets (ProRes, DNxHR, FFV1 preservation) | ● |  |  | v1 | *Edit-friendly*, *Archive* goals |
| Save custom presets; favourites | ● | ● |  | v1 | Favourites pinned on Home |
| Set a default preset | ● |  |  | v1 | Movie House remembers the last goal per file type |
| Import/export presets (JSON) | ● |  |  | v1 | Movie House's own schema; HB files never copied |
| Remember last settings | ◐ | ● |  | MVP | |

## 13. Queue and jobs

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Queue with progress per job | ● | ● |  | MVP | |
| Pause / resume | ● |  |  | MVP | Instant freeze plus chunk-level durability (D-005) |
| Cancel; re-queue | ● |  |  | MVP | |
| Reorder (move up, top, bottom) | ● |  |  | v1 | |
| Crash isolation (UI survives an encoder crash) | ● |  |  | MVP | Separate process |
| Queue recovery after a crash or restart | ● |  |  | MVP | SQLite; resumes from last chunk |
| When done: notify, sleep, shut down, custom command | ● | ◐ |  | MVP | Notify in MVP; others v1 |
| Post-encode hook ("Send file to") | ● |  |  | Later | |
| Start later (scheduled) | ● |  |  | Later | |
| Pause on battery or low disk space | ● |  |  | v1 | |
| Queue import/export | ● |  |  | Later | |
| Queue statistics (speed) | ● |  |  | v1 | Speed shown on the job card |
| History of finished jobs | ◐ | ● |  | MVP | Recent list on Home |
| Auto-open output folder | ◐ | ● |  | MVP | *Show in folder* on the Done card instead |
| Output naming with placeholders; batch rename patterns | ● | ◐ |  | v1 | |
| Output next to the source; never overwrite | ◐ |  |  | MVP | Movie House rule D-006 |

## 14. Preview, trust and compare

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Still previews of the output | ● |  |  | v1 | |
| Live preview: encode a short clip with current settings | ● | ◐ |  | v1 | 10-second preview |
| Size estimate before encoding |  |  |  | MVP | Movie House-specific; from sample encodes |
| Honest ETA |  |  |  | MVP | Movie House-specific |
| Side-by-side quality compare |  |  |  | v1 | Brief |
| Play while converting (*Watch so far*) |  |  |  | v1 | Brief |
| Activity log; per-job log | ● |  |  | MVP | *Details* on the job card |
| Show / copy the FFmpeg command |  |  |  | v1 | Movie House-specific |

## 15. Editing tools

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Trim (timeline, split, markers, waveform) | ◐ | ● |  | v1 | HB: range only |
| Lossless (keyframe) trim | | ● |  | v1 | |
| Smart split by scene detection |  | ● |  | Later | |
| Merge clips (reorder, normalise) |  | ● |  | v1 | |
| Merge transitions |  | ● |  | Later | |
| Watermark: text or image |  | ● |  | v1 | |
| Audio merger |  | ● |  | Later | |
| Extract audio from video |  | ● |  | MVP | *Extract the audio* goal |
| Audio converter (incl. ringtone M4R) |  | ● |  | MVP | *Convert audio* goal |
| GIF maker (resize, speed, loop) |  | ● |  | v1 | |

## 16. Downloader

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Download from sites where the terms allow it |  | ● |  | Later | Brief: only permitted sources; AVC claims "1000+ sites" |
| Playlist download, quality choice, subtitles |  | ● |  | Later | Same limit |
| Channel monitoring / auto-download |  | ● |  | No | Mass downloading is out of scope for a permitted-sources downloader |
| Sign-in to download private or members-only content |  | ● |  | No | Conflicts with the permitted-sources rule |
| "Safe mode" throttling to avoid IP restrictions |  | ● |  | No | Exists to evade site limits |
| Built-in browser and video search |  | ● |  | No | Not needed for a file tool |

## 17. Screen recording

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Record full screen, window or region |  | ● |  | Later | Brief: Phase 4 |
| Game capture (DirectX/OpenGL) |  | ◐ |  | Later | |
| Auto-stop timer; social aspect presets |  | ● |  | Later | |
| Webcam recording |  | ◐ |  | Later | Unverified in AVC |

## 18. Local AI tools

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| AI upscaling / enhancement (local model) |  | ● |  | Later | Real-ESRGAN (brief) |
| AI denoise |  | ● |  | Later | |
| Speech to text → subtitles (SRT, VTT, TXT) |  | ● |  | Later | Whisper (brief) |
| Vocal / instrumental separation |  | ● |  | Later | Stem separation (brief) |
| AI video and image generation (cloud credits) |  | ● |  | No | Cloud, credit-based; outside a local media tool |
| Downloadable model library |  | ● |  | Later | Models downloaded on first use |

## 19. Player: playback

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Plays within 1 s of opening |  |  | ◐ | MVP | Brief requirement |
| Play / pause, seek, volume | ◐ | ◐ | ● | MVP | HB/AVC only have preview players |
| Playback speed 0.25–4× and custom | | | ● | v1 | |
| Frame step forward/back | | | ● | v1 | |
| Jump to percentage (0–9), start, end | | | ● | v1 | |
| Resume position per file | | | ● | MVP | |
| Volume boost to 200 % | | | ● | v1 | |
| Repeat (off / all / one), shuffle | | | ● | v1 | |
| A-B repeat | | | | Later | Missing in all three |
| Press-and-hold for 2× speed | | | ● | v1 | |
| Audio delay (ms) | | | ● | v1 | |
| Keep screen awake while playing | | | ● | MVP | |
| Background audio playback | | | ● | v1 | |
| Aspect ratio override (fit, fill, presets, custom) | | | ● | v1 | |
| Video upscaling method (bilinear, super resolution) | | | ● | Later | libmpv scalers |
| Equalizer, video adjustments (brightness, contrast) | | | | Later | Missing in all three |
| Sleep timer | | | | Later | |
| Media properties dialog | | | ● | v1 | Shown on the file card |

## 20. Player: tracks, subtitles, chapters

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Audio track selection | | | ● | MVP | |
| Video track selection | | | ● | v1 | |
| Subtitles: SRT, ASS (full styling), PGS, VobSub | | | ● | MVP | libmpv renders ASS exactly |
| Load external subtitles (picker or drop) | | | ● | v1 | |
| Auto-load matching subtitles from the folder | | | ● | v1 | |
| Remember preferred subtitle language | | | ● | v1 | |
| Subtitle delay | | | ● | v1 | |
| Subtitle style override (size, background) | | | | v1 | Accessibility |
| Chapter list and navigation | | | ● | v1 | Chapter ticks on the seek bar |

## 21. Player: window, gestures, keys

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Full screen (F, F11, double-click; Esc exits) | | | ● | MVP | |
| Picture-in-picture (always-on-top compact window) | | | ● | v1 | Brief |
| Mini-player while browsing | | | ● | Later | |
| Window size presets (50 %, 100 %, 150 %, fill) | | | ● | v1 | |
| Controls auto-hide (1–5 s), cursor hides | | | ● | MVP | |
| On-screen display for volume, speed, seek, tracks | | | ● | v1 | |
| Elapsed / remaining time toggle | | | ● | v1 | |
| YouTube-style keys (K, J, L, M, F, C, <, >, ,/.) | | | ● | MVP | |
| Configurable seek step; Ctrl/Shift modifiers | | | ● | v1 | |
| System media keys and Windows media controls (SMTC) | | | ● | v1 | |
| Touch and mouse gestures (swipe to seek or change volume, configurable taps) | | | ● | v1 | |
| Mouse wheel volume and seek | | | ● | v1 | |
| Frame capture to a chosen folder | | | ● | v1 | Brief |
| Gamepad control | | | ● | Later | |
| Music visualiser | | | ● | Later | |
| Audio-only "now playing" view with album art | | | ● | v1 | |

## 22. Library, playlists, network, casting

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Recent files on Home | | ● | ● | MVP | |
| Play queue (reorder, drag) | | | ● | v1 | |
| Playlists, M3U8 import/export | | | ● | Later | |
| Enqueue the rest of the folder | | | ● | v1 | |
| Music and video library with indexing | | | ● | No | Movie House is a player-converter, not a library manager |
| App-wide search | | | ● | Later | Search recent and history only |
| DLNA / UPnP media servers | | | ● | Later | Brief: network browsing |
| SMB network shares | | | | Later | Brief: network shares |
| Chromecast casting | | | ● | Later | Brief |

## 23. App, platform, accessibility

| Feature | HB | AVC | SB | Movie House | Note |
| --- | --- | --- | --- | --- | --- |
| Fluent design, Mica | | | ● | MVP | |
| Light / dark / system theme | ● | ● | ● | MVP | |
| Accent colour from the video thumbnail | | | | v1 | Brief |
| Screen reader support | ◐ | | ● | MVP | |
| High contrast; text scaling to 200 % | | | ● | MVP | |
| Full keyboard navigation, access keys | | | ● | MVP | |
| Localised UI; right-to-left layouts | ● | ● | ● | v1 | English at MVP; resource files from day one |
| Explorer right-click "Convert with Movie House" | | | ◐ | v1 | SB has "Open with" only |
| File-type associations | | | ● | v1 | |
| Single instance / multiple instances setting | | | ● | MVP | Single instance |
| Native notifications on completion | ● | | ● | MVP | |
| Taskbar progress and jump lists | | | | v1 | |
| Auto-update check | ● | | ● | v1 | Opt-in |
| Portable mode | ● | | | v1 | Portable zip (D-007) |
| Command-line interface | ● | | | Later | `moviehouse convert --goal smaller file.mkv` |
| JSON progress output for scripts | ● | | | Later | |
| Watch folders | | | | Later | None of the three has it |
| Windows on ARM64 build | ◐ | | ● | Later | |
| Xbox | | | ● | No | WinUI 3 does not run on Xbox |
| macOS / Linux front end | ● | ◐ | | No | Not planned; Core is kept portable so it stays possible |
| Telemetry | | | ● | No | Movie House collects nothing (D-009) |

## What Movie House takes from each

- **HandBrake:** encoding depth (rate control, filters, HDR metadata, track rules), crash-isolated queue, live preview.
  Movie House hides all of it one click deep.
- **Any Video Converter Ultimate:** task-first tools (compress, trim, merge, GIF, extract audio), target-size compression,
  remuxing, the later-phase AI and recording ideas. Movie House leaves out the downloader's evasion features and cloud AI credits.
- **Screenbox:** the player: Fluent look, YouTube-style keys, gestures, PiP, frame capture, resume, accessibility.
- **Movie House's own additions:** size estimate before encoding, honest ETA, never-overwrite rule, the FFmpeg command shown,
  side-by-side compare, play while converting, accent from the thumbnail, taskbar drop.
