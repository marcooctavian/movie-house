# Native builds: FFmpeg and libmpv

> Phase 1 result. Decision D-012 and D-013 in `docs/decisions.md`.

## Why Movie House builds its own

Movie House cannot ship the prebuilt Windows binaries as they are. Checked on 3 Dec 2026:

| Prebuilt | Pinned build | Problem |
| --- | --- | --- |
| FFmpeg ([FFmpeg-Builds](https://github.com/FFmpeg-Builds/FFmpeg-Builds), GPL shared) | `ffmpeg-n9.1-7-gb19b76de55-win64-gpl-shared-9.1.zip`, tag `autobuild-2026-12-03-12-48`, SHA-256 `f1e4352a…813a` | `scripts.d/50-dvd/40-libdvdread.sh` builds libdvdread with `-Dlibdvdcss=enabled`; `avformat-63.dll` contains libdvdcss (`DVDCSS_METHOD`, `DVDCSS_CACHE` strings) |
| libmpv ([shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake)) | `mpv-dev-x86_64-20261204-git-97f1d50712.7z`, tag `20261204`, SHA-256 `eab23d8f…d201` | `packages/libdvdread.cmake` depends on libdvdcss with `-Dlibdvdcss=enabled`; `libmpv-2.dll` contains it |

libdvdcss decrypts CSS-protected DVDs. Movie House's rule is unencrypted discs only and no code that breaks copy protection
(brief; plan *Licensing and legal*). So Movie House builds both from the same public recipes with libdvdcss removed. Unencrypted
DVD and Blu-ray support stays: libdvdread, libdvdnav and libbluray work without it.

The prebuilt binaries are still fine for throwaway spikes on a developer PC; they are never committed, bundled or published.

## How

| | FFmpeg (`ffmpeg.exe`, `ffprobe.exe`, shared DLLs) | libmpv (`libmpv-2.dll`) |
| --- | --- | --- |
| Recipe | Fork of FFmpeg-Builds, pinned to a commit | Fork of mpv-winbuild-cmake, pinned to a commit |
| Source | FFmpeg release branch `release/9.1` | mpv release tag (0.42.x or later), not git master |
| Change | Delete `30-libdvdcss.sh`; libdvdread with `-Dlibdvdcss=disabled`; trimmed configuration below | Delete `libdvdcss` package; libdvdread with `-Dlibdvdcss=disabled`; mpv options below |
| Runs on | GitHub Actions `ubuntu-latest` (Docker cross-compile, as upstream) | GitHub Actions `ubuntu-latest` (as upstream) |
| Output | Release asset in `marcooctavian/movie-house` with SHA-256, plus the complete corresponding source tarball | Same |
| Rebuilt | On a pin change, by hand-triggered workflow | Same |
| Guard | CI fails if any shipped binary contains the strings `dvdcss` or `DVDCSS_` | Same |

Every app build downloads these assets by URL and SHA-256 from `third_party/versions.json`; nothing is fetched unpinned.

Publishing the source tarballs next to the binaries meets the GPL's requirement to provide corresponding source.

## Trimmed FFmpeg configuration

The upstream GPL build enables about 70 external libraries. Movie House keeps those it uses and drops the rest: smaller
download, smaller attack surface, fewer licences.

| Keep | For |
| --- | --- |
| libx264, libx265, libsvtav1, libvpx | Software encoders (H.264, HEVC, AV1, VP9) |
| libdav1d | Fast AV1 decoding |
| libmp3lame, libopus, libvorbis | Audio encoders (AAC, FLAC, ALAC, AC3, E-AC3, PCM are FFmpeg's own) |
| libwebp | Animated WebP output (v1) |
| amf, ffnvcodec (NVENC/NVDEC), libvpl (Quick Sync), vulkan, opencl, d3d11va, d3d12va | Hardware encode and decode |
| libass, libfreetype, libharfbuzz, libfribidi, fontconfig | Subtitle burn-in |
| libzimg, libplacebo, lcms2 | Scaling, HDR tone mapping, colour management |
| libdvdread, libdvdnav (without libdvdcss), libbluray | Unencrypted DVD and Blu-ray input |
| libxml2 | DASH input |
| libsoxr | High-quality audio resampling |
| libopencore-amrnb/wb | AMR audio in old phone videos (3GP) |
| libjxl, libopenjpeg, libsnappy (HAP) | Image and professional formats people drop in |
| libvidstab, libvmaf | Stabiliser (later), quality compare (v1) |
| libdavs2, libuavs3d | AVS2/AVS3 decoding ("plays anything") |
| zlib, lzma, iconv, schannel | Basics |

| Drop | Why |
| --- | --- |
| libdvdcss | Breaks copy protection |
| libaom, librav1e, libkvazaar, libvvenc, libopenh264, libxvid, libxavs2, libtheora, libtwolame | Encoders Movie House does not use (dav1d decodes AV1; FFmpeg has native MPEG-4 Part 2, MP2 and Theora decoding) |
| avisynth, vapoursynth, frei0r, lv2, librubberband, chromaprint | Scripting and plugin hosts Movie House does not expose |
| sdl2, openal | Only for `ffplay` and device output; Movie House does not ship `ffplay` |
| libzmq, libssh, librist, libsrt, libcurl, gmp | Network protocols beyond HTTP(S) and HLS/DASH (FFmpeg's own, with schannel) |
| libgme, libopenmpt, libaribb24, libaribcaption, liblcevc-dec, liboapv, librsvg | Niche formats; revisit if users ask |

`scripts/format_coverage.py` runs against the trimmed build in CI and fails the build if any format the brief requires
goes missing.

## libmpv options

Same as upstream except: libdvdcss removed; `-Djavascript=disabled`, `-Dlua=disabled` (no user scripts in an embedded
player), `-Dpdf-build=disabled`, `-Dlibcurl=disabled` (FFmpeg handles HTTP). It links its own FFmpeg built with the same
trimmed configuration, so "it plays" and "it converts" agree.

## Cost

Each build is estimated at 1–3 hours on a GitHub-hosted runner (to be measured on the first run), and is cached. The work is a one-off setup in
Phase 2 plus a pin bump when a security fix lands. This replaces "download the prebuilt binaries" in
`docs/architecture.md`.
