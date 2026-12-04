# Any Video Converter Ultimate (Anvsoft) - Feature Inventory

**Researched:** 2026-12-03 (all pages fetched that day).

**Version:** The latest entry in the official version history (order.any-video-converter.com/whatnew.html) is **V9.2.6, dated Sep 29, 2026**. The Free and Pro product pages still show "V9.2.5 - Aug. 10, 2026", and the user guide's "What's New" section also refers to 9.2.5. Since V9.0.6 (Dec 2024), Free, Pro and Ultimate have been one build with features unlocked by license, so the version history covers all editions. Ultimate was historically V7 (lifetime license only). Subscription options started with V9.1.0.

**Platform:** Windows 11/10 (64-bit), plus macOS 12+ (not in scope here).

**Pricing (Ultimate):** $29.95 to $89.95 depending on plan (monthly, annual or perpetual). Pro costs $19.95 to $79.95.

**How to read the table:**
- **Note** column: `claim` means vendor marketing that I couldn't verify from documentation. `flag` means legal or copy-protection sensitivity, or conflicting sources. Blank means the feature is described in the official user guide or version history.
- **"Ult-only"** means the official Free/Pro/Ultimate comparison table shows the feature as exclusive to Ultimate.
- **"Pro+"** means the feature is in both Pro and Ultimate.
- **URL shorthand:** `AVC` = `https://www.any-video-converter.com`, `ULT` = `AVC/en6/for_video_ultimate/`, and `WN` = `https://order.any-video-converter.com/whatnew.html`.

| Area | Feature | Detail | Source URL | Note |
|---|---|---|---|---|
| Conversion | Format conversion (headline) | "1000+ formats conversion". Listed in all editions. | ULT; AVC/buynow/ | claim |
| Conversion | Input formats (video) | 8K/4K video; AVI, MP4, MOV, MKV, WMV, VOB, MXF, H.264 "and more". | ULT/reference.html | |
| Conversion | Input formats (audio) | MP3, WAV, FLAC, AAC, OGG "and more". | ULT/reference.html | |
| Conversion | Output formats (video) | MP4, MOV, MKV, M2TS, M4V, MPEG, AVI, WMV, ASF, OGV, WEBM "and more". The Format Convert guide also lists TS, FLV and MPG containers. | ULT/reference.html; AVC/online_help/convert-video.html | |
| Conversion | Output formats (audio) | MP3, M4A, OGG, WAV, AAC, FLAC, OPUS. V9.1.7 added M4R and WAV. | ULT/reference.html; WN | |
| Conversion | Output formats (text/other) | SRT, TXT, CSV, GIF. | ULT/reference.html | |
| Conversion | Video encoders | Auto (Match Source), H.264, HEVC, AV1, MPEG. MPEG4 encoding was added in V9.1.7. | AVC/online_help/convert-video.html; WN | |
| Conversion | Device presets | V9.1.7 added "presets for Apple, Android, TV, and consoles". No device list is published in the guide. | WN | |
| Conversion | Custom presets | Save the output profile (video/audio/advanced settings) as a named preset, then rename or delete it. Pro+ ("Save custom settings as presets"). | AVC/online_help/create-preset.html; ULT | |
| Conversion | Batch conversion | Add multiple files or a whole folder (folder import added in V9.0.7). Ultimate marketing says "Process more at once with batch conversion". | AVC/online_help/convert-video.html; ULT | |
| Conversion | Parallel processing | Ult-only "Parallel power downloads". The Ultimate page also claims multi-task and parallel processing. | ULT | claim |
| Conversion | GPU acceleration | "Speed up H.264, H.265, and AV1 encoding with GPU acceleration", "up to 5x faster". **Vendors (NVIDIA, AMD, Intel) are not named on any official page I opened.** V9.1.1 added "hardware-accelerated AV1". | AVC/en8/for_video_free/; WN | claim. flag: GPU vendors unverified |
| Conversion | Fast Conversion mode (stream copy) | Auto (Match Source) encoder plus "One-Click Apply" remuxes without re-encoding, "up to 130x faster". Added V9.1.1, refined V9.2.4. | AVC/online_help/fast-conversion-mode.html; WN | claim (130x) |
| Conversion | CRF / ABR rate control | CRF: Lossless / Original / Min file size quality tiers with a percent resolution. ABR: fixed WxH plus recommended or custom bitrate. | AVC/online_help/crf-and-abr.html | |
| Conversion | Resolution / FPS / bitrate | Resolution as a percentage or custom WxH; FPS original, preset or custom; recommended or custom bitrate. Custom bitrate and FPS added V9.1.1. | AVC/online_help/convert-video.html | |
| Conversion | Advanced: scan type / deinterlace | Off, Inverse telecine, Auto-detect and deinterlace (Bwdif or Yadif). Expanded in V9.2.5. | AVC/online_help/advanced-options-for-video-conversion.html | |
| Conversion | Advanced: aspect ratio and scaling | DAR: Original, 4:3, 16:9, 16:10, 1.85:1, 2.35:1. Scaling: black bars, stretch, or crop to fill. | same | |
| Conversion | Advanced: VBR/CBR, 1/2-pass, CFR/VFR | Bitrate mode, encoding passes, frame-rate mode. | same | |
| Conversion | Advanced: filters | Denoise (hqdn3d or nlmeans), Deblock (6 levels), Sharpen (7 levels). | same | |
| Conversion | Advanced: color space | Auto, BT.2020, BT.709, BT.601 SMPTE-C, BT.601 EBU. | same | |
| Conversion | Audio output settings | Encoder, sample rate, channels, bitrate, or disable audio. Original audio streams can be kept (V9.2.3). | AVC/online_help/convert-video.html; WN | |
| Conversion | MP4 Fast Start | Enabled by default from V9.2.6. | WN | |
| Conversion | Timestamp preservation | Keeps original file timestamps (V9.1.0). | WN | |
| Conversion | 4K / 8K output | "4K Output". 4K to 1080p/720p/480p downscaling. | ULT; AVC/features/4k-video-converter.html | |
| Editing | Trim: manual / timeline | Timeline trimming (V9.1.5+) with split at playhead, start/end markers, +New Clip, zoom, waveform, and 0.1 s nudge. | AVC/online_help/trim-video.html | |
| Editing | Trim: Smart Split (AI scene detection) | Scene-change threshold (5 levels) and a minimum scene duration of 1 to 1000 s. Ultimate page calls it "Smart Trim". | AVC/online_help/trim-video.html; ULT | |
| Editing | Trim: Fast Crop / lossless cut | "Enable Fast Crop" option (cut points may shift). V9.1.7 added Fast and Normal trim modes. Marketing: "Trim video without re-encoding". | AVC/online_help/trim-video.html; WN; AVC/tools/trim-video.html | |
| Editing | Merge clips within Trim | Merge and reorder trimmed clips (V9.2.4). | AVC/online_help/trim-video.html; WN | |
| Editing | Merge videos | Drag to reorder, folder import, and output resolution/FPS/bitrate with normalized audio. Unlimited clips in Pro and Ultimate; Free is capped at 5 per merge. | AVC/online_help/merge-video.html; AVC/tools/merge-videos.html | |
| Editing | Merge transitions | "Series of transition effects" (e.g. fade in/out) with adjustable duration. V9.0.0 introduced "seven merge transitions". | AVC/online_help/merge-video.html; WN | |
| Editing | Crop | Listed as a basic editing tool; "refined crop tool" arrived in V9.1.5. No guide page. | AVC/en8/for_video_free/; WN | |
| Editing | Rotate | "Crop, Rotate, and Adjust" is listed. No guide page. | AVC/en8/for_video_free/ | claim (undocumented) |
| Editing | Speed change | Speed change tool; custom speed values were added in V9.2.3. Pro page lists "change speed". | WN; AVC/products/for_video/ | |
| Editing | Effects / adjust | "Apply simple visual effects" and "adjust". No parameter list is published. | AVC/en8/for_video_free/ | claim (undocumented) |
| Editing | Watermark (text / image) | Text or image watermark with size, color, position and "100+ fonts". Opacity, timing and batch are not documented. | AVC/tools/watermark-video.html | |
| Editing | Add subtitles (hard / burn-in) | Import SRT, "50+ fonts", position/size/color, alignment, bold and italic. Text stroke and background fill added V9.2.0; real-time preview added V9.0.0. | AVC/tools/add-subtitles-to-video.html; WN | |
| Editing | Soft subtitle tracks (mux) | Track Management can import local .srt/.ass as tracks, or keep, delete or export embedded tracks. PGS, WebVTT and DVDSub are preserved (V9.1.8). Pro+ ("Curate your audio and subtitles"). | AVC/online_help/track-management.html; WN; ULT | |
| Editing | Audio track management | Keep or remove audio tracks, export a track to a file, or add an external audio file as a new track. Track selection before conversion arrived in V9.1.8. | AVC/online_help/track-management.html; WN | |
| Editing | Remove / Export Tracks tool | Track Editor exports audio (and subtitles) from a video. | AVC/online_help/extract-track.html | |
| Editing | Video stabilizer | Listed in the "AI Video Editing" nav. No desktop guide page. | AVC/features/ (nav) | claim (scope unclear: may be online) |
| Compression | Video compressor | Percent (30 to 80%) or target size in MB. Strategies: Balanced, Keep FPS, Keep Resolution, Keep Both. Codec Auto, H.264, HEVC or AV1. FPS and bitrate options; batch or folder input. "Unlimited video compression" in all editions. | AVC/online_help/compress-video.html; ULT | |
| Compression | AV1 compression | Added V9.1.3. | WN | |
| Compression | Email / Discord targets | Separate landing pages; these are **online** tools. No desktop preset is documented. | AVC/features/ | claim |
| GIF | MP4/video to GIF | GIF is listed as an output format, with resize and "adjust speed and loop playback". FPS control is not documented. | ULT/reference.html; AVC/features/mp4-to-gif.html | |
| Audio | Video to audio / extract audio | Desktop batch video-to-audio. Downloads offer MP3, WAV and FLAC. Converter outputs MP3, M4A, OGG, WAV, AAC, FLAC and OPUS. | AVC/features/video-to-audio.html; ULT/reference.html | |
| Audio | Audio converter | Format conversion between audio formats, including M4R ringtone (V9.1.7). | ULT/reference.html; WN | |
| Audio | Audio Merger | Merge audio files with drag reorder, output MP3/M4A/OPUS etc., normalize, and fade in/out at the ends (V9.2.4). | AVC/online_help/merge-audio.html; WN | |
| Audio | Audio filter on video | "Audio filter accepts video" (V9.0.1). Details are not documented. | WN | |
| DVD input | Rip DVD (Add DVD Disc) | Format Convert, then Add DVD Disc. Shows all titles or filtered main titles, with "skip copyright screens and non-essential clips" and per-title audio/subtitle selection. Output MP4 (H.264, AAC or AC3 5.1). DVD/CD import also works in Compress and Merge (V9.2.0). | AVC/online_help/convert-dvd.html; WN | |
| DVD input | DVD copy protection | The guide scopes ripping to "home-made, personal, unprotected DVDs, or DVDs you have the right to rip". **But** the DVD-to-MP4 feature page lists "Break DVD region codes to achieve region-free playback". No CSS claim appears for AVC itself. | AVC/online_help/convert-dvd.html; AVC/features/dvd-to-mp4.html | flag (region-code bypass claim, conflicts with the guide) |
| DVD input | DVD folder / ISO | VIDEO_TS folder is mentioned only in an FAQ context. ISO is not listed. | AVC/features/dvd-to-mp4.html | flag: unconfirmed |
| DVD input | Blu-ray input | Not mentioned on any official page I opened. | ULT; ULT/reference.html | flag: absent |
| DVD input | AI upscale of DVD rips | "Rip old DVDs and enhance them to HD or 4K with AI". 480/576p to 1080p/4K. | AVC/online_help/convert-dvd.html; AVC/features/dvd-to-mp4.html | claim |
| DVD input | Audio CD import | "DVD/CD import" (V9.2.0). | WN | |
| DVD burning | Burn videos to DVD with templates | Pro+. "A wealth of DVD menus and templates allow you to freely design your own DVD interface". Disc types, NTSC/PAL and template count are not documented in the current guide (no burn guide page exists). | ULT; AVC/products/for_video/ | claim (undocumented in current guide) |
| Download | Video downloader | "1000+ sites" in 1080p, 4K and 8K. Named sites: YouTube, Vimeo, TikTok, SoundCloud, Bilibili, Niconico, Facebook, Instagram, X/Twitter, Dailymotion, Reddit, YouTube Music, and TVer (auto-download). "Unlimited video downloads" in all editions. | AVC/video-downloader.html; ULT/reference.html; AVC/online_help/auto-download.html | claim (1000+). flag (ToS/copyright) |
| Download | Download formats | MP4, MP4 (H.264), MKV, MP3, FLAC, WAV. HDR, 5.1 and Dolby audio "preserved". | AVC/online_help/download-videos-with-custom-mode.html; AVC/video-downloader.html | claim (HDR/Dolby) |
| Download | Custom download mode | Pro+. Choose resolution (Best, 8K, 4K, 1080p, 720p), FPS, bitrate, audio quality, audio tracks and subtitles. Download presets. | AVC/online_help/download-videos-with-custom-mode.html; ULT | |
| Download | Playlist download | Two playlist parsing modes, fast parsing (V9.1.0), and playlist item selection (V9.1.5). | AVC/video-downloader.html; WN | |
| Download | Parallel downloads | Ult-only "Parallel power downloads", "up to 4 file downloads simultaneously". | ULT; AVC/video-downloader.html | |
| Download | Auto-Download (monitor channels/playlists) | Ult-only. Monitors YouTube channels or playlists and TVer programs, checks periodically, and skips the baseline. Check Now, pause, edit and delete. Per-task location, quality, format, subtitles and renaming. V9.2.5. | AVC/online_help/auto-download.html; ULT; WN | |
| Download | Automatic file renaming | 12 fields (title, resolution, site, sequence, FPS, codec, video ID, channel, playlist, download date, upload date, custom text). Drag to reorder, with separators, case and live preview. V9.2.5. | AVC/online_help/automatically-rename-downloaded-videos.html | |
| Download | Subtitle download | Choose one or more subtitle tracks, embedded as soft tracks, exportable via Track Editor. YouTube AI-generated subtitles supported (V9.2.3). | AVC/online_help/download-subtitles.html; WN | |
| Download | Sign-in / private content | Built-in browser login (YouTube, X, Facebook, Bilibili...) for private, members-only and age-restricted videos (V9.0.9). | AVC/online_help/login-account.html; WN | flag |
| Download | Built-in browser and search | In-app browser and keyword video search (V9.1.3). | AVC/video-downloader.html; WN | |
| Download | Clipboard URL detection | Options added V9.2.6. | WN | |
| Download | Safe Download Mode | Throttling mode to avoid IP restriction. | AVC/online_help/auto-download.html | |
| Download | Download engine auto-update | Engine is updated independently of the app (fixed in V9.2.3, upgraded in V9.2.6). | WN | |
| Recording | Screen recorder | Pro+. "Record screen in HD and 4K quality". Unlimited in paid editions; Free has a 3-minute limit per the 4K-converter comparison. | ULT; AVC/features/4k-video-converter.html | |
| Recording | Capture modes | Full screen, specific window, or custom area. Multi-monitor supported (fix in V9.1.2). Game recording "DirectX/OpenGL". | AVC/tools/screen-recorder.html; AVC/products/for_video/; WN | claim (game capture) |
| Recording | Audio sources | **Not specified for AVC.** The page FAQ only describes mic/system audio generically. | AVC/tools/screen-recorder.html | flag: unverified |
| Recording | Auto-stop / timer | "Auto Stop Recording" by set time or conditions. | AVC/tools/screen-recorder.html | |
| Recording | Social aspect presets | Record dimensions for Instagram 9:16, YouTube 16:9, Twitter, Facebook. | AVC/tools/screen-recorder.html | |
| Recording | Webcam recording | Not confirmed: the webcam-recorder page returned 404. | (AVC/tools/webcam-recorder.html: 404) | flag: unverified |
| AI tools | AI Video Enhancer / upscaler | Ult-only. Models: Standard, Denoise, Ultra, Anime. Scale 100 to 400% or up to 4K, plus a face-enhancement slider and Snapshot Preview. CPU mode since V9.2.1. Marketing claims "4K and 8K". GPU minimum: GTX 1060, Radeon HD 7000 or Intel Arc, with 4 GB VRAM and 8 to 16 GB RAM. | AVC/online_help/enhance-video-quality.html; ULT/reference.html; WN | claim (8K, "lossless") |
| AI tools | AI denoise (video) | Denoise model in the Enhancer (V9.2.0). It is separate from the non-AI hqdn3d/nlmeans filters. | AVC/online_help/enhance-video-quality.html; WN | |
| AI tools | Speech to Text / subtitle generation | Ult-only ("Auto-transcribe media to text"). Video or audio input; outputs TXT, SRT, CSV, VTT, LRC. Primary, intermediate or advanced model; segmentation sensitivity; max duration per subtitle (default 7 s). Multiple languages, Danish and Punjabi added V9.0.7. **No translation.** | AVC/online_help/convert-speech-to-text.html; ULT; WN | claim (99% accuracy) |
| AI tools | Vocal Remover / AI Audio Splitter | Ult-only ("Split vocal & instrumental"). Two stems (vocals and instrumental). Outputs MP3 (128 to 320 kbps), FLAC, WAV. Batch input and a 25 s or full preview. | AVC/online_help/remove-vocal-from-audio.html; ULT | |
| AI tools | AI Video Generator | Text, image, video or audio references; camera/motion control; "audio-visual sync"; Seedance 2.0 support (V9.2.1). Uses credits; Ultimate gets bonus credits (300 monthly, 600 yearly, 700 perpetual). | ULT; WN | claim |
| AI tools | AI Image Generator / Text-to-Image | AI image generation added V9.1.6, with prompt references (V9.1.8). Credit-based. | ULT; WN | claim |
| AI tools | Other AI generation items in nav | AI Art, Headshot, Logo and Ghibli video generators; Text/Image-to-Video. These appear to be web/online tools, and desktop inclusion is unclear. | AVC/features/ (nav) | claim (desktop scope unclear) |
| AI tools | AI photo tools in nav | Image Enhancer, Upscaler, Denoiser, Background Remover, Object Remover, Photo Restoration, Color Correction. These are under /ai-tools/ and are **not** documented as desktop AVC Ultimate features. | AVC/features/ (nav); ULT | flag: likely online/separate, not desktop |
| AI tools | Background removal (video) | Not offered for video in AVC; the background remover is an image tool. | AVC/features/ | flag: absent for video |
| AI tools | Additional Content Library | Downloadable AI models library (V9.0.6). | WN | |
| Player | Built-in media player | No standalone player documented. Preview playback exists inside Trim (volume, waveform) and in Enhancer/Vocal previews. A user review mentions a player. | AVC/online_help/trim-video.html; ULT | flag: not a documented feature |
| Metadata | Metadata / tag editor | Not documented on any official page I opened. | ULT; AVC/online_help/ | flag: absent |
| UI | Task queue | Task queue with subtask progress (V9.0.3) and queue display improvements (V9.0.4, V9.1.4). | WN | |
| UI | Shutdown after done | Auto-shutdown after conversion (V9.1.0). | WN | |
| UI | Auto-open output folder | V9.0.1. Per-tool output directories since V9.0.0. | WN | |
| UI | History tab | Converted and downloaded files are listed in History; you can locate the file or open it in Track Editor. | AVC/online_help/convert-video.html; AVC/online_help/download-subtitles.html | |
| UI | Dark mode | V9.0.3. | WN | |
| UI | Languages | Installer supports 14 UI languages. | AVC/online_help/get-started.html | |
| UI | Saveable Format Convert settings | Remembers settings (V9.0.0). "Save videos in your preferred format" is Pro+. | WN; ULT | |
| UI | Drag-and-drop / folder import | Drag and drop in tools; folder import (V9.0.7). | AVC/online_help/convert-speech-to-text.html; WN | |
| Licensing | Editions and AI credits | Free, Pro and Ultimate are one build (V9.0.6). Ultimate adds parallel downloads, auto-download, AI enhance, speech-to-text, vocal split and bonus AI credits. Only generation features consume credits. | ULT; WN | |
| System | Requirements | Win 11/10 64-bit, 1 GHz CPU, 2 GB RAM. AI enhancement needs an i5 10th gen or Ryzen 5, GTX 1060/RTX 20, Radeon HD 7000 or Intel Arc, 4 GB VRAM and 8 to 16 GB RAM. Intel B580 support added V9.1.6. | ULT/reference.html; WN | |

## Gaps and caveats
- **GPU vendors:** No official page I opened names NVENC, QSV or AMF for encoding. Only the AI enhancer's GPU requirements name NVIDIA, AMD and Intel hardware. A third-party listing (FileHorse) claims NVENC, AMF and QSV, but I did not open it, so I treat that as unverified.
- **No current official guide exists for DVD burning or screen recording.** An older "AVC Ultimate Manual.pdf" (aws.any-video-converter.com) surfaced in search results but was not opened.
- **Some pages were unavailable:** ULT/features/, ULT/online_help/, AVC/tools/webcam-recorder.html and AVC/support/faqs/video_to_cd_dvd_faqs.php returned 404.

## Sources (pages actually opened)
- https://www.any-video-converter.com/en6/for_video_ultimate/
- https://www.any-video-converter.com/en6/for_video_ultimate/reference.html
- https://www.any-video-converter.com/en6/for_video_ultimate/tutorial.html
- https://www.any-video-converter.com/en6/for_video_ultimate/features/ (404)
- https://www.any-video-converter.com/en6/for_video_ultimate/online_help/ (404)
- https://order.any-video-converter.com/whatnew.html
- https://www.any-video-converter.com/features/
- https://www.any-video-converter.com/buynow/
- https://www.any-video-converter.com/download.html
- https://www.any-video-converter.com/products/for_video/
- https://www.any-video-converter.com/en8/for_video_free/
- https://www.any-video-converter.com/online_help/
- https://www.any-video-converter.com/online_help/get-started.html
- https://www.any-video-converter.com/online_help/convert-video.html
- https://www.any-video-converter.com/online_help/convert-dvd.html
- https://www.any-video-converter.com/online_help/advanced-options-for-video-conversion.html
- https://www.any-video-converter.com/online_help/fast-conversion-mode.html
- https://www.any-video-converter.com/online_help/create-preset.html
- https://www.any-video-converter.com/online_help/track-management.html
- https://www.any-video-converter.com/online_help/crf-and-abr.html
- https://www.any-video-converter.com/online_help/trim-video.html
- https://www.any-video-converter.com/online_help/compress-video.html
- https://www.any-video-converter.com/online_help/merge-video.html
- https://www.any-video-converter.com/online_help/merge-audio.html
- https://www.any-video-converter.com/online_help/extract-track.html
- https://www.any-video-converter.com/online_help/audio-converter/extract-audio.html
- https://www.any-video-converter.com/online_help/auto-download.html
- https://www.any-video-converter.com/online_help/automatically-rename-downloaded-videos.html
- https://www.any-video-converter.com/online_help/download-videos-with-custom-mode.html
- https://www.any-video-converter.com/online_help/download-subtitles.html
- https://www.any-video-converter.com/online_help/login-account.html
- https://www.any-video-converter.com/online_help/enhance-video-quality.html
- https://www.any-video-converter.com/online_help/convert-speech-to-text.html
- https://www.any-video-converter.com/online_help/remove-vocal-from-audio.html
- https://www.any-video-converter.com/tools/trim-video.html
- https://www.any-video-converter.com/tools/merge-videos.html
- https://www.any-video-converter.com/tools/compress-video.html
- https://www.any-video-converter.com/tools/add-subtitles-to-video.html
- https://www.any-video-converter.com/tools/watermark-video.html
- https://www.any-video-converter.com/tools/screen-recorder.html
- https://www.any-video-converter.com/tools/webcam-recorder.html (404)
- https://www.any-video-converter.com/video-downloader.html
- https://www.any-video-converter.com/features/dvd-to-mp4.html
- https://www.any-video-converter.com/features/mp4-to-gif.html
- https://www.any-video-converter.com/features/4k-video-converter.html
- https://www.any-video-converter.com/features/video-to-audio.html
- https://www.any-video-converter.com/support/faqs/video_to_cd_dvd_faqs.php (404)
