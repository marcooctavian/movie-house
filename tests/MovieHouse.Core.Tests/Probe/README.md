Real `ffprobe -print_format json -show_format -show_streams -show_chapters` output for short clips generated with
FFmpeg's test sources (`testsrc2`, `sine`), FFmpeg 9.1:

| File | Clip |
| --- | --- |
| `h264_1080p30.json` | MP4, H.264 1920×1080 30 fps, AAC |
| `hevc10_hdr10_2160p60.json` | MP4, HEVC Main 10 3840×2160 60 fps, HDR10 (PQ, BT.2020), AAC |
| `mkv_multi.json` | MKV, H.264 23.976 fps, AAC 5.1 (eng, "Surround", default), Opus (deu), SRT (eng, forced), 2 chapters |
| `audio_only.json` | MP3, 192 kb/s, title tag |
| `portrait_rot.json` | MP4, H.264 1280×720 with a 90° display rotation |
