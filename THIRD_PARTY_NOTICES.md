# Third-party notices

Movie House is licensed under the GNU General Public License, version 3 or (at your option) any later version. See `LICENSE`.

Movie House bundles the third-party software below. Each component keeps its own licence. Because Movie House's FFmpeg and libmpv
builds include GPL components (x264, x265 and others), the combined program is distributed under GPL-3.0-or-later.

> **Status: draft (Phase 1).** This list follows the planned trimmed builds in `docs/build/native-builds.md`. When the
> first build runs (Phase 2), the build collects each component's licence file from its source into `licenses/` in the
> installer, and this table is checked against those files. Until then, licences are as stated by each project's
> repository.

## Where to get the source

Every binary Movie House ships is built by Movie House's CI from public recipes. For each release, the exact corresponding source
(FFmpeg, mpv and every library below, plus the build recipes and patches) is published as a release asset next to the
binaries at <https://github.com/marcooctavian/movie-house/releases>. Movie House's own source is the repository itself.

## Bundled programs and libraries

| Component | Used for | Licence | Project |
| --- | --- | --- | --- |
| FFmpeg 9.1 (built with `--enable-gpl --enable-version3`) | Probing and conversion (`ffmpeg.exe`, `ffprobe.exe`, shared DLLs) | GPL-3.0-or-later as built (FFmpeg itself is LGPL-2.1-or-later) | https://ffmpeg.org |
| mpv / libmpv | Playback | GPL-2.0-or-later as built (with GPL options) | https://mpv.io |

### Libraries linked into FFmpeg and libmpv

| Component | Used for | Licence | Project |
| --- | --- | --- | --- |
| x264 | H.264 encoding | GPL-2.0-or-later | https://code.videolan.org/videolan/x264 |
| x265 | HEVC encoding | GPL-2.0-or-later | https://bitbucket.org/multicoreware/x265_git |
| SVT-AV1 | AV1 encoding | BSD-3-Clause-Clear + Alliance for Open Media Patent License 1.0 | https://gitlab.com/AOMediaCodec/SVT-AV1 |
| libvpx | VP8/VP9 | BSD-3-Clause | https://chromium.googlesource.com/webm/libvpx |
| dav1d | AV1 decoding | BSD-2-Clause | https://code.videolan.org/videolan/dav1d |
| LAME | MP3 encoding | LGPL-2.0-or-later | https://lame.sourceforge.io |
| Opus | Opus audio | BSD-3-Clause | https://opus-codec.org |
| libogg, libvorbis | OGG Vorbis audio | BSD-3-Clause | https://xiph.org |
| libwebp | WebP images and animated WebP | BSD-3-Clause | https://chromium.googlesource.com/webm/libwebp |
| AMF headers | AMD hardware encoding | MIT | https://github.com/GPUOpen-LibrariesAndSDKs/AMF |
| nv-codec-headers | NVIDIA hardware encoding and decoding | MIT | https://github.com/FFmpeg/nv-codec-headers |
| oneVPL / libvpl | Intel Quick Sync | MIT | https://github.com/intel/libvpl |
| Vulkan headers and loader | GPU processing | Apache-2.0 | https://github.com/KhronosGroup |
| OpenCL headers | GPU filters | Apache-2.0 | https://github.com/KhronosGroup/OpenCL-Headers |
| libass | Subtitle rendering | ISC | https://github.com/libass/libass |
| FreeType | Font rendering | FreeType License (FTL) | https://freetype.org |
| HarfBuzz | Text shaping | MIT | https://github.com/harfbuzz/harfbuzz |
| GNU FriBidi | Bidirectional text | LGPL-2.1-or-later | https://github.com/fribidi/fribidi |
| Fontconfig | Font selection | MIT-style (Fontconfig licence) | https://www.freedesktop.org/wiki/Software/fontconfig/ |
| zimg | Scaling and colour conversion | WTFPL | https://github.com/sekrit-twc/zimg |
| libplacebo | HDR tone mapping, GPU rendering | LGPL-2.1-or-later | https://code.videolan.org/videolan/libplacebo |
| Little CMS (lcms2) | Colour management | MIT | https://www.littlecms.com |
| libdvdread, libdvdnav | DVD input | GPL-2.0-or-later | https://code.videolan.org/videolan |
| libdvdcss | Reading CSS-encrypted DVDs | GPL-2.0-or-later | https://code.videolan.org/videolan/libdvdcss |
| libbluray | Unencrypted Blu-ray input | LGPL-2.1-or-later | https://code.videolan.org/videolan/libbluray |
| libudfread | UDF disc images | LGPL-2.1-or-later | https://code.videolan.org/videolan/libudfread |
| libxml2 | DASH input | MIT | https://gitlab.gnome.org/GNOME/libxml2 |
| libsoxr | Audio resampling | LGPL-2.1-or-later | https://sourceforge.net/projects/soxr/ |
| opencore-amr | AMR audio | Apache-2.0 | https://sourceforge.net/projects/opencore-amr/ |
| libjxl | JPEG XL images | BSD-3-Clause | https://github.com/libjxl/libjxl |
| OpenJPEG | JPEG 2000 | BSD-2-Clause | https://github.com/uclouvain/openjpeg |
| Snappy | HAP video | BSD-3-Clause | https://github.com/google/snappy |
| vid.stab | Video stabilisation | GPL-2.0-or-later | https://github.com/georgmartius/vid.stab |
| libvmaf | Quality measurement | BSD-2-Clause-Patent | https://github.com/Netflix/vmaf |
| davs2 | AVS2 decoding | GPL-2.0-or-later | https://github.com/pkuvcl/davs2 |
| uavs3d | AVS3 decoding | BSD-4-Clause (to verify) | https://github.com/uavs3/uavs3d |
| zlib | Compression | Zlib | https://zlib.net |
| XZ Utils (liblzma) | Compression | 0BSD | https://tukaani.org/xz/ |
| GNU libiconv | Character sets | LGPL-2.1-or-later | https://www.gnu.org/software/libiconv/ |

### Libraries used only by libmpv

| Component | Used for | Licence | Project |
| --- | --- | --- | --- |
| uchardet | Subtitle character-set detection | MPL-1.1 / GPL-2.0-or-later / LGPL-2.1-or-later | https://www.freedesktop.org/wiki/Software/uchardet/ |
| libarchive | Playing from archives | BSD-2-Clause | https://libarchive.org |
| shaderc, glslang, SPIRV-Cross | Shader compilation for the GPU renderer | Apache-2.0 / BSD-3-Clause | https://github.com/KhronosGroup |
| libjpeg-turbo | Screenshots | IJG / BSD-3-Clause / Zlib | https://libjpeg-turbo.org |
| libpng | Screenshots | libpng licence | http://www.libpng.org |

## Not included

- **Blu-ray decryption** (libaacs, libbdplus and their keys) is not included. Movie House reads unencrypted Blu-ray discs only.
- **libfdk_aac** and other `--enable-nonfree` components are not included; they cannot be redistributed with GPL code.
  Movie House uses FFmpeg's own AAC encoder.
- **HandBrake** code and preset files are not included. Movie House's presets are written from scratch.

## .NET packages

The NuGet packages used by Movie House (Windows App SDK, CommunityToolkit.Mvvm, Microsoft.Data.Sqlite and others) are listed with
their licences in `licenses/nuget.md`, generated at build time.

## Codec patents

Copyright licences and patents are separate questions. Some formats Movie House encodes and decodes (for example H.264, HEVC and
AAC) are covered by patents in some countries. Movie House ships source-built encoders and does not include patent licences.
This note is not legal advice; check the rules where you distribute or use Movie House.
