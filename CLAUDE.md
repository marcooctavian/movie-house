# Movie House: notes for Claude sessions

Movie House is a Windows 11 media player and converter (WinUI 3, .NET 10, FFmpeg, libmpv). Read before working:

- `docs/BRIEF.md`: the owner's original brief. Never edit it; it keeps the old working title "Reel" on purpose.
- `docs/decisions.md`: decisions D-001 onwards. Record new decisions there; ask the owner only about choices that are
  costly to reverse.
- `docs/architecture.md`, `docs/build/native-builds.md`, `docs/research/feature-matrix.md`.

## Working rules

- **Phases** (brief): stop for the owner's review at the end of each phase (Phase 1 done 3 Dec 2026; Phase 2 = MVP).
- **Pull requests**: one small PR per step, conventional commits (`feat:`, `fix:`, `docs:`, `build:`, `chore:`,
  `test:`), merge commits. The owner allows Claude to merge its own PRs once CI is green.
- **Copy protection** (D-017): DVDs, encrypted or not, through libdvdcss in the native builds;
  `scripts/check_dvdcss.py` fails a build that lacks it. Blu-ray is unencrypted only: no AACS or BD+ code or keys.
  Write no decryption code of your own.
- **Licences**: Movie House is GPL-3.0-or-later. Never copy code or preset files from HandBrake or other projects;
  write it from scratch. No "non-free" FFmpeg parts. New third-party code goes in `THIRD_PARTY_NOTICES.md`.
- **Binaries**: never commit `.dll`/`.exe` files. Native builds come from `build/native/*` via GitHub Actions, and
  the app fetches them by URL and SHA-256 from `third_party/versions.json`.
- **Privacy**: never capture the screen outside Movie House's own window (use `PrintWindow`, not screen copies).

## Layout

- `src/` app projects (`MovieHouse.*`), `tests/` test projects, `presets/` goal JSON.
- `build/native/ffmpeg`, `build/native/mpv`: native build recipes (pins, patches, scripts).
- `scripts/`: repo tools (format coverage, libdvdcss check).
- `spikes/`: throwaway Phase 1 experiments; do not build on them.

## This PC (the owner's development machine)

- Windows 11, no Visual Studio, no Docker, no WSL: build with the `dotnet` CLI; native builds run only in CI.
- Git's system setting `core.autocrlf=true` rewrites line endings on checkout. `.gitattributes` keeps scripts,
  patches and workflows LF. When editing files with Python, read and write bytes (or `newline=''`) so line endings
  stay as they were.
- GPUs: Intel HD 630 (drives the display) and AMD Radeon RX Vega M. No NVIDIA.
