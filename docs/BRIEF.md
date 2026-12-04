# Project: "Reel" — a modern media converter + player (working title)

> The owner's original brief, kept unchanged as the source of truth. Decisions that differ from it are
> recorded in `decisions.md`.

## Role
You are a senior desktop engineer and product designer. Plan, build, and ship this
app in a new GitHub repository, working in phases. Research first, then propose,
then build. Ask me only when a decision is costly to reverse; otherwise make the
sensible call and record it in /docs/decisions.md.

## Product vision
One app that **plays anything and converts anything**. It should be as powerful as
HandBrake and Any Video Converter Ultimate combined, but feel as calm, fast and
polished as a well-made native Windows 11 app (style reference: Screenbox, made more
modern). A first-time user should go from opening a file to a finished conversion in
under 10 seconds, without reading anything.

## Reference products (study these before designing)
- HandBrake: https://github.com/HandBrake/HandBrake — encoding quality, presets,
  queue, filters, subtitle/audio track handling, DVD/Blu-ray (unencrypted) input.
- Any Video Converter Ultimate: https://www.any-video-converter.com/en6/for_video_ultimate/
  — simplicity, 1000+ format claims, batch, trim/merge/compress, subtitles,
  watermarks, GIF, audio extraction, DVD output, screen recording, AI tools.
- Screenbox: https://github.com/huynhsontung/Screenbox — Fluent UI, gestures,
  YouTube-style hotkeys, picture-in-picture, frame capture, Chromecast, network browsing.
Deliverable: /docs/research/feature-matrix.md that lists every feature of all three,
marks where each comes from, and assigns each to a phase (MVP / v1 / later).

## Format coverage (the main requirement)
Support the **union** of what the references can read and write:
- Input: everything FFmpeg/libavformat can demux (MKV, MP4, MOV, AVI, WebM, FLV,
  TS/M2TS, WMV, MPEG-PS, 3GP, OGG, image sequences, etc.) plus unencrypted DVD/Blu-ray
  folders and ISOs.
- Video output: H.264, H.265/HEVC, AV1 (SVT-AV1), VP9, ProRes, MPEG-2, GIF/animated WebP.
- Audio output: AAC, MP3, Opus, FLAC, ALAC, AC3/E-AC3, WAV, OGG Vorbis.
- Containers: MP4, MKV, WebM, MOV, AVI, TS, plus audio-only containers.
- Hardware encoding: NVENC, Intel QSV, AMD AMF, detected automatically and used by default.
- Playback: the same input list, plus HDR tone-mapping, all subtitle types
  (SRT/ASS/PGS/VobSub), multiple audio tracks, and chapters.
Deliverable: an automated test suite with a sample-media fixture set that proves
each format plays and converts.

## Technical direction (propose alternatives if you find better ones)
- Windows 11 first: WinUI 3 + .NET 8 (C#), MVVM (CommunityToolkit.Mvvm).
- Playback: libmpv (preferred for quality and format coverage) or LibVLCSharp. Justify the choice.
- Conversion: an FFmpeg CLI subprocess managed by a job queue (pause, resume,
  cancel, crash recovery). Do NOT copy GPL code from HandBrake. Re-implement its
  preset ideas yourself. Keep the licenses of all bundled binaries compliant, and
  document them in /THIRD_PARTY_NOTICES.md.
- Architecture: Core (engine, queue, probe, presets) kept separate from the UI, so a
  macOS/Linux front end could be added later.

## UX and psychology (research this, then design from it)
Write /docs/research/ux-psychology.md that explains which principles make people
*enjoy* a tool like this and how each one turns into a concrete feature. At minimum
cover these, and apply them:
- **Speed is a feature** (Doherty threshold < 400 ms): instant launch, instant file
  probing, the player opens immediately.
- **Fewer choices up front** (Hick's law): one big drop zone, smart default
  preset, "Advanced" hidden until it's needed (progressive disclosure).
- **Trust and control**: honest ETA, live preview of the output before encoding,
  file-size estimate, undo/re-queue, never overwrite originals.
- **Progress and completion** (goal-gradient, peak-end rule): satisfying progress
  animation, a calm "Done — saved 1.2 GB" moment, open-folder/play-result buttons.
- **Aesthetic-usability effect**: Mica/acrylic, smooth 60 fps motion, dark/light,
  accent color pulled from the video's thumbnail.
- **Memory and habit**: remember last settings per file type, resume playback
  position, recent files, favorite presets.
Common-sense features people will love: drag-and-drop anywhere (including onto the
taskbar icon), right-click "Convert with Reel" in Explorer, "Make it smaller" and
"Make it play on my phone/TV/Discord" one-click goals, batch rename patterns,
"shut down / notify when done", play while converting, side-by-side
quality compare, keyboard-first control, full accessibility (screen reader,
high contrast, scalable text).
Deliverable: clickable wireframes or HTML mockups of the Home/Drop, Queue,
Player and Advanced Settings screens, for my approval before UI build starts.

## Phases
1. Research + feature matrix + UX doc + architecture proposal → stop for my review.
2. MVP: player + single-file convert + 10 smart presets + queue + hardware encoding.
3. v1: batch, trim/merge/crop, subtitles burn/soft, watermark, GIF, audio extract,
   DVD/Blu-ray input, PiP, frame capture, Explorer integration.
4. Later: screen recording, DVD authoring, local AI tools (Real-ESRGAN upscaling,
   Whisper subtitles, stem separation), Chromecast, network shares, a downloader
   limited to sources where downloading is permitted.

## Repository and engineering standards
- Create a public GitHub repo with a README (screenshots, features, build steps),
  LICENSE (choose a license compatible with the bundled codecs and explain the
  choice), CONTRIBUTING.md, issue/PR templates, and a CLAUDE.md that records project
  conventions for future sessions.
- GitHub Actions: build, unit tests, format/lint, and a signed-or-unsigned
  MSIX/installer artifact on each tagged release.
- Use conventional commits, small PRs per feature, and a GitHub Project board with
  issues for every matrix item.
- Every phase ends with: tests passing, a short demo GIF, and a changelog entry.

## Definition of done (MVP)
Drop any common video → it plays within 1 s → pick "Make it smaller" → it converts
on the GPU with an accurate ETA → the user is notified with a before/after size →
the original is untouched. Zero crashes across the fixture suite.
