# Movie House architecture proposal

> Phase 1 deliverable, for review. Facts were checked on 3 Dec 2026 against the sources listed at the end.
> Anything marked **(spike)** is decided by a Phase 1 technical spike before Phase 2 depends on it.

## In one paragraph

Movie House is a .NET 10 solution with a UI-free **Core** library that owns probing, presets, the job queue and the
encode pipeline. The Windows app is a thin **WinUI 3** shell on top of it. Conversion runs **`ffmpeg.exe` as
a child process**, so an FFmpeg crash never takes Movie House down. Playback embeds **libmpv** through its render API,
drawing into a WinUI `SwapChainPanel`. Jobs live in **SQLite**, so the queue survives crashes and restarts. A
macOS or Linux front end could reuse Core and the FFmpeg layer unchanged.

## Projects

```mermaid
flowchart TB
  subgraph App["MovieHouse.App (WinUI 3, net10.0-windows)"]
    Views["Views: Home, Queue, Player, Advanced, Settings"]
    VMs["ViewModels (CommunityToolkit.Mvvm)"]
    Win["Windows integration: taskbar progress, jump lists, notifications, single instance"]
  end
  Shell["MovieHouse.Shell (C++ COM DLL): Explorer 'Convert with Movie House' (IExplorerCommand)"]
  subgraph Core["MovieHouse.Core (net10.0, no Windows APIs)"]
    Probe["Probe: MediaInfo model"]
    Presets["Presets: goals → EncodePlan"]
    Queue["JobQueue + scheduler"]
    Est["Estimator: size and ETA"]
    Store["IJobStore"]
    PlayAbs["IPlayer abstraction"]
  end
  FF["MovieHouse.Media.FFmpeg: process runner, -progress parser, hardware detection"]
  Mpv["MovieHouse.Playback.Mpv: libmpv P/Invoke, D3D11 render context"]
  Sql["MovieHouse.Storage.Sqlite"]
  Bins["Bundled: ffmpeg.exe, ffprobe.exe, libmpv-2.dll"]
  VMs --> Core
  Views --> VMs
  Shell -- "named pipe" --> App
  Core --> FF
  Core --> Sql
  App --> Mpv
  Mpv -. implements .-> PlayAbs
  FF --> Bins
  Mpv --> Bins
```

| Project | Target | Holds | Depends on |
| --- | --- | --- | --- |
| `MovieHouse.Core` | `net10.0` | Domain model (`MediaInfo`, `Goal`, `EncodePlan`, `Job`), preset resolver, job queue and scheduler, estimator, interfaces (`IProbe`, `IEncoder`, `IJobStore`, `IPlayer`, `IHardwareInfo`) | nothing platform-specific |
| `MovieHouse.Media.FFmpeg` | `net10.0` | `ffprobe` JSON parsing, `ffmpeg` argument builder, process runner, `-progress` parser, chunked encoding, hardware encoder detection | Core |
| `MovieHouse.Storage.Sqlite` | `net10.0` | `IJobStore` on Microsoft.Data.Sqlite, migrations | Core |
| `MovieHouse.Playback.Mpv` | `net10.0-windows` | libmpv P/Invoke, D3D11 render context, property observers (time, tracks, chapters) | Core |
| `MovieHouse.App` | `net10.0-windows10.0.22621` | WinUI 3 views, view-models, navigation, Windows integration | all of the above |
| `MovieHouse.Shell` | C++ (MSVC) | `IExplorerCommand` COM server for the Windows 11 context menu | none; talks to the app over a named pipe |
| `MovieHouse.Core.Tests` | `net10.0` | Unit tests: preset resolution, argument building, progress parsing, queue state machine | Core, FFmpeg |
| `MovieHouse.Media.Tests` | `net10.0` | Fixture-suite integration tests: every format probes, plays (headless mpv) and converts | all non-UI |
| `MovieHouse.App.UITests` | `net10.0-windows` | WinAppDriver/FlaUI smoke tests, accessibility scans | App |

**Rule:** only `MovieHouse.App`, `MovieHouse.Playback.Mpv` and `MovieHouse.Shell` may reference Windows APIs. An analyzer in CI fails the
build if `MovieHouse.Core` or `MovieHouse.Media.FFmpeg` references `Windows.*` or `Microsoft.UI.*`.

## Technology choices

| Area | Choice | Why | Checked |
| --- | --- | --- | --- |
| Runtime | **.NET 10 LTS** | .NET 8 support ended 10 Nov 2026. .NET 10 is supported to 14 Nov 2028. .NET 11 (STS, shipped 10 Nov 2026) also ends 14 Nov 2028, so it buys nothing. | [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) |
| UI | **WinUI 3, Windows App SDK 2.7** (stable, 17 Nov 2026) + CommunityToolkit.Mvvm | Native Fluent look, Mica, accessibility. The WinUI quickstart now uses the .NET 10 SDK. | [WinAppSDK on NuGet](https://www.nuget.org/packages/Microsoft.WindowsAppSDK/), [start here](https://learn.microsoft.com/en-us/windows/apps/get-started/start-here) |
| Playback | **libmpv through the D3D11 render API** (new in mpv 0.42.0, 5 Nov 2026) into a `SwapChainPanel` **(spike)** | Best HDR tone mapping and subtitle rendering; the same FFmpeg underneath as the converter. The render API is mpv's recommended embedding path over `wid`. | [render.h](https://github.com/mpv-player/mpv/blob/master/include/mpv/render.h), [render_d3d11.h](https://github.com/mpv-player/mpv/blob/master/include/mpv/render_d3d11.h) |
| Playback fallback 1 | libmpv OpenGL render API through ANGLE | Proven route ([Richasy/mpv-winui](https://github.com/Richasy/mpv-winui) uses it), but extra interop and hardware-decoding caveats on Windows | [render_gl.h](https://github.com/mpv-player/mpv/blob/master/include/mpv/render_gl.h) |
| Playback fallback 2 | LibVLCSharp.WinUI 3.10.2 (LGPL, targets net10.0) | Easiest to embed; weaker HDR and ASS rendering | [NuGet](https://www.nuget.org/packages/LibVLCSharp.WinUI) |
| Conversion | **`ffmpeg.exe` / `ffprobe.exe` child processes** | Isolation, simple upgrades, the brief's direction | [ffmpeg docs](https://ffmpeg.org/ffmpeg.html) |
| Job store | **SQLite** (Microsoft.Data.Sqlite), WAL mode | Crash-safe queue with no server | — |
| Packaging | **MSIX** (signed when a certificate exists) + portable zip | Package identity is required for the Windows 11 context menu and file associations. Unpackaged apps lose both. | [Explorer integration](https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/integrate-packaged-app-with-file-explorer), [unpackaged limits](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/deploy-unpackaged-apps) |

### Why libmpv, and why the spike matters

libmpv and LibVLC both read everything FFmpeg can demux. libmpv wins on what users see: libplacebo-based HDR
tone mapping, exact ASS subtitle styling, PGS and VobSub, and frame-exact seeking. It is also scriptable through
properties, which keeps `MovieHouse.Playback.Mpv` small.

The risk is embedding. The D3D11 render backend is weeks old, and no maintained WinUI 3 project uses it yet. Movie House
passes its own `ID3D11Device` to mpv, gets frames rendered into a texture it owns, and presents that texture
through a swap chain bound to a `SwapChainPanel`. That is how WinUI expects custom rendering to work, so Movie House controls
composition, overlays and resizing.

**Spike pass criteria:** a 4K HEVC HDR10 file shows its first frame in under 1 s inside a WinUI 3 window, with
hardware decoding, at 60 fps with no tearing, while XAML controls draw on top and the window resizes. Fail → try
fallback 1; fail again → LibVLCSharp, recorded as an ADR.

## Conversion pipeline

```mermaid
sequenceDiagram
  participant UI as App (Home)
  participant Core as Core
  participant P as ffprobe.exe
  participant E as Estimator
  participant Q as JobQueue + SQLite
  participant F as ffmpeg.exe
  UI->>Core: file dropped
  Core->>P: -show_format -show_streams -show_chapters -of json
  P-->>Core: MediaInfo (target < 400 ms)
  Core->>UI: file card + default goal
  Core->>E: goal selected
  E->>F: 3 short sample encodes (about 3 s each)
  F-->>E: bitrate per sample
  E-->>UI: size range + ETA
  UI->>Q: Convert
  Q->>F: encode chunk n with -progress pipe:1 -nostats
  F-->>Q: out_time_us, speed, total_size, progress=continue|end
  Q-->>UI: progress, ETA (smoothed)
  Q->>Q: chunk n committed to SQLite
  Q->>F: concat chunks, mux audio and subtitles
  Q-->>UI: Done: before/after size
```

### Presets are data, the resolver is a pure function

A **goal** (e.g. *Make it smaller*) is a JSON document of intent: target device class, size/quality level, HDR
policy, audio policy, container. The resolver is a pure function `Resolve(MediaInfo, Goal, HardwareInfo) →
EncodePlan`, and `EncodePlan → ffmpeg arguments` is a second pure function. Both are tested with table-driven unit
tests; no FFmpeg is needed. Movie House's presets are written from scratch; HandBrake's preset files are never copied (they
are GPL-2.0).

The ten MVP goals: Make it smaller · Play on my phone · Play on my TV · Share on Discord (10 MB) · Send by email
(25 MB) · Upload to the web · Archive (high-quality AV1) · Keep as is, new container (a remux) · Extract the audio ·
Convert audio (MP3/AAC/FLAC). *Make a GIF* and *Edit-friendly* (ProRes / DNxHR) follow in v1.

### Hardware encoder detection

`ffmpeg -encoders` only says what was compiled in; NVENC loads the driver only when an encode starts. So at first
start, and whenever the GPU driver version changes, Movie House runs a **1-second test encode** of a generated test pattern
(`-f lavfi -i testsrc2`) through each candidate encoder: `h264/hevc/av1_nvenc`, `h264/hevc/av1_qsv`,
`h264/hevc/av1_amf`. The results are cached per driver version. A failure falls back to the software encoder, and
the UI says so in plain words.

### Progress, ETA and pause

- **Progress** comes from `-progress pipe:1 -nostats`: `out_time_us` against the duration, plus `speed` and
  `total_size`. (`out_time_ms` is really microseconds as well; Movie House reads `out_time_us`.)
- **ETA** = remaining media time ÷ exponentially smoothed `speed`. It is hidden until 3 % progress or 5 s, then
  shown as "about".
- **Pause** has two layers:
  1. *Instant pause*: freeze the process. On Windows 11 this uses `NtChangeProcessState`, which resumes the process
     by itself if Movie House dies, so a frozen `ffmpeg.exe` can never be left behind. It is undocumented, so it sits behind
     an interface with a fallback.
  2. *Durable pause, crash recovery and resume after restart*: **chunked encoding**. Video is encoded in chunks of
     about 60 s, cut at source keyframes. Each finished chunk is recorded in SQLite. After a crash, the job restarts
     at the first unfinished chunk. Audio is encoded once as a separate stream (it is fast), and the final mux uses
     the concat demuxer with `-c copy`. Chunking applies to constant-quality modes; target-size jobs (two-pass)
     restart from the beginning, and the UI says so.
- **Cancel** sends `q` on stdin (FFmpeg's graceful stop), then kills the process after 3 s.

### Never touch the original

The output path is always different from the input path; the plan builder enforces this and the tests assert it. FFmpeg
writes to `name.moviehouse-partial.<ext>` in the destination folder, and the file is renamed only when the job succeeds.
Partial files are cleaned up on cancel and at start-up.

### Job states

```mermaid
stateDiagram-v2
  [*] --> Queued
  Queued --> Probing
  Probing --> Running
  Running --> Paused: pause
  Paused --> Running: resume
  Running --> Interrupted: app crash or shutdown
  Interrupted --> Running: next start (from last chunk)
  Running --> Finalizing: last chunk done
  Finalizing --> Done
  Running --> Failed: ffmpeg error
  Running --> Cancelled: cancel
  Failed --> Queued: re-queue
  Cancelled --> Queued: re-queue
  Done --> Queued: convert again
  Done --> [*]
```

## Bundled binaries and licensing

> **Updated by D-012 and D-017:** Movie House builds its own FFmpeg and libmpv from the same recipes, trimmed, with
> libdvdcss kept so encrypted DVDs open (`docs/build/native-builds.md`). The licence decision (GPL-3.0-or-later, D-004) is unchanged.

What was available when the licence was chosen:

| Binary | Source | Licence as built | Size |
| --- | --- | --- | --- |
| `libmpv-2.dll` | [shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake) | **GPLv3**: its FFmpeg is built with `--enable-gpl --enable-version3` (x264, x265, SVT-AV1, libvpx, libvpl/QSV, NVENC, AMF) | about 32 MB |
| `ffmpeg.exe`, `ffprobe.exe` (GPL) | [FFmpeg-Builds](https://github.com/FFmpeg-Builds/FFmpeg-Builds) or [gyan.dev](https://www.gyan.dev/ffmpeg/builds/) | GPL | up to about 206 MB zip (BtbN gpl, win64) |
| `ffmpeg.exe`, `ffprobe.exe` (LGPL) | FFmpeg-Builds lgpl-shared | LGPL; no x264/x265 | about 83 MB zip |

**Finding that affects the licence decision:** there is no prebuilt LGPL libmpv for Windows. mpv is GPLv2+ by
default; an LGPL libmpv needs mpv built with `-Dgpl=false` *and* linked against an LGPL FFmpeg. libmpv is loaded
in-process, so with the available GPL build Movie House itself must be GPL-compatible.

- **Option A (GPL-3.0-or-later, chosen):** GPL libmpv and GPL FFmpeg. Best encoders everywhere. (A custom build
  pipeline turned out to be needed anyway, for D-012.)
- **Option B (MIT):** Movie House must build and maintain its own LGPL libmpv + LGPL FFmpeg in CI (several hours per
  build, a new maintenance burden), and loses x264/x265.

Option A is now clearly cheaper as well as better. Details and per-library obligations go into
`THIRD_PARTY_NOTICES.md` once you choose.

## Test strategy and fixtures

| Layer | What | Where it runs |
| --- | --- | --- |
| Unit | Preset resolver, argument builder, `-progress` parser, ETA smoother, queue state machine, path-safety rules | Every PR, GitHub-hosted Windows runner |
| Fixture integration | For each input format: probe succeeds, headless libmpv decodes the first and a middle frame, and each goal converts it; output re-probed and checked (codec, duration ±0.1 s, streams) | Every PR (software encoders) |
| Hardware | The same suite with NVENC / QSV / AMF | Self-hosted runner with a GPU, nightly; GitHub-hosted runners have no GPU |
| UI | Launch, drop, convert, Done card; Accessibility Insights scan | Every PR (FlaUI) |
| Performance | Cold launch, probe and first-frame budgets | Every PR, fail at > 20 % over budget |

**Fixtures are generated, not committed.** A script uses FFmpeg's `lavfi` sources (`testsrc2`, `sine`, `smptehdbars`)
to create short clips for every container × codec in the brief: MKV, MP4, MOV, AVI, WebM, FLV, TS/M2TS, WMV, MPEG-PS,
3GP, OGG, image sequences; HDR10 metadata; multiple audio tracks; SRT/ASS/PGS/VobSub subtitles; chapters. Unencrypted
DVD and Blu-ray folder fixtures are built the same way where open tools allow it (DVD via `dvdauthor`), and a few
small freely-licensed real-world samples are downloaded and checksum-pinned. The output is cached by script hash in CI.

## Repository layout

```
/src
  MovieHouse.Core/  MovieHouse.Media.FFmpeg/  MovieHouse.Storage.Sqlite/  MovieHouse.Playback.Mpv/  MovieHouse.App/  MovieHouse.Shell/
/tests
  MovieHouse.Core.Tests/  MovieHouse.Media.Tests/  MovieHouse.App.UITests/  fixtures/generate.ps1
/presets        goal JSON files
/third_party    pinned versions and checksums of the native builds
/build/native   FFmpeg and libmpv build recipes (run in GitHub Actions)
/docs           brief, decisions, architecture, research
```

## Open items settled by Phase 1 spikes

1. libmpv D3D11 inside WinUI 3: meets the 1-second first-frame goal? (decides the player)
2. Hardware detection on this PC: test-encode timings for NVENC / QSV / AMF.
3. Chunked encoding: no visible seam at chunk joins with NVENC HEVC in CQ mode (frame-by-frame compare at the joins).

## Sources

- [.NET and .NET Core support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
- [Microsoft.WindowsAppSDK on NuGet](https://www.nuget.org/packages/Microsoft.WindowsAppSDK/) · [Windows App SDK release channels](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/release-channels) · [Start developing Windows apps](https://learn.microsoft.com/en-us/windows/apps/get-started/start-here)
- [Integrate a packaged app with File Explorer](https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/integrate-packaged-app-with-file-explorer) · [Deploy unpackaged apps](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/deploy-unpackaged-apps) · [Packaging overview](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/packaging/)
- mpv: [render.h](https://github.com/mpv-player/mpv/blob/master/include/mpv/render.h) · [render_d3d11.h](https://github.com/mpv-player/mpv/blob/master/include/mpv/render_d3d11.h) · [render_gl.h](https://github.com/mpv-player/mpv/blob/master/include/mpv/render_gl.h) · [Copyright](https://github.com/mpv-player/mpv/blob/master/Copyright) · [client API changes](https://github.com/mpv-player/mpv/blob/master/DOCS/client-api-changes.rst) · [Richasy/mpv-winui](https://github.com/Richasy/mpv-winui)
- Builds: [shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake) ([ffmpeg.cmake](https://github.com/shinchiro/mpv-winbuild-cmake/blob/master/packages/ffmpeg.cmake), [mpv.cmake](https://github.com/shinchiro/mpv-winbuild-cmake/blob/master/packages/mpv.cmake)) · [FFmpeg-Builds](https://github.com/FFmpeg-Builds/FFmpeg-Builds) · [gyan.dev builds](https://www.gyan.dev/ffmpeg/builds/)
- FFmpeg: [ffmpeg documentation](https://ffmpeg.org/ffmpeg.html) · [legal](https://ffmpeg.org/legal.html) · [fftools/ffmpeg.c](https://github.com/FFmpeg/FFmpeg/blob/master/fftools/ffmpeg.c) · [libavcodec/nvenc.c](https://github.com/FFmpeg/FFmpeg/blob/master/libavcodec/nvenc.c)
- [LibVLCSharp](https://github.com/videolan/libvlcsharp) · [LibVLCSharp.WinUI on NuGet](https://www.nuget.org/packages/LibVLCSharp.WinUI)
- Process suspension: [SuspendThread](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-suspendthread) · [NtSuspendProcess](https://ntdoc.m417z.com/ntsuspendprocess) · [NtChangeProcessState](https://ntdoc.m417z.com/ntchangeprocessstate)
