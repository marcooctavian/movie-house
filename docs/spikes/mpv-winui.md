# Spike: libmpv inside WinUI 3 (D3D11 render API)

> Phase 1 spike, 3 Dec 2026. Code: `spikes/MpvWinUI` (throwaway). Decides D-003.

**Result: pass, with conditions.** libmpv renders through the new D3D11 render API into a composition swap chain shown
by a WinUI 3 `SwapChainPanel`. Hardware decoding (`d3d11va`) works, XAML draws on top of the video, and the window
resizes without errors. On the GPU that drives the display, a warm open shows the first frame in **0.55 s** with
**no dropped frames**. Getting there needed five settings that Movie House must keep (below).

## Set-up

- Code-only WinUI 3 app (no XAML files), unpackaged, Windows App SDK 2.7.0, .NET 10, built with the `dotnet` CLI only
  (no Visual Studio on the test PC).
- D3D11 device and swap chain through [Vortice.Windows](https://github.com/amerkoleci/Vortice.Windows) 3.8.3 (MIT);
  `ISwapChainPanelNative::SetSwapChain` called through its vtable.
- libmpv `mpv v0.42.0-248-g97f1d5071` (shinchiro build `20261204`, spike only; Movie House ships its own build, D-012).
  `render_d3d11.h` is not in that package; it was taken from mpv at the same commit.
- Render thread: waits on mpv's update callback, renders into the swap chain's back buffer
  (`MPV_RENDER_PARAM_D3D11_FBO`), presents with vsync, reports the swap. Resize happens on the same thread.
- Scripted run: play 9–10 s, resize 1280×720 → 1600×900 → 960×540, capture the window, write timings, exit.
- PC: Intel Core with HD Graphics 630 (drives the display, 59 Hz) + AMD Radeon RX Vega M GH, Windows 11.

## Results (1080p30 H.264, 20 s test pattern)

| Run | GPU for D3D11 device | Open → first frame | Process start → first frame | Frames/s | Dropped | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | AMD (system default) | 2365 ms | 41.9 s | 29.5 | 17 | First ever load of the 123 MB DLL: 32 s, an antivirus scan of a new file |
| 2 | AMD | 2153 ms | 6.1 s | 29.2 | 9 | Before the fixes below |
| 3 | AMD | 2369 ms | 6.1 s | 29.7 | 10 | Fixes applied; shader cache cold |
| 4 | AMD | 1402 ms | 3.0 s | 30.0 | 16 | Shader cache warm |
| 5 | Intel (drives the display) | 811 ms | 2.5 s | 29.9 | 1 | Shader cache cold |
| 6 | **Intel** | **552 ms** | **2.0 s** | **29.9** | **0** | Shader cache warm |

Render errors: 0 in every run. All three window sizes rendered correctly with the XAML overlay on top.

### Where the time went, and the fixes Movie House keeps

| Cost | Size | Fix |
| --- | --- | --- |
| mpv probing the `dxva2-dxgi` and ANGLE interops | 0.69 s | `gpu-hwdec-interop=d3d11va` |
| Shaders recompiled on every start | about 0.6 s | `gpu-shader-cache-dir` in Movie House's local app data |
| mpv guessing a 30 Hz display from our presents | dropped frames | `display-fps-override` = the monitor's refresh rate |
| D3D11 device on a GPU that does not drive the display (hybrid laptop) | +0.85 s and dropped frames from cross-GPU copies | Create the device on the adapter whose output shows the window; move it when the window changes monitor |
| Checking about 25 decoder profiles one by one | 0.98 s on the AMD driver, 0.33 s on Intel (warm runs) | Follows from the previous fix |
| Opening audio (Bluetooth headphones here) | 0.10–0.48 s | Device-dependent; see open items |
| First load of `libmpv-2.dll` after install | 32 s once | Antivirus scan of a new 123 MB file. Installer and first-run warm-up; the trimmed build (D-013) is smaller |

### Against the brief's targets

| Target | Result |
| --- | --- |
| Video plays within 1 s of a drop | **Met** when warm: 0.55 s from open to first frame. Movie House creates libmpv and the render context at start-up, before any drop |
| Window shown within 1 s of launch | **Not yet**: 1.05 s from process start to a ready window in this unoptimised build. Phase 2 adds ReadyToRun and measures again |
| 60 fps, no tearing | **Met** with the conditions below: 4K60 HDR at 60.0 frames/s and 1 drop (Intel, `fast`) or 59.5 and 4 (AMD, default) |
| XAML on top of video, resizing | **Met** |

## 4K60 HDR10 HEVC 10-bit (12 s test pattern, PQ / BT.2020, shown on an SDR display)

| Run | GPU | mpv profile | Open → first frame | Frames/s | Dropped |
| --- | --- | --- | --- | --- | --- |
| 1 | Intel | default | 2318 ms (cold) | 13.4 | 501 |
| 2 | Intel | default | 929 ms | 15.5 | 471 |
| 3 | AMD | default | 1185 ms | **59.5** | 4 |
| 4 | Intel | `fast` | 1142 ms (cold) | 59.9 | 4 |
| 5 | **Intel** | **`fast`** | **611 ms** | **60.0** | **1** |
| 6 | Intel, 1080p30 H.264 | `fast` | 798 ms (cold) | 30.0 | 0 |

Hardware decoding worked in every run (`d3d11va`, 10-bit). HDR was tone-mapped to the SDR display, with the XAML
overlay drawn on top.

**What this shows:**

- The integrated Intel GPU decodes 4K60 HEVC 10-bit fine, but cannot run mpv's default rendering (high-quality
  scaling, HDR peak detection, dithering) at 4K60. The AMD GPU can, even with the cross-GPU copy.
- mpv's `fast` profile brings the Intel GPU to a steady 60 frames/s. It also changes the picture visibly: on this
  synthetic clip the colours are lighter and less saturated than with the default profile. Which result is closer to
  correct needs real HDR footage, not a test pattern.

**What Movie House does (D-015):**

1. Create the D3D11 device on the GPU that shows the window.
2. Start with mpv's default quality. If mpv reports dropped or delayed frames in the first 2 s of playback, step down
   to `fast` for that file and say so in the player's info panel.
3. On hybrid laptops, offer "Use the faster GPU for video" in Settings for people who prefer quality to battery life.
4. Compare default and `fast` tone mapping on real HDR10 samples in the Phase 2 fixture suite before choosing defaults.

## Open items for Phase 2

1. Measure the first-run cost on a clean install with Movie House's own trimmed libmpv.
2. Show the first video frame before the audio device is open (or open audio in parallel), so slow Bluetooth devices
   do not delay the picture.
3. Re-test on an NVIDIA PC (nightly GPU runner).
4. HDR output on an HDR display (`R10G10B10A2` or FP16 swap chain with HDR colour space); this PC's display is SDR.
