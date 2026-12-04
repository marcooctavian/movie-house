# Decisions

Each decision records the context, the choice and its consequences. Decisions that are costly to reverse are
confirmed with the owner first.

## D-001: Repository
- **Decision:** Local folder `C:\dev\Reel` and a public GitHub repository, both confirmed by the owner. The
  license is chosen in Phase 1, after checking which codec builds are bundled.

## D-002: .NET 10 instead of .NET 8 — proposed, needs owner approval
- **Context:** The brief names .NET 8. Its support ended on 10 Nov 2026. .NET 10 (LTS) is supported to 14 Nov 2028;
  .NET 11 (STS) ends on the same date, so it gains nothing.
- **Decision:** Target `net10.0` / `net10.0-windows`, Windows App SDK 2.7.
- **Consequences:** Visual Studio 2026 or the .NET 10 SDK is required to build.

## D-003: Player is libmpv through the D3D11 render API — proposed, decided by the Phase 1 spike
- **Context:** libmpv gives the best HDR tone mapping and subtitle rendering, and uses the same FFmpeg as the converter.
  The D3D11 render backend shipped in mpv 0.42.0 (5 Nov 2026) and is not yet used by any maintained WinUI 3 project.
- **Decision:** Render libmpv into a WinUI `SwapChainPanel` through the D3D11 render API. If the spike fails
  (4K HDR first frame in under 1 s, 60 fps, XAML overlays, resizing), try the OpenGL/ANGLE route, then LibVLCSharp.WinUI.
- **Consequences:** `Reel.Playback.Mpv` sits behind `IPlayer`, so the fallback changes one project.

## D-004: Reel's licence — open, needs owner decision
- **Context:** The only prebuilt Windows libmpv (shinchiro) is GPLv3, because its FFmpeg is built with `--enable-gpl
  --enable-version3`. libmpv is loaded in-process. An LGPL libmpv would have to be built by Reel's CI (`-Dgpl=false`
  against an LGPL FFmpeg), and x264/x265 would be lost.
- **Recommendation:** GPL-3.0-or-later (option A). It is both cheaper and better than MIT (option B).

## D-005: Conversion runs as `ffmpeg.exe` child processes, encoded in chunks
- **Decision:** Probe with `ffprobe` JSON; encode with `ffmpeg -progress pipe:1 -nostats`. Video is encoded in about
  60-second chunks cut at keyframes, each recorded in SQLite, so pause, crash recovery and resume after restart lose at
  most one chunk. Instant pause freezes the process (`NtChangeProcessState` on Windows 11). Cancel sends `q`, then kills.
  Target-size (two-pass) jobs are not chunked and restart from the beginning.
- **Consequences:** Phase 1 spike checks for visible seams at chunk joins.

## D-006: Originals are never written
- **Decision:** The output path must differ from the input. FFmpeg writes to `*.reel-partial.*`, renamed only on success.
  A test-harness guard fails any test that opens a fixture source for writing.

## D-007: Package as MSIX plus a portable zip
- **Context:** The Windows 11 Explorer context menu and file associations need package identity.
- **Decision:** MSIX is the main installer (unsigned until a certificate exists); the portable zip has no shell integration.

## D-008: Test fixtures are generated, not committed
- **Decision:** A script generates every container × codec × subtitle fixture from FFmpeg `lavfi` sources, cached in CI by
  script hash. A few small freely licensed real samples are downloaded and checksum-pinned. Hardware-encoder tests run
  nightly on a self-hosted GPU runner, because GitHub-hosted runners have no GPU.

## D-009: No telemetry
- **Decision:** Reel collects no usage data. Crash reports are written locally, and the user can choose to attach them to
  an issue.
