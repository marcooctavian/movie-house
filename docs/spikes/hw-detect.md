# Spike: hardware encoder detection

> Phase 1 spike, 3 Dec 2026. Code: `spikes/HwDetect` (throwaway). Run: `dotnet run -c Release -- <ffmpeg.exe>`.

**Result: it works.** A 1-second 1080p test-pattern encode per encoder tells reliably which hardware encoders this PC
can use. `-encoders` alone is not enough: all nine encoders are compiled in, but only four work here.

## This PC (Intel HD Graphics 630 + AMD Radeon RX Vega M GH, no NVIDIA)

| Encoder | Compiled in | Works | Time (cold / warm) | Reason when it fails |
| --- | --- | --- | --- | --- |
| h264_nvenc | yes | no | 328 / 239 ms | `Cannot load nvcuda.dll` (no NVIDIA driver) |
| hevc_nvenc | yes | no | 779 / 244 ms | same |
| av1_nvenc | yes | no | 368 / 786 ms | same |
| h264_qsv | yes | **yes** | 2172 / 2154 ms | |
| hevc_qsv | yes | **yes** | 2798 / 2960 ms | |
| av1_qsv | yes | no | 1506 / 1852 ms | `This version of runtime doesn't support AV1 encoding` (7th-gen Intel GPU) |
| h264_amf | yes | **yes** | 2535 / 1740 ms | |
| hevc_amf | yes | **yes** | 1298 / 1532 ms | |
| av1_amf | yes | no | 1078 / 724 ms | `CreateComponent(AMFVideoEncoderHW_AV1) failed with error 11` (Vega has no AV1 encoder) |

Times include starting `ffmpeg.exe`. Run one after another, the nine tests take about 14 s; **run in parallel they take
4.5 s**.

## What Movie House does with this

- Run all candidate tests **in parallel, in the background**, on first start and whenever a GPU driver version changes.
  The UI never waits: until results arrive, goals use the software encoder and the size estimate says so.
- Cache results per GPU name and driver version in the settings store.
- When several work (as here: Quick Sync and AMF), prefer by codec: NVENC, then Quick Sync, then AMF. Measured
  throughput per encoder is a v1 refinement.
- Keep the first error line of each failure for the diagnostics page, so "why isn't my GPU used?" has a plain answer.
- NVENC is still untested on real hardware: the nightly GPU runner (D-008) needs an NVIDIA card.
