# HandBrake feature inventory

**Version this is based on:** HandBrake **1.11.2**, the current stable release (tagged 7 Jun 2026; 1.11.0 was 8 Mar 2026 and 1.11.1 was 22 Mar 2026). No 1.12.0 tag exists as of 3 Dec 2026.
**Docs used:** the versioned docs at `handbrake.fr/docs/en/1.11.0/` state that they cover "HandBrake 1.11.0 through 1.11.2". I also read some `en/latest/` pages, which are nightly docs. Many docs pages are marked *draft*.

**Caveats for the matrix:**
1. Some docs pages lag the 1.11 code. The *Containers* page omits MOV. The *Official presets* page omits the ProRes, DNxHR, Preservation, Social 10 MB and AV1 VCN presets. In those cases I used the 1.11.2 source tree on GitHub instead (`libhb/common.c`, `test/test.c`, `preset/preset_builtin.json`).
2. The docs CLI reference (both en/1.11.0 and en/latest) was generated from a newer Windows build. It lists Deband, BM3D, the audio compressor and gate filters, and VAAPI encoders. None of these are in the 1.11.2 `test.c`/`common.c`, and NEWS lists those filters under the unreleased 1.12.0 section. They are marked **[1.12 dev, not in stable]** below.

Platform key: **All** = Windows, macOS and Linux GUIs plus the CLI. **Win**, **Mac**, **Linux** = that GUI only. **CLI** = HandBrakeCLI.

| Area | Feature | Detail | Source URL |
|---|---|---|---|
| Platforms | Desktop GUIs | Native GUIs for Windows (.NET), macOS (Universal Binary for Intel and Apple Silicon since 1.4.0) and Linux (GTK 4, Flatpak). FreeBSD is supported via source builds. | https://handbrake.fr/docs/en/latest/technical/system-requirements.html |
| Platforms | Windows requirements | Needs the .NET Desktop Runtime 10.0.x (from 1.11.0). Windows 11 is supported. Windows 10 1909+ is deprecated. x86-64, plus ARM64 builds. | https://handbrake.fr/docs/en/latest/technical/system-requirements.html ; https://github.com/HandBrake/HandBrake/releases |
| Platforms | macOS requirements | Supported on macOS 14 Sonoma through 26 Tahoe. macOS 10.13–13 are deprecated. | https://handbrake.fr/docs/en/latest/technical/system-requirements.html |
| Platforms | Linux requirements | Ubuntu 22.04/24.04 and Fedora 42/43 are supported (Flatpak and source). Flatpak is the portable route. | https://handbrake.fr/docs/en/latest/technical/system-requirements.html |
| Platforms | Hardware guidance | Recommends a recent x86-64 CPU (Intel 9th gen+ or AMD Ryzen) or Apple M1+. 16 GB RAM for up to 1080p, 32 GB for 4K. | https://handbrake.fr/docs/en/latest/technical/system-requirements.html |
| Platforms | License | Open source. GPL v2, with some parts BSD 3-Clause. | https://handbrake.fr/features.php ; https://github.com/HandBrake/HandBrake |
| Input | Media files | Opens most files FFmpeg (libavformat/libavcodec) can read: MP4/M4V, MOV, MKV, AVI, WMV, FLV, WebM, MPG, TS/MTS/M2TS, MXF, VOB, EVO. | https://handbrake.fr/docs/en/latest/technical/source-formats.html |
| Input | Professional source codecs | Reads ProRes, DNxHD/DNxHR, CineForm, XAVC and XDCAM. | https://handbrake.fr/docs/en/latest/technical/source-formats.html |
| Input | DVD (unencrypted) | Opens discs, VIDEO_TS folders and ISO images. Uses libdvdnav, which the CLI can disable with `--no-dvdnav`. | https://handbrake.fr/docs/en/latest/technical/source-formats.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Input | Blu-ray (unencrypted) | Opens discs, BDMV folders and ISO images via libbluray. | https://handbrake.fr/docs/en/latest/technical/source-formats.html |
| Input | Keep duplicate Blu-ray titles | Preference (since 1.9.0); CLI `--keep-duplicate-titles`. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | No copy protection or DRM removal | HandBrake "does not defeat or circumvent copy protection of any kind" and does not open DRM-protected files. | https://handbrake.fr/docs/en/latest/technical/source-formats.html |
| Input | AVCHD / HD-DVD | Playlists are not fully supported. Individual stream files may work. | https://handbrake.fr/docs/en/latest/technical/source-formats.html |
| Input | Disc images | ISO opens directly. BIN/CUE, MDF/MDS and Toast images must be mounted by the OS first. | https://handbrake.fr/docs/en/latest/technical/source-formats.html |
| Input | Folder / batch scan | Opening a folder of single-title files scans it as one multi-title source, and the titles can be queued together. Subfolders are ignored unless recursive scan is on. | https://handbrake.fr/docs/en/latest/advanced/queue.html |
| Input | Recursive folder scan | Recursive folder scanning in the Open Source dialog and with drag-and-drop. Win and Mac since 1.7, Linux since 1.8. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | Multi-file select and drag-and-drop | Select several files in Open Source. Drag-and-drop of files and folders onto the main window (Win, Mac, Linux). | https://handbrake.fr/docs/en/latest/workflow/open-video-source.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | Batch file-extension exclusion | Batch/folder mode skips image, subtitle and text extensions by default. The list is editable in Preferences > Advanced (Win, Mac). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | Title selection | Title dropdown for multi-title sources. CLI `-t` (0 scans all titles) and `--main-feature` auto-detection. | https://handbrake.fr/docs/en/latest/workflow/open-video-source.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Input | Scan duration limits | Minimum and maximum title duration for scanning (`--min-duration`, default 10 s; `--max-duration`, since 1.9.0). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | Range: chapters | Encode a chapter range, e.g. `1-3`. | https://handbrake.fr/docs/en/latest/advanced/point-to-point.html |
| Input | Range: seconds | Encode by a start and end time in seconds. | https://handbrake.fr/docs/en/latest/advanced/point-to-point.html |
| Input | Range: frames | Encode by frame numbers. Exact frame accuracy is not guaranteed. The CLI also accepts PTS (`--start-at`/`--stop-at`). | https://handbrake.fr/docs/en/latest/advanced/point-to-point.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Input | Default range mode preference | Preference for the default range mode when a title opens (Win since 1.10.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | Angle selection | Choose one angle on multi-angle DVD/Blu-ray. Multi-angle output is not supported. | https://handbrake.fr/docs/en/1.11.0/technical/video-angles.html |
| Input | Hardware decoding | NVDEC, QSV (including a VVC decoder since 1.9.0) and AMD (`amfdec`) on the CLI via `--enable-hw-decoding`. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | VideoToolbox hardware decoding (Mac) | macOS 13+: H.264, HEVC, ProRes, VP9 and AV1 (AV1 since 1.10.0). Turned on in Preferences > Advanced, either always or only alongside hardware encoders. | https://handbrake.fr/docs/en/latest/technical/video-videotoolbox.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Input | DirectX decoding on Windows ARM | DirectX decoding with the Media Foundation encoder on ARM devices (1.9.0; AV1 decoding added in 1.10.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Output | MP4 container | `av_mp4`. Holds H.264, H.265, MPEG-4, MPEG-2, VP9, AV1 and FFV1 (FFV1 from 1.11.0). Audio: AAC, MP3, AC3, E-AC3, TrueHD, Opus, FLAC, ALAC and others. Has chapters and VFR. | https://handbrake.fr/docs/en/latest/technical/containers.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Output | MKV container | `av_mkv`. Takes every codec, including VP8, Theora, FFV1, DNxHR and ProRes. Soft bitmap and text subtitles, chapters. | https://handbrake.fr/docs/en/latest/technical/containers.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Output | WebM container | `av_webm`. Video: VP8, VP9, AV1. Audio: Vorbis, Opus. Burned-in subtitles only. | https://handbrake.fr/docs/en/latest/technical/containers.html |
| Output | MOV container (new in 1.11.0) | `av_mov`. Used by the ProRes and DNxHR Production presets. Also accepts H.264, H.265, MPEG-4 and MPEG-2. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Output | MP4 Web Optimized (fast start) | Moves the moov atom to the front after encoding, which adds time (`-O`). | https://handbrake.fr/docs/en/1.11.0/technical/performance.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Output | iPod 5G atom | Legacy compatibility atom for MP4 (`-I`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Output | Align A/V start | Pads streams with silence or black frames so they start together (`--align-av`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Output | Inline parameter sets | Writes SPS/PPS before each IDR frame, for adaptive streaming (`--inline-parameter-sets`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Output | Automatic .m4v extension | Switches MP4 output to .m4v when using AC3 passthru, SRT subtitles or chapters. Can be turned off in Preferences. | https://handbrake.fr/docs/en/latest/technical/containers.html |
| Video encoder (SW) | x264 (H.264) | `x264` (8-bit) and `x264_10bit`. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (SW) | x265 (H.265/HEVC) | `x265` (8-bit), `x265_10bit`, `x265_12bit`, `x265_16bit`. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (SW) | SVT-AV1 | `svt_av1` and `svt_av1_10bit` (SVT-AV1 4.1.0 in 1.11.2). Multi-pass ABR supported since 1.7.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c ; https://github.com/HandBrake/HandBrake/releases |
| Video encoder (SW) | VP8 (libvpx) | `VP8`, in MKV or WebM. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (SW) | VP9 (libvpx) | `VP9` and `VP9_10bit`. Lossless VP9 since 1.9.0. Multi-pass CQ and tunes since 1.8.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Video encoder (SW) | MPEG-4 (libavcodec) | `mpeg4`. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (SW) | MPEG-2 (libavcodec) | `mpeg2`. Profile and level selection added in 1.11.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Video encoder (SW) | FFV1 (lossless archival) | `ffv1`, in MKV or MP4. Higher than 8-bit supported. Added in 1.8.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c ; https://handbrake.fr/docs/en/latest/technical/video-bit-depth.html |
| Video encoder (SW) | DNxHR (new in 1.11.0) | `dnxhr` and `dnxhr_10bit` (libavcodec), in MOV or MKV. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (SW) | ProRes (new in 1.11.0) | `ff_prores` (libavcodec, all platforms), in MOV or MKV. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (SW) | Theora | `theora`, MKV only. Considered deprecated. | https://handbrake.fr/docs/en/latest/technical/video-codecs.html |
| Video encoder (HW) | NVIDIA NVENC codecs | H.264 (`nvenc_h264`), H.265 (`nvenc_h265`, `nvenc_h265_10bit`), AV1 (`nvenc_av1`, `nvenc_av1_10bit`). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (HW) | NVENC requirements | RTX Turing (2060+), Ampere, Ada and newer. Driver 610.0 or later. Windows 10+, limited Linux. Enable in Preferences > Video on Windows. | https://handbrake.fr/docs/en/latest/technical/video-nvenc.html |
| Video encoder (HW) | NVDEC decoding | Supported. Falls back to software decoding when any video filter (including crop/scale) is enabled. | https://handbrake.fr/docs/en/latest/technical/video-nvenc.html |
| Video encoder (HW) | Intel QSV codecs | H.264 (`qsv_h264`), H.265 (`qsv_h265`, `qsv_h265_10bit`), AV1 (`qsv_av1`, `qsv_av1_10bit`). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (HW) | QSV AV1 screen content coding | Optional screen content coding on the Lunar Lake QSV AV1 encoder (1.9.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Video encoder (HW) | QSV requirements | 9th-gen Core (Coffee Lake) or later, with HD, Iris Xe or Arc graphics. Windows driver 31.0.x+. Runs on Linux (lowpower path, HuC firmware) and FreeBSD. A Flatpak plugin is available. | https://handbrake.fr/docs/en/latest/technical/video-qsv.html |
| Video encoder (HW) | QSV CLI controls | `--qsv-adapter`, `--qsv-async-depth`, `--qsv-implementation` and `--qsv-preset`. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/test/test.c |
| Video encoder (HW) | QSV HyperEncode removed | Intel HyperEncode (multi-adapter) support was removed in 1.11.0 on Windows. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Video encoder (HW) | AMD VCN/AMF codecs | H.264 (`vce_h264`), H.265 (`vce_h265`, `vce_h265_10bit`), AV1 (`vce_av1`; `vce_av1_10bit` new in 1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (HW) | VCN requirements | RX 6000, 7000 and 9000 series. Windows 10+, limited support on Ubuntu 22.04+ (amf-amdgpu-pro). AV1 on Navi 3.x needs dimensions divisible by 64. Docs say no VCN hardware decoding; the CLI lists `amfdec`. | https://handbrake.fr/docs/en/latest/technical/video-vcn.html |
| Video encoder (HW) | Apple VideoToolbox codecs | H.264 (`vt_h264`), H.265 (`vt_h265`, `vt_h265_10bit`), ProRes (`vt_prores`, new in 1.11.0). macOS only. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c ; https://handbrake.fr/docs/en/latest/technical/video-videotoolbox.html |
| Video encoder (HW) | VideoToolbox advanced options | gpu-registryid, keyint, bframes, vbv-bufsize/maxrate, qpmin/qpmax, ref, max-frame-delay, look-ahead and disable-spatial-adaptive-qp. H.264 only: cabac and slice-max-size. | https://handbrake.fr/docs/en/latest/technical/video-videotoolbox.html |
| Video encoder (HW) | GPU (Metal) filters on Mac | With hardware decode plus encode, these filters run on the GPU: Framerate Shaper, Rotate, Crop/Scale, Pad, Comb Detect, Yadif, Bwdif, Chroma Smooth, Unsharp, Lapsharp, Grayscale, Render Sub. | https://handbrake.fr/docs/en/latest/technical/video-videotoolbox.html |
| Video encoder (HW) | Media Foundation (Windows on ARM) | `mf_h264`, `mf_h265`, `mf_av1` (AV1 since 1.9.0). Qualcomm ARM devices only; hidden on x86. | https://handbrake.fr/docs/en/latest/technical/video-mediafoundation.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Video encoder (HW) | Hardware CPU load | Software decoding (when not hardware), filters, audio and muxing stay on the CPU, so high CPU use is normal. | https://handbrake.fr/docs/en/latest/technical/video-nvenc.html |
| Video quality | Constant Quality (RF) | Quality slider. x264 RF runs 0–51, where 0 is lossless. Suggested RF 20±1 for SD and 22±1 for HD. Each encoder has its own scale and default. | https://handbrake.fr/docs/en/latest/technical/video-cq-vs-abr.html |
| Video quality | Average bitrate (ABR) | Target kbit/s (`-b`). Recommended only when a target file size is needed. | https://handbrake.fr/docs/en/latest/technical/video-cq-vs-abr.html |
| Video quality | Multi-pass | Called 2-pass before 1.7.0. Recommended with ABR. | https://handbrake.fr/docs/en/latest/technical/video-cq-vs-abr.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Video quality | Turbo first pass | Faster first pass for x264/x265 (`-T`). | https://handbrake.fr/docs/en/latest/technical/video-cq-vs-abr.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Video quality | Hardware single-pass limits | VCE and NVENC are 1-pass only. NVENC multi-pass is an advanced option (since 1.7.0). | https://handbrake.fr/docs/en/1.11.0/technical/performance.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Video quality | Encoder presets | Speed/efficiency presets per encoder (for example x264 "medium"). Listed by `--encoder-preset-list`. | https://handbrake.fr/docs/en/latest/technical/video-presets-tunes.html |
| Video quality | Encoder tunes | Content tunes per encoder (for example x264/x265 Animation and Grain; VP9 tunes since 1.8.0). Listed by `--encoder-tune-list`. | https://handbrake.fr/docs/en/latest/technical/video-presets-tunes.html |
| Video quality | Profiles | Codec profile constrains which encoder settings are allowed. Listed by `--encoder-profile-list`. | https://handbrake.fr/docs/en/latest/technical/video-profiles-levels.html |
| Video quality | Levels | Codec level, Auto by default (recommended). Listed by `--encoder-level-list`. | https://handbrake.fr/docs/en/latest/technical/video-profiles-levels.html |
| Video quality | Advanced encoder options string | `key=value:key=value` field in the Video tab, or `-x/--encopts` on the CLI. | https://handbrake.fr/docs/en/latest/technical/video-presets-tunes.html |
| Video quality | Bit depth (10/12-bit) | Higher than 8-bit from x264, x265, QSV, NVENC, VideoToolbox, SVT-AV1, VP9 and FFV1 (plus VCN 10-bit and DNxHR 10-bit). | https://handbrake.fr/docs/en/latest/technical/video-bit-depth.html |
| Video quality | Framerate: same as source, VFR | Keeps the source timing; no conversion. | https://handbrake.fr/docs/en/latest/technical/frame-rates.html |
| Video quality | Framerate: constant (CFR) | Same as source or a fixed rate, conformed to a constant rate. | https://handbrake.fr/docs/en/latest/technical/frame-rates.html |
| Video quality | Framerate: peak (PFR) | Uses the chosen rate as a ceiling. Built-in presets use PFR. | https://handbrake.fr/docs/en/latest/technical/frame-rates.html |
| Video quality | Framerate values | 5, 10, 12, 15, 20, 23.976, 24, 25, 29.97, 30, 48, 50, 59.94, 60, 72, 75, 90, 100, 120, or a custom value from 1 to 1000. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| HDR | HDR10 static metadata | Mastering display and content light metadata are passed through automatically on 10-bit encoders. On NVENC and VCN the metadata goes into the container only. | https://handbrake.fr/docs/en/latest/technical/hdr.html |
| HDR | HDR10+ passthru | Supported with x265 10-bit, SVT-AV1 and VideoToolbox HEVC 10-bit. | https://handbrake.fr/docs/en/latest/technical/hdr.html |
| HDR | Dolby Vision passthru | Supported with x265 10-bit, SVT-AV1 and VT HEVC 10-bit. Profiles 5.0, 7.6 (base layer only, converted to 8.1), 8.1 and 8.4. | https://handbrake.fr/docs/en/latest/technical/hdr.html |
| HDR | Disable dynamic metadata (CLI) | `--hdr-dynamic-metadata` (hdr10plus, dolbyvision, all) and `--no-hdr-dynamic-metadata` (since 1.10.0). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| HDR | Ambient viewing environment metadata | Preserved since 1.7.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| HDR | Color range | Encoder color range Auto, Limited or Full (since 1.10.0). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| HDR | Color matrix override | Overrides signalling (2020, 709, 601/NTSC, PAL) without converting the picture. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Detelecine | Inverse telecine (pullup). Drops duplicate frames unless CFR is set. Custom skip and parity parameters. | https://handbrake.fr/docs/en/latest/technical/filters-summary.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Interlace detection (Comb Detect) | Presets Default, Permissive and Fast, or custom. With Decomb or Deinterlace, only frames flagged as combed are processed. Turning it off on progressive sources gives a small speed gain. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://handbrake.fr/docs/en/1.11.0/technical/performance.html |
| Filters | Deinterlace: Yadif | Presets Default, Skip Spatial Check and Bob. Custom mode and parity. | https://handbrake.fr/docs/en/latest/technical/filters-summary.html |
| Filters | Deinterlace: Bwdif | Motion-adaptive (w3fdif plus cubic). Presets Default and Bob. | https://handbrake.fr/docs/en/latest/technical/filters-summary.html |
| Filters | Deinterlace: Decomb | Mix of yadif, blend, cubic and EEDI2 interpolation. Presets Default, Bob, EEDI2 and EEDI2 Bob. Custom thresholds. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Denoise: NLMeans | Presets Ultralight, Light, Medium and Strong. Custom per-plane parameters. Slower but keeps more detail. | https://handbrake.fr/docs/en/latest/technical/filters-summary.html |
| Filters | NLMeans tunes | None, Film, Grain, High Motion, Animation, Tape and Sprite. | https://handbrake.fr/docs/en/latest/technical/filters-summary.html |
| Filters | Denoise: HQDN3D | Fast adaptive low-pass filter. Presets Ultralight, Light, Medium and Strong. Custom spatial and temporal values. | https://handbrake.fr/docs/en/latest/technical/filters-summary.html |
| Filters | Chroma Smooth | Presets from Ultralight to Very Strong. Tunes None, Tiny, Small, Medium, Wide and Very Wide. Reduces rainbowing and chroma noise. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Sharpen: Unsharp | Presets from Ultralight to Very Strong. Tunes None, Ultrafine, Fine, Medium, Coarse and Very Coarse. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Sharpen: Lapsharp | Presets from Ultralight to Very Strong. Tunes None, Film, Grain, Animation and Sprite. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Deblock | Presets from Ultralight to Very Strong. Tunes Small, Medium and Large. Custom strength, threshold and block size. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Grayscale | Removes color (black and white output). | https://handbrake.fr/docs/en/latest/technical/filters-summary.html |
| Filters | Colorspace / tonemap | Converts or tonemaps to BT.2020, BT.709, BT.601 SMPTE-C or BT.601 EBU. Custom primaries, transfer, matrix, range, tonemap, desat and npl. | https://handbrake.fr/docs/en/latest/technical/filters-summary.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Rotate | Rotate 0, 90, 180 or 270 degrees. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Flip | Horizontal flip only (the `hflip` key of rotate). No separate vertical flip. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Pad | Adds borders (letterbox) by width/height or top/bottom/left/right, with a color (HTML name or RGB) and position. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Filters | Framerate Shaper | Internal frame-rate conversion and dropping filter, Metal-accelerated on Mac. Metrics sped up in 1.8.0 and 1.10.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Filters | Deband **[1.12 dev, not in stable]** | Shown in the docs CLI reference and in NEWS under 1.12.0. Absent from 1.11.2 `test.c`. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/master/NEWS.markdown |
| Filters | BM3D denoise **[1.12 dev, not in stable]** | Presets Medium and Strong in the docs CLI reference. Listed under 1.12.0 in NEWS. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/master/NEWS.markdown |
| Picture | Crop modes | Automatic (smart, default), Conservative, None and Custom. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://handbrake.fr/docs/en/latest/advanced/resizing-video.html |
| Picture | Crop-detect thresholds | `--crop-threshold-pixels` (default 9) and `--crop-threshold-frames`. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Picture | Resolution limit | Resolution Limit dropdown, maximum width and height. | https://handbrake.fr/docs/en/latest/advanced/resizing-video.html |
| Picture | Upscaling | Optional "Allow upscaling" checkbox; the Resolution Limit still applies. | https://handbrake.fr/docs/en/latest/advanced/resizing-video.html |
| Picture | Anamorphic modes | Off (none, square pixels), Automatic, Loose and Custom. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://handbrake.fr/docs/en/latest/advanced/resizing-video.html |
| Picture | Custom anamorphic controls | Pixel aspect, display width, keep display aspect and ITU PAR. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://handbrake.fr/docs/en/1.11.0/technical/anamorphic-guide.html |
| Picture | Modulus | Dimension divisor (default usually 2). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Audio | Track selection behaviour | None, First matching selected language, or All matching selected languages. | https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html |
| Audio | Language list | Per-preset language list, including "Any" and "Unknown" for untagged sources. | https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html |
| Audio | Track layout per language | Defaults define which encoded or passthru tracks are created per selected language. Reload re-applies them to the current source. | https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html |
| Audio | Linked-track selection | Selection tracks "linked" audio tracks (1.8.0). The fallback when no track matches was fixed in 1.10.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Audio | Auto Passthru and allowed codecs | Auto Passthru copies the source when its codec is in the allowed list (`--audio-copy-mask`). | https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Audio | Passthru fallback encoder | Encoder used when the source cannot be passed through. Bitrate, mixdown and sample rate settings apply to the fallback. | https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html |
| Audio | Passthru formats | AAC, AC3, E-AC3, TrueHD, DTS, DTS-HD, MP2, MP3, Opus, Vorbis (1.9.0), FLAC, ALAC and PCM (1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c ; https://handbrake.fr/features.php |
| Audio | AAC encoders | AAC (avcodec) on all platforms. AAC and HE-AAC (Core Audio) on Mac. AAC and HE-AAC (FDK) when the build includes it. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Audio | Dolby encoders | AC3, E-AC3 and TrueHD (TrueHD since 1.8.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Audio | Other lossy encoders | MP3, Opus and Vorbis. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Audio | Lossless encoders | FLAC 16/24-bit, ALAC 16/24-bit (1.9.0) and PCM 16/24-bit (1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c |
| Audio | Mixdowns | Mono, Mono Left only, Mono Right only, Stereo, Dolby Surround, Dolby Pro Logic II (default downmix), 5.1, 6.1, 7.1, 7.1 (5F/2R/LFE). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c ; https://handbrake.fr/docs/en/latest/advanced/surround-sound.html |
| Audio | Bitrate mode | Average bitrate for all encoders except FLAC, ALAC and TrueHD. | https://handbrake.fr/docs/en/latest/technical/audio-quality.html |
| Audio | Quality mode (VBR) | Quality-based encoding for AAC, MP3, Vorbis and Opus (`-Q`). | https://handbrake.fr/docs/en/latest/technical/audio-quality.html |
| Audio | Sample rate | Auto, or 8–192 kHz. 88.2–192 kHz is allowed for TrueHD and FLAC. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Audio | Gain | dB adjustment (positive or negative). Not applied to passthru. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Audio | Dynamic range compression (DRC) | 0 is off. Docs recommend 1.0–2.5; the CLI accepts 1.0–4.0. Works only on AC3 sources being re-encoded. | https://handbrake.fr/docs/en/latest/technical/dynamic-range-compression.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Audio | Dither | Modes auto, none, rectangular, triangular, triangular_hp and lipshitz_ns, for 16-bit FLAC, ALAC and PCM. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Audio | Normalize mix | Optional normalization when downmixing (`--normalize-mix`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Audio | Track names | Pass through source track names and auto-naming. Can be disabled (1.10.0). Modes off, unnamed or all. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/test/test.c |
| Audio | Custom channel order | Supports custom channel orders (1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Audio | E-AC3 Atmos signalling | E-AC3 with Atmos is signalled correctly in MP4 (1.10.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Audio | Audio filters **[1.12 dev, not in stable]** | Compressor, noise gate, limiter, loudness normalization, dialogue enhance and others, with per-track selection. Listed under unreleased 1.12.0. | https://raw.githubusercontent.com/HandBrake/HandBrake/master/NEWS.markdown |
| Subtitles | Track selection behaviour | None, First matching selected language, or All matching selected languages, with a chosen-languages list. | https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html |
| Subtitles | Burn-in | Burn one track into the video. ASS styling is kept when burned. Burn-in quality improved in 1.9.0. | https://handbrake.fr/docs/en/latest/advanced/subtitles.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Subtitles | Auto-burn rules | Foreign Audio Scan, First Track, or Foreign Audio Preferred else First. | https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html |
| Subtitles | Foreign Audio Search (scan) | Extra pass that finds subtitles shown about 10% of the time or less (forced subtitles) and adds the matching track. | https://handbrake.fr/docs/en/latest/advanced/subtitles.html |
| Subtitles | Forced-only flag | Keep only subtitles flagged as forced (`-F`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Subtitles | Default track flag | Mark a track as the default (`--subtitle-default`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Subtitles | SRT import | Import external SRT files with char-code (encoding), offset in ms, language, default and burn settings. | https://handbrake.fr/docs/en/latest/advanced/subtitles.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Subtitles | SSA/ASS import | Import external SSA/ASS files with offset, language, default and burn settings. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Subtitles | Closed captions | CEA-608 passthru to MP4 or MKV (one CC track). "Add Closed Captions when available" default. | https://handbrake.fr/docs/en/latest/advanced/subtitles.html ; https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html |
| Subtitles | Passthru: MKV | PGS, VobSub, SSA and SRT. SRT/UTF-8 passes through without conversion since 1.10.0. | https://handbrake.fr/docs/en/latest/advanced/subtitles.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Subtitles | Passthru: MP4 | VobSub, text (tx3g) and CC. No PGS. SSA is converted, keeping only bold, italic and underline. | https://handbrake.fr/docs/en/latest/advanced/subtitles.html |
| Subtitles | WebM subtitles | Burn-in only; no soft subtitles. | https://handbrake.fr/docs/en/latest/advanced/subtitles.html |
| Subtitles | Track names | Pass through subtitle track names; can be disabled (1.10.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Subtitles | Native language / dub preference | Prefer native-language subtitles, or audio dub (`-N`, `--native-dub`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Chapters | Chapter markers | Copies source chapters to MP4, MKV or WebM. Cannot add chapters to a source that has none. Toggle with `-m`. | https://handbrake.fr/docs/en/latest/advanced/chapter-markers.html |
| Chapters | Chapter naming | Chapters are named "Chapter n" by default and can be renamed in the Chapters tab. | https://handbrake.fr/docs/en/latest/advanced/chapter-markers.html |
| Chapters | Import/export: Windows and Mac | CSV, one `number,name` line per chapter. | https://handbrake.fr/docs/en/latest/advanced/chapter-markers.html |
| Chapters | Import/export: Linux | XML only. | https://handbrake.fr/docs/en/latest/advanced/chapter-markers.html |
| Metadata | Metadata passthru | "Passthru common Metadata" on the Summary tab. Copies about 70 fields (title, description, credits, IDs). CLI: `--keep-metadata`. | https://handbrake.fr/docs/en/latest/advanced/metadata-passthru.html |
| Metadata | Extended passthru | Creation date, cover art and location are also carried over (since 1.10.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Presets | Built-in categories | General, Web, Devices, Matroska, Hardware, Professional (106 built-in presets). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | General (24) | Very Fast, Fast, HQ ... Surround and Super HQ ... Surround, each at 2160p60 4K AV1, 2160p60 4K HEVC, 1080p30, 720p30, 576p25 and 480p30. Default recommended preset is Fast 1080p30. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json ; https://handbrake.fr/docs/en/1.11.0/technical/official-presets.html |
| Presets | Web: Creator (4) | Creator 2160p60 4K, 1440p60 2.5K, 1080p60 and 720p60. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | Web: Social (7) | Social 25 MB (30 s 1080p60, 1 min 720p60, 2 min 540p60, 5 min 360p60). Social 10 MB (30 s 720p60, 1 min 540p60, 2 min 360p60; added 1.10.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | Devices (25) | Amazon Fire, Android, Apple, Chromecast, Playstation, Roku and Xbox presets, from 480p30 to 2160p60 4K HEVC Surround. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | Matroska (16) | AV1 MKV 2160p60 4K. H.265, H.264 and VP9 MKV at 2160p60 4K, 1080p30, 720p30, 576p25 and 480p30. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | Hardware (12) | AV1 QSV 2160p 4K, AV1 VCN 2160p 4K (new in 1.11.0). H.265 NVENC, QSV, VCN, MF and Apple VideoToolbox, each at 2160p 4K and 1080p. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | Hardware preset availability | Disabled when the hardware or drivers are missing. Hidden on Linux (1.10.0). | https://handbrake.fr/docs/en/1.11.0/technical/official-presets.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Presets | Professional: Production (4) | Production Max, Standard, Proxy 1080p and Proxy 540p. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | Professional: DNxHR (5) | Production DNxHR HQX, SQ, and Proxy 2160p/1080p/540p. MOV with 24-bit PCM audio (new in 1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Presets | Professional: ProRes (6) | Production ProRes 422 HQ, 422 and 422 LT, plus Proxy 2160p/1080p/540p. MOV with 24-bit PCM audio (new in 1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Presets | Professional: Preservation (3) | Preservation FFV1, FFV1 FLAC and FFV1 PCM. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json |
| Presets | Custom presets | Save New Preset from the current settings. Presets store track-selection rules, not specific tracks. Stored in presets.json / UserPresets.json. | https://handbrake.fr/docs/en/latest/advanced/custom-presets.html |
| Presets | Default preset | Mac "Make Default", Win "Set Current as Default", or via the preset manager. | https://handbrake.fr/docs/en/latest/advanced/custom-presets.html |
| Presets | Clone preset | Create a new preset from an existing one (Win, 1.7). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Presets | Import/export | JSON import and export, singly or in groups, from the preset pane. | https://handbrake.fr/docs/en/latest/advanced/custom-presets.html |
| Presets | CLI preset sharing | The CLI uses the same JSON format (`--preset-import-file`, `--preset-export`, `--preset-import-gui`). | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Queue | Add a single job | Add to Queue button on the toolbar. | https://handbrake.fr/docs/en/latest/advanced/queue.html |
| Queue | Add multiple titles | Mac "Add Titles to Queue", Linux "Add Multiple", Win "Add Selection". Range-limit controls in the selection window (1.9.0). | https://handbrake.fr/docs/en/latest/advanced/queue.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Edit and remove jobs | Editing reopens the job in the main window and removes it from the queue. | https://handbrake.fr/docs/en/latest/advanced/queue.html |
| Queue | Reorder | Win adds Move to top, Move to bottom and Invert Queue. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Pause and resume | Pause and resume the queue. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Stop | Stop, with a stop-after-current-job breakpoint on Win. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Start Later | Scheduled queue start (Win, 1.9.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Simultaneous encodes | Process isolation runs each job in a worker process and allows several jobs at once (Win, Mac; Linux not supported). | https://handbrake.fr/docs/en/latest/technical/process-isolation.html |
| Queue | Crash isolation | A crashed worker leaves the UI running and the queue continues (Win, Mac). | https://handbrake.fr/docs/en/latest/technical/process-isolation.html |
| Queue | Queue recovery | Queue archives can be recovered after a crash. Win auto-archives for 7 days. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Queue import/export | Export and import the GUI queue (Win, Linux). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | CLI runs a GUI queue | `--queue-import-file` encodes a queue file exported from the GUI. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Queue | When-done actions | Actions when the queue completes (Win/Mac: sleep, shutdown and similar, with an optional countdown). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Custom when-done command | Win runs a custom action when the queue completes (1.10.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Send File To (post-encode hook) | Win runs an external app after each encode, with `{source}`, `{destination}`, `{destination_folder}` and `{exit_code}` arguments plus HB_* environment variables. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Battery pause | Pauses when on battery or in power-save mode. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Low disk space pause | Pauses on low disk space. 1.11.2 improved the Win behaviour. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Queue | Queue statistics | Win queue stats show average speed and content info. Mac has a statistics window. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Preview | Static previews | Still frames generated during scan (10 by default, set with `--previews`) and shown with crop and picture settings applied. | https://handbrake.fr/docs/en/latest/advanced/resizing-video.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Preview | Summary-tab preview controls | Linux preview cycle buttons on the summary page (1.11.0). Win and Mac can hide the summary preview image. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Preview | Live preview | Encodes a short clip from a chosen position and duration with current settings. Play, pause, volume and audio-track choice. | https://handbrake.fr/docs/en/latest/workflow/preview-settings.html |
| Logging | Activity log | Session log window plus per-encode logs (`EncodeLogs`) on every platform. | https://handbrake.fr/docs/en/latest/help/activity-log.html |
| Logging | CLI logging | Log to stderr, progress to stdout. `--json` for JSON progress; `-v` sets verbosity. | https://handbrake.fr/docs/en/latest/help/activity-log.html ; https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| CLI | HandBrakeCLI | Full command-line encoder covering the GUI engine features: presets by name, preset list, scan-only. | https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html |
| Notifications | Completion notifications | Native OS notification when an encode finishes. | https://handbrake.fr/docs/en/1.11.0/workflow/start-encoding.html |
| Notifications | Windows notifications | Win 10/11 toasts, enabled in Preferences > When Done. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Notifications | Mac notifications | Per encode or per queue, with sound (sound also in the foreground since 1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Output naming | Automatic file naming | Default `{source}-{title}`. | https://handbrake.fr/docs/en/latest/technical/automatic-file-naming.html |
| Output naming | Naming placeholders | {chapters} {date} {time} {creation-date/time} {modification-date/time} {preset} {width} {height} {codec} {encoder} {encoder_bit_depth} {quality_bitrate} {quality_type} {angle}. Linux lacks {encoder}. | https://handbrake.fr/docs/en/latest/technical/automatic-file-naming.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Output naming | Source-name cleanup | Title case, replace underscores with spaces, and remove common punctuation. | https://handbrake.fr/docs/en/latest/technical/automatic-file-naming.html |
| Output naming | Same-as-source destination | Mac option to write output next to the source file. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| Watch folders | Watch folders | **No built-in watch-folder feature.** Not mentioned in the docs, features page or NEWS (searched NEWS for "watch"). | https://handbrake.fr/features.php ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| App | Updates | Mac: Sparkle auto-update. Win: opt-in update check. Linux: none (updates come through Flatpak). | https://handbrake.fr/docs/en/1.11.0/get-handbrake/check-for-updates.html |
| App | UI language | Localized UI. Linux UI language option (1.11.0). | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| App | Themes and layout | Win dark theme and right-to-left layouts. | https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |
| App | Portable mode | Win portable.ini settings (for example disabling process isolation or hardware). | https://handbrake.fr/docs/en/latest/technical/process-isolation.html ; https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown |

## Sources (pages actually opened)
- https://handbrake.fr/features.php
- https://handbrake.fr/docs/
- https://handbrake.fr/docs/en/latest/ (table of contents)
- https://handbrake.fr/docs/en/1.11.0/ (confirms the docs cover 1.11.0–1.11.2)
- https://handbrake.fr/docs/en/1.11.0/cli/command-line-reference.html
- https://handbrake.fr/docs/en/latest/cli/command-line-reference.html
- https://handbrake.fr/docs/en/latest/cli/cli-options.html
- https://handbrake.fr/docs/en/1.11.0/technical/official-presets.html
- https://handbrake.fr/docs/en/latest/technical/official-presets.html
- https://handbrake.fr/docs/en/1.11.0/technical/performance.html
- https://handbrake.fr/docs/en/1.11.0/technical/video-angles.html
- https://handbrake.fr/docs/en/1.11.0/technical/anamorphic-guide.html
- https://handbrake.fr/docs/en/1.11.0/workflow/start-encoding.html
- https://handbrake.fr/docs/en/1.11.0/get-handbrake/check-for-updates.html
- https://handbrake.fr/docs/en/latest/technical/source-formats.html
- https://handbrake.fr/docs/en/latest/technical/video-codecs.html
- https://handbrake.fr/docs/en/latest/technical/containers.html
- https://handbrake.fr/docs/en/latest/technical/filters-summary.html
- https://handbrake.fr/docs/en/latest/technical/video-nvenc.html
- https://handbrake.fr/docs/en/latest/technical/video-qsv.html
- https://handbrake.fr/docs/en/latest/technical/video-vcn.html
- https://handbrake.fr/docs/en/latest/technical/video-videotoolbox.html
- https://handbrake.fr/docs/en/latest/technical/video-mediafoundation.html
- https://handbrake.fr/docs/en/latest/technical/video-cq-vs-abr.html
- https://handbrake.fr/docs/en/latest/technical/video-presets-tunes.html
- https://handbrake.fr/docs/en/latest/technical/video-profiles-levels.html
- https://handbrake.fr/docs/en/latest/technical/frame-rates.html
- https://handbrake.fr/docs/en/latest/technical/video-bit-depth.html
- https://handbrake.fr/docs/en/latest/technical/hdr.html
- https://handbrake.fr/docs/en/latest/technical/dynamic-range-compression.html
- https://handbrake.fr/docs/en/latest/technical/audio-quality.html
- https://handbrake.fr/docs/en/latest/technical/system-requirements.html
- https://handbrake.fr/docs/en/latest/technical/process-isolation.html
- https://handbrake.fr/docs/en/latest/technical/preferences.html (contains only menu locations)
- https://handbrake.fr/docs/en/latest/technical/automatic-file-naming.html
- https://handbrake.fr/docs/en/latest/advanced/queue.html
- https://handbrake.fr/docs/en/latest/advanced/audio-subtitle-defaults.html
- https://handbrake.fr/docs/en/latest/advanced/surround-sound.html
- https://handbrake.fr/docs/en/latest/advanced/subtitles.html
- https://handbrake.fr/docs/en/latest/advanced/chapter-markers.html
- https://handbrake.fr/docs/en/latest/advanced/metadata-passthru.html
- https://handbrake.fr/docs/en/latest/advanced/custom-presets.html
- https://handbrake.fr/docs/en/latest/advanced/resizing-video.html
- https://handbrake.fr/docs/en/latest/advanced/point-to-point.html
- https://handbrake.fr/docs/en/latest/workflow/open-video-source.html
- https://handbrake.fr/docs/en/latest/workflow/preview-settings.html
- https://handbrake.fr/docs/en/latest/help/activity-log.html
- https://github.com/HandBrake/HandBrake (README)
- https://github.com/HandBrake/HandBrake/releases and /releases/latest (1.11.2 notes)
- https://github.com/HandBrake/HandBrake/tags
- https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/NEWS.markdown
- https://raw.githubusercontent.com/HandBrake/HandBrake/master/NEWS.markdown (unreleased 1.12.0 section)
- https://github.com/HandBrake/HandBrake/tree/1.11.2/preset
- https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.list
- https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/preset/preset_builtin.json
- https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/libhb/common.c (encoder, mixdown and muxer tables)
- https://raw.githubusercontent.com/HandBrake/HandBrake/1.11.2/test/test.c (CLI option set in 1.11.2)
