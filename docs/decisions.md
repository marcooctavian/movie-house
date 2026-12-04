# Decisions

Each decision records the context, the choice and its consequences. Decisions that are costly to reverse are
confirmed with the owner first.

## D-001: Repository
- **Decision:** Local folder `C:\dev\Movie House` and a public GitHub repository, both confirmed by the owner. The
  license is chosen in Phase 1, after checking which codec builds are bundled.

## D-002: .NET 10 instead of .NET 8 — approved by the owner, 3 Dec 2026
- **Context:** The brief names .NET 8. Its support ended on 10 Nov 2026. .NET 10 (LTS) is supported to 14 Nov 2028;
  .NET 11 (STS) ends on the same date, so it gains nothing.
- **Decision:** Target `net10.0` / `net10.0-windows`, Windows App SDK 2.7.
- **Consequences:** Visual Studio 2026 or the .NET 10 SDK is required to build.

## D-003: Player is libmpv through the D3D11 render API — confirmed by the Phase 1 spike (`docs/spikes/mpv-winui.md`)
- **Context:** libmpv gives the best HDR tone mapping and subtitle rendering, and uses the same FFmpeg as the converter.
  The D3D11 render backend shipped in mpv 0.42.0 (5 Nov 2026) and is not yet used by any maintained WinUI 3 project.
- **Decision:** Render libmpv into a WinUI `SwapChainPanel` through the D3D11 render API. If the spike fails
  (4K HDR first frame in under 1 s, 60 fps, XAML overlays, resizing), try the OpenGL/ANGLE route, then LibVLCSharp.WinUI.
- **Consequences:** `MovieHouse.Playback.Mpv` sits behind `IPlayer`, so the fallback changes one project.

## D-004: Movie House is licensed GPL-3.0-or-later — decided by the owner, 3 Dec 2026
- **Context:** The only prebuilt Windows libmpv (shinchiro) is GPLv3, because its FFmpeg is built with `--enable-gpl
  --enable-version3`. libmpv is loaded in-process. An LGPL libmpv would have to be built by Movie House's CI (`-Dgpl=false`
  against an LGPL FFmpeg), and x264/x265 would be lost.
- **Decision:** GPL-3.0-or-later (option A). Bundle the shinchiro libmpv and a GPL FFmpeg build as published.
- **Consequences:** x264 and x265 ship. Anyone who reuses Movie House's code must use it under GPL too. `LICENSE`
  and `THIRD_PARTY_NOTICES.md` follow, with the exact source location of every bundled binary.

## D-005: Conversion runs as `ffmpeg.exe` child processes, encoded in chunks
- **Decision:** Probe with `ffprobe` JSON; encode with `ffmpeg -progress pipe:1 -nostats`. Video is encoded in about
  60-second chunks cut at keyframes, each recorded in SQLite, so pause, crash recovery and resume after restart lose at
  most one chunk. Instant pause freezes the process (`NtChangeProcessState` on Windows 11). Cancel sends `q`, then kills.
  Target-size (two-pass) jobs are not chunked and restart from the beginning.
- **Consequences:** Phase 1 spike checks for visible seams at chunk joins.

## D-006: Originals are never written
- **Decision:** The output path must differ from the input. FFmpeg writes to `*.moviehouse-partial.*`, renamed only on success.
  A test-harness guard fails any test that opens a fixture source for writing.

## D-007: Package as MSIX plus a portable zip
- **Context:** The Windows 11 Explorer context menu and file associations need package identity.
- **Decision:** MSIX is the main installer (unsigned until a certificate exists); the portable zip has no shell integration.

## D-008: Test fixtures are generated, not committed
- **Decision:** A script generates every container × codec × subtitle fixture from FFmpeg `lavfi` sources, cached in CI by
  script hash. A few small freely licensed real samples are downloaded and checksum-pinned. Hardware-encoder tests run
  nightly on a self-hosted GPU runner, because GitHub-hosted runners have no GPU.

## D-009: No telemetry
- **Decision:** Movie House collects no usage data. Crash reports are written locally, and the user can choose to attach them to
  an issue.

## D-010: Screen mockups approved
- **Decision:** The owner approved the Home, Queue, Player and Advanced settings mockups on 3 Dec 2026
  (https://claude.ai/artifact/CaShRbUoNxbuqAfXegrpdc). The UI is built from them. Elements they show that are not
  in the MVP (the *Make a GIF* goal, *Compare*, *Watch so far*, *Preview 10 seconds*, *Copy command*, PiP, frame
  capture, speed) are built in v1 and hidden until then.

## D-011: MVP narrowed
- **Context:** The first matrix put 97 features in the MVP. The owner asked for a narrower MVP.
- **Decision:** The MVP holds only what the brief's Phase 2 list and definition of done need, plus accessibility.
  66 features remain in the MVP; 31 moved to v1 (list in `research/feature-matrix.md`, "MVP scope"). The 10 MVP
  goals no longer include *Make a GIF* or *Edit-friendly*; *Send by email (25 MB)* and *Keep as is* take their places.

## D-012: Movie House builds its own FFmpeg and libmpv, without libdvdcss
> **Changed by D-017:** libdvdcss is kept. Movie House still builds its own FFmpeg and libmpv (trimmed, D-013).

- **Context:** Both prebuilt Windows builds (FFmpeg-Builds GPL and shinchiro libmpv) statically link libdvdcss, which
  decrypts CSS-protected DVDs. Found on 3 Dec 2026 in their build scripts and in the binaries. Movie House ships no code that
  breaks copy protection.
- **Decision:** Fork both public build recipes, pin them, remove libdvdcss, and build in GitHub Actions. Publish binaries
  and complete corresponding source as release assets. CI fails if any shipped binary contains `dvdcss`.
  Details: `docs/build/native-builds.md`.
- **Consequences:** A one-off build pipeline in Phase 2 (estimated 1–3 h per build, cached). This replaces "use the
  prebuilt binaries" from D-004; the GPL-3.0 licence choice is unaffected. Prebuilt binaries stay allowed for local spikes.

## D-013: Trimmed FFmpeg configuration
- **Decision:** Keep only the external libraries Movie House uses (list in `docs/build/native-builds.md`); drop about 30,
  including unused encoders, plugin hosts, `ffplay` dependencies and extra network protocols.
- **Consequences:** `scripts/format_coverage.py` guards the brief's 50 required formats in CI.

## D-014: Hardware encoders detected by parallel background test encodes
- **Decision:** Per spike (`docs/spikes/hw-detect.md`): test-encode 1 s through every compiled-in hardware encoder, in
  parallel (4.5 s on the Phase 1 PC), never blocking the UI; cache per GPU and driver version; prefer NVENC, then
  Quick Sync, then AMF.

## D-015: Player GPU and rendering quality
- **Context:** Player spike (`docs/spikes/mpv-winui.md`). On a hybrid laptop, a D3D11 device on the GPU that does not
  drive the display adds 0.85 s and dropped frames. The integrated GPU cannot run mpv's default rendering at 4K60 HDR
  (15 frames/s), but runs the `fast` profile at 60.
- **Decision:** Create the device on the GPU that shows the window. Start at default quality; step down to `fast` per
  file when mpv reports dropped frames in the first 2 s. Offer "Use the faster GPU for video" in Settings. Always set
  `gpu-hwdec-interop=d3d11va`, a persistent `gpu-shader-cache-dir`, and `display-fps-override` to the monitor's rate.
  Create libmpv and its render context at app start, so a drop only opens the file.
- **Consequences:** Measured warm open → first frame: 0.55 s (1080p) and 0.61 s (4K60 HDR, `fast`). App launch to
  ready window is 1.05 s before start-up optimisation; Phase 2 measures again with ReadyToRun.

## D-016: The product is called Movie House
- **Decision:** The owner named the product "Movie House" on 3 Dec 2026, replacing the working title "Reel".
- **Consequences:** Docs, planned project names (`MovieHouse.Core`, `MovieHouse.App`, ...), the Explorer verb ("Convert
  with Movie House"), partial-file suffix (`.moviehouse-partial`) and the GitHub repository (`marcooctavian/movie-house`)
  use the new name. `docs/BRIEF.md` keeps the original wording. The local folder `C:\dev\Reel` and the Phase 1
  spike code keep the old name.

## D-017: Keep libdvdcss: Movie House reads CSS-encrypted DVDs — decided by the owner, 4 Dec 2026
- **Context:** D-012 removed libdvdcss so Movie House read unencrypted discs only. The owner needs encrypted DVDs too:
  researching old and defunct videos often means discs that are out of print and exist nowhere else.
- **Decision:** Keep libdvdcss in Movie House's FFmpeg and libmpv builds, as the upstream recipes build it. Movie House
  still builds both itself (pinned, trimmed per D-013, source published). Blu-ray stays unencrypted only: no AACS or
  BD+ keys or libraries. This replaces the brief's "unencrypted DVD" rule for DVDs; `docs/BRIEF.md` is left as written.
- **Consequences:** `prepare.sh` no longer removes or patches libdvdcss and fails if upstream stops building it;
  `scripts/check_dvdcss.py` now fails a build that lacks it. libdvdcss is GPL-2.0-or-later, compatible with
  GPL-3.0-or-later, and is listed in `THIRD_PARTY_NOTICES.md`. Legal risk, noted for the owner (not legal advice):
  in the US, DMCA section 1201 forbids circumventing CSS and, separately, distributing tools that do; Copyright Office
  exemptions cover some research and preservation uses of circumvention but not distribution. A public repository and
  release that ship libdvdcss can draw a takedown notice. The published FFmpeg build (`third_party/versions.json`) has
  no libdvdcss until the next run of **Native build - FFmpeg**.
