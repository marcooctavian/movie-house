# Movie House: technology fact check (verified 2026-12-03)

I opened every source listed. Items marked **UNVERIFIED** or **INFERENCE** are not stated outright by a primary source.

## 1. .NET support lifecycle
- **.NET 8 (LTS):** support ended on **10 November 2026**, and the page lists it as out of support. Its last patch was 8.0.34.
- **.NET 10 (LTS):** released 11 November 2025. The latest patch is 10.0.15 and support ends on **14 November 2028**.
- **.NET 11 (STS) has shipped.** It was released on 10 November 2026 (11.0.0) and support ends on **14 November 2028**, the same day as .NET 10.
- .NET 9 (STS) support also ended on 10 November 2026.
- Takeaway: target .NET 10. It is the only LTS release still in support, and it lasts as long as .NET 11.
- Source: https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core

## 2. Windows App SDK
- **Current stable version is 2.7.0** (released 17 November 2026). This is the 2.x line, now on SemVer. 2.0 shipped on 29 April 2026 and is the "Current" release, serviced until 29 April 2027. 1.8 is in maintenance and its servicing ended 24 September 2026. 2.7.1-experimental shipped on 1 December 2026.
  - https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/release-channels
  - https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/release-notes/windows-app-sdk-2-0
  - https://www.nuget.org/packages/Microsoft.WindowsAppSDK/
- **.NET 10:** Microsoft's own WinUI quickstart installs the .NET 10 SDK ("Use .NET SDK 10 or later") and uses Visual Studio 2026. The TFM docs use `net10.0-windows10.0.xxxxx.0` as the primary example. The unpackaged deployment guide only says ".NET 6 or later is required".
  - **UNVERIFIED:** I found no formal WinAppSDK/.NET compatibility matrix. The NuGet page lists the package as "native" only.
  - https://learn.microsoft.com/en-us/windows/apps/get-started/start-here
  - https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/winrt-apis-desktop-apps
- **Supported OS:** WinAppSDK 2 supports Windows 10 1809 and later, plus Windows 11 21H2 through 26H2.
  - https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/support
- **Packaged vs unpackaged (official guidance):** WinUI 3 apps are packaged by default. For an "ISV shipping a direct download with own installer", Microsoft recommends **packaging with external location** (a sparse package). Unpackaged is recommended for "internal tool or developer utility". Unpackaged apps have no package identity, so they lose background tasks, push notifications, share target, **custom context menu extensions**, manifest-based file/protocol associations and startup tasks. Local app notifications still work unpackaged.
  - Unpackaged framework-dependent apps set `<WindowsPackageType>None</WindowsPackageType>`, which turns on the Bootstrapper auto-initializer. They must also install the runtime (`WindowsAppRuntimeInstall.exe --quiet`) or ship self-contained.
  - https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/packaging/
  - https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/modernize-packaged-apps
  - https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/deploy-unpackaged-apps
- **Windows 11 Explorer context menu:** the extension must implement `IExplorerCommand` in a **native COM DLL** (Microsoft says "C++ is the usual choice").
  - The manifest registers it in two places: `com:Extension windows.comServer` (SurrogateServer) and `desktop4:FileExplorerContextMenus` with `desktop5:ItemType`/`Verb`.
  - It needs package identity, from full MSIX or from a sparse package. The sparse route uses `uap10:AllowExternalContent`, `TrustLevel="mediumIL"`, `RuntimeBehavior="win32App"` and `runFullTrust`.
  - The DLL architecture must match Explorer's. Menu-building methods must be fast; slow work belongs in `Invoke`.
  - Sparse packages need Windows 10 2004 (build 19041) or later.
  - https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/integrate-packaged-app-with-file-explorer

## 3. Embedding libmpv in WinUI 3
- **Render API backends (mpv master):** three are defined: `MPV_RENDER_API_TYPE_OPENGL`, `MPV_RENDER_API_TYPE_D3D11` and `MPV_RENDER_API_TYPE_SW`. The header calls the software renderer "extremely simple (but slow)" and says "You probably don't want to use this."
  - render.h says embedding with the `wid` option is possible, but "using the render API is recommended, because window embedding can cause various issues".
  - Threading rules: render on a separate thread, never call render functions from the wakeup/update callbacks, and only one `mpv_render_*` call may run at a time.
  - https://github.com/mpv-player/mpv/blob/master/include/mpv/render.h
- **D3D11 backend (render_d3d11.h):** you pass your own `ID3D11Device` (`MPV_RENDER_PARAM_D3D11_INIT_PARAMS`). mpv renders into an app-owned `ID3D11Texture2D` (`MPV_RENDER_PARAM_D3D11_FBO`).
  - The caller is "responsible for creating and presenting the texture", for example through a DXGI swap chain. That fits a WinUI `SwapChainPanel`, which is my inference.
  - Texture requirements: RENDER_TARGET bind, DEFAULT usage, no MSAA, no arrays, no mips. Allowed formats are BGRA8, RGBA8, R10G10B10A2 or RGBA16F; sRGB formats are not supported.
  - mpv uses the immediate context and does not restore its state.
  - d3d11va hardware decoding needs a device that is *not* `SINGLETHREADED`; with a single-threaded device only copy-back modes work.
  - https://github.com/mpv-player/mpv/blob/master/include/mpv/render_d3d11.h
- **Version history:** the D3D11 render API arrived in **mpv 0.42.0 (client API 2.6)**, which is the latest release (5 November 2026). `MPV_RENDER_PARAM_RENDERER` (`gpu-next`/`gpu`) and "gpu-next by default" are listed under **0.43.0 (API 2.7)**, which has not been released yet. Today that means a git/master build such as shinchiro's.
  - https://github.com/mpv-player/mpv/blob/master/DOCS/client-api-changes.rst
  - https://api.github.com/repos/mpv-player/mpv/releases
- **OpenGL backend (render_gl.h):** you supply `get_proc_address`, for example `wglGetProcAddress`. For hardware decoding on Windows, "ANGLE is required (although in theory GL/DX interop could be used)". The header does not name WGL_NV_DX_interop.
  - https://github.com/mpv-player/mpv/blob/master/include/mpv/render_gl.h
- **Existing open-source projects:**
  - **Richasy/mpv-winui** (MIT, 11 stars, 6 commits) is a "test project primarily aimed at integrating libmpv into WinUI3". It renders through the OpenGL backend and converts to DirectX for a SwapChainPanel. Its core is used in Richasy/Bili.Copilot. It predates the D3D11 API. https://github.com/Richasy/mpv-winui
  - **Dixeran/mpv-uwp** (archived 4 June 2022) targets UWP and needed a *patched* mpv to get a D3D11 swapchain into a SwapChainPanel. The official D3D11 render API now makes that patch unnecessary. https://github.com/Dixeran/mpv-uwp
  - **mpv.net** is GPL-2.0, but from its GitHub page I could not confirm the UI framework or embedding method. **UNVERIFIED**. https://github.com/mpvnet-player/mpv.net
  - **NickvisionApps/MPVSharp** provides C# bindings only and does not mention WinUI. https://github.com/NickvisionApps/MPVSharp/blob/main/README.md
  - I found **no maintained WinUI 3 project that uses the new D3D11 render API**.

## 4. Windows builds of mpv/libmpv and FFmpeg
- **shinchiro/mpv-winbuild-cmake** publishes daily GitHub releases; the newest is `20261204`. Each release has `mpv-*`, `mpv-dev-*` and `ffmpeg-*` 7z archives for x86_64, x86_64-v3, i686 and aarch64.
  - `mpv-dev` contains **libmpv-2.dll** plus `libmpv.dll.a`, built with `-Dlibmpv=true`.
  - Sizes: mpv-dev-x86_64 is about 32 MB, mpv-x86_64 about 35 MB, ffmpeg-x86_64 about 28 MB.
  - Its FFmpeg is built with `--enable-gpl --enable-version3` and x264, x265, SVT-AV1, libvpx, libvpl (QSV), NVENC (cuda-llvm) and AMF. So **these builds are GPLv3**.
  - mpv.cmake does not pass `-Dgpl=false`, so libmpv is GPL too (inference).
  - The README also points to SourceForge (mpv-player-windows).
  - https://github.com/shinchiro/mpv-winbuild-cmake
  - https://github.com/shinchiro/mpv-winbuild-cmake/releases/tag/20261204
  - https://github.com/shinchiro/mpv-winbuild-cmake/blob/master/packages/ffmpeg.cmake
  - https://github.com/shinchiro/mpv-winbuild-cmake/blob/master/packages/mpv.cmake
- **BtbN FFmpeg-Builds has moved to `FFmpeg-Builds/FFmpeg-Builds`.** The GitHub API redirects `BtbN/FFmpeg-Builds` there.
  - Variants are gpl, lgpl and nonfree, each also as `-shared`. lgpl omits GPL-only libraries ("Most prominently libx264 and libx265"). nonfree adds fdk-aac.
  - Package scripts include x264, x265, svtav1, libvpx, aom, rav1e, vvenc, ffnvcodec (NVENC), onevpl (QSV) and amf.
  - Win64 sizes (zip, 2026-12-03 "latest"): master gpl 206 MB, lgpl 180 MB, gpl-shared 92.5 MB, lgpl-shared 83 MB. Release branches n8.1 and n9.1 are similar.
  - https://github.com/FFmpeg-Builds/FFmpeg-Builds
  - https://github.com/FFmpeg-Builds/FFmpeg-Builds/tree/master/scripts.d
  - https://github.com/FFmpeg-Builds/FFmpeg-Builds/releases/tag/latest
- **gyan.dev** builds are essentials, full and full-shared, 64-bit only. "All builds are 64-bit, static and licensed as GPLv3."
  - Essentials has x264, x265 and libvpx; SVT-AV1 is in **full only**. The page lists NVENC/CUDA, AMF and QSV (libvpl) as present in all builds.
  - The latest release is FFmpeg **9.1** (20 November 2026). Essentials is about 35 MB as .7z or 113 MB as .zip. The page does not list sizes for full.
  - **There is no LGPL build from gyan.dev.**
  - https://www.gyan.dev/ffmpeg/builds/

## 5. FFmpeg CLI details and licensing
- **`-progress pipe:1`:** the documentation only says "Send program-friendly progress information to url", written periodically and at the end. The default period is 0.5 s; change it with `-stats_period`. https://ffmpeg.org/ffmpeg.html
  - The fields come from the source (`print_report` in fftools/ffmpeg.c). Each is a `key=value` line, and each block ends with `progress=continue` or `progress=end`:
    - `frame`, `fps`, `stream_X_Y_q`
    - `bitrate`, `total_size`
    - `out_time_us`, `out_time_ms`, `out_time`
    - `dup_frames`, `drop_frames`, `speed`
  - Note: **`out_time_ms` actually prints microseconds**, the same value as `out_time_us`. Values can be `N/A`.
  - https://github.com/FFmpeg/FFmpeg/blob/master/fftools/ffmpeg.c
- **Detecting hardware encoders:**
  - `-encoders` lists *compiled-in* encoders only. `-init_hw_device list` lists hardware device types in the build.
  - In the source, NVENC loads the CUDA/NVENC driver libraries only when the encoder is initialised (`nvenc_load_libraries` in `nvenc_encode_init`), and it errors with "No capable devices found" or "Driver does not support the required nvenc API version". So a listed `h264_nvenc` does not prove a usable GPU.
  - Reliable detection is a tiny test encode, e.g. `-f lavfi -i nullsrc ... -frames:v 1 -c:v h264_nvenc -f null -`. **INFERENCE** from the source. The trac wiki (HWAccelIntro) was blocked by bot protection, so I could not check it.
  - https://github.com/FFmpeg/FFmpeg/blob/master/libavcodec/nvenc.c
- **Licensing:**
  - FFmpeg is LGPL 2.1+, but optional GPL parts exist, and "If those parts get used the GPL applies to all of FFmpeg".
  - The LGPL checklist requires:
    - building **without `--enable-gpl` and without `--enable-nonfree`**
    - dynamic linking (DLLs)
    - shipping the exact corresponding source
    - no GPL libraries such as libx264
  - legal.html does not itself define `--enable-nonfree` as "unredistributable". That wording comes from FFmpeg's configure, which I did not re-check (**UNVERIFIED** here).
  - The page warns about patents and MPEG LA.
  - Architecture note: Movie House runs ffmpeg.exe as a separate process rather than linking it. legal.html does not address whether that avoids GPL obligations for the app. **Get legal advice**; at minimum, ship a GPL build's source and licence.
  - https://ffmpeg.org/legal.html

## 6. libmpv licensing
- mpv is "GPL version 2 or later" by default. Building with `-Dgpl=false` leaves out the GPL-only files, and the result can be LGPLv2.1+. "The intended use for LGPL mode is with libmpv."
- Features lost in LGPL mode are mostly non-Windows ones: X11, VDPAU, OSS, JACK, DVD/CDDA/DVB, CACA and the legacy Direct3D VO.
- The document warns that linked libraries (e.g. a GPL FFmpeg) still affect the final licence.
- shinchiro's libmpv is effectively a **GPL** build (see section 4). An LGPL libmpv means building it yourself against an LGPL FFmpeg.
- https://github.com/mpv-player/mpv/blob/master/Copyright

## 7. LibVLC / LibVLCSharp
- VLC (the app) is GPLv2+. **libVLC is LGPLv2+**, which "allows embedding the engine in 3rd party applications". https://github.com/videolan/vlc/blob/master/README.md
- LibVLCSharp is "released under the LGPLv2.1 and is also available under a commercial license". Its supported platforms include "WinUI 3 (Windows App SDK)". https://github.com/videolan/libvlcsharp
- The **LibVLCSharp.WinUI** NuGet package is at stable 3.10.2 (13 October 2026), licensed LGPL-2.1-or-later. It targets net6.0, net8.0, net9.0 and net10.0 on Windows (10.0.17763 or 10.0.19041). https://www.nuget.org/packages/LibVLCSharp.WinUI
- **UNVERIFIED:** code.videolan.org (including WinUI issue #347) was blocked by bot protection, so I could not check known WinUI rendering limitations.

## 8. Pausing ffmpeg.exe on Windows
- **ffmpeg has no pause key.** From source, the stdin keys are `?`, `+`, `-`, `c`, `C`, `h`, `q` and `s`.
  - `q` (quit) is the documented graceful stop. Stdin interaction is on by default, and ffmpeg polls a redirected stdin pipe with `PeekNamedPipe`.
  - Ctrl+C and Ctrl+Break are handled as SIGINT.
  - Use `-nostdin` only if you will not send `q`.
  - https://github.com/FFmpeg/FFmpeg/blob/master/fftools/ffmpeg.c
  - https://ffmpeg.org/ffmpeg.html
- **NtSuspendProcess / NtResumeProcess:** these are undocumented ntdll exports that need `PROCESS_SUSPEND_RESUME`.
  - phnt/NtDoc: they suspend threads "one-by-one and is, therefore, prone to race conditions". It is "not an atomic snapshot ... can stop a thread while it owns a lock". Calls must be balanced, and the header recommends `NtCreateProcessStateChange` instead.
  - https://ntdoc.m417z.com/ntsuspendprocess
- **NtChangeProcessState (Windows 11+):** suspend and resume go through a state-change object. When its handle closes, the system "automatically undoes" the suspension, so it cannot leak a frozen process. It is also undocumented.
  - https://ntdoc.m417z.com/ntchangeprocessstate
- **Documented alternative:** enumerate the threads and call `SuspendThread`/`ResumeThread`. Microsoft says this API is "primarily designed for use by debuggers. It is not intended to be used for thread synchronization", and it can deadlock if a suspended thread holds a lock.
  - https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-suspendthread
- PsSuspend (Sysinternals) uses the same idea, suspending to free CPU, disk or network. Its page does not describe the mechanism. https://learn.microsoft.com/en-us/sysinternals/downloads/pssuspend
- **Caveats (INFERENCE):**
  - Hardware encoders (NVENC/QSV/AMF) keep their driver sessions open while suspended.
  - Wall-clock based fields in `-progress`, such as `speed`, will be skewed after a resume.
  - Network inputs or outputs may time out.
  - The app must resume before it sends `q` or kills the process, and on app exit.
  - A safe design is "pause = suspend", with "cancel = resume, then `q`, then a kill timeout".
