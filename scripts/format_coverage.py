"""Check an FFmpeg build against the formats the Movie House brief requires.

Usage: python scripts/format_coverage.py <path-to-ffmpeg.exe> [output.md]

Reads the build's demuxers, muxers, decoders, encoders and protocols, and writes a markdown table that marks each
required format as present or missing. Exit code 1 if anything required is missing, so CI can run it against Movie House's
own FFmpeg build.
"""
import re
import subprocess
import sys

# (area, what the brief asks for, kind, FFmpeg component names; any one present = covered)
REQUIRED = [
    ("Input container", "MKV", "demuxer", ["matroska"]),
    ("Input container", "MP4 / MOV / 3GP", "demuxer", ["mov"]),
    ("Input container", "AVI", "demuxer", ["avi"]),
    ("Input container", "WebM", "demuxer", ["matroska"]),
    ("Input container", "FLV", "demuxer", ["flv"]),
    ("Input container", "MPEG-TS / M2TS", "demuxer", ["mpegts"]),
    ("Input container", "WMV / ASF", "demuxer", ["asf"]),
    ("Input container", "MPEG-PS / VOB", "demuxer", ["mpeg"]),
    ("Input container", "OGG", "demuxer", ["ogg"]),
    ("Input container", "Image sequences", "demuxer", ["image2"]),
    ("Input container", "DVD-Video (unencrypted)", "demuxer", ["dvdvideo"]),
    ("Input container", "Blu-ray (unencrypted)", "protocol", ["bluray"]),
    ("Video output", "H.264 (software)", "encoder", ["libx264"]),
    ("Video output", "H.265 / HEVC (software)", "encoder", ["libx265"]),
    ("Video output", "AV1 (SVT-AV1)", "encoder", ["libsvtav1"]),
    ("Video output", "VP9", "encoder", ["libvpx-vp9"]),
    ("Video output", "ProRes", "encoder", ["prores_ks", "prores"]),
    ("Video output", "MPEG-2", "encoder", ["mpeg2video"]),
    ("Video output", "GIF", "encoder", ["gif"]),
    ("Video output", "Animated WebP", "encoder", ["libwebp_anim"]),
    ("Hardware encoder", "NVIDIA NVENC H.264 / HEVC / AV1", "encoder", ["h264_nvenc", "hevc_nvenc", "av1_nvenc"]),
    ("Hardware encoder", "Intel Quick Sync H.264 / HEVC / AV1", "encoder", ["h264_qsv", "hevc_qsv", "av1_qsv"]),
    ("Hardware encoder", "AMD AMF H.264 / HEVC / AV1", "encoder", ["h264_amf", "hevc_amf", "av1_amf"]),
    ("Audio output", "AAC", "encoder", ["aac"]),
    ("Audio output", "MP3", "encoder", ["libmp3lame"]),
    ("Audio output", "Opus", "encoder", ["libopus"]),
    ("Audio output", "FLAC", "encoder", ["flac"]),
    ("Audio output", "ALAC", "encoder", ["alac"]),
    ("Audio output", "AC3", "encoder", ["ac3"]),
    ("Audio output", "E-AC3", "encoder", ["eac3"]),
    ("Audio output", "WAV (PCM)", "encoder", ["pcm_s16le"]),
    ("Audio output", "OGG Vorbis", "encoder", ["libvorbis"]),
    ("Output container", "MP4", "muxer", ["mp4"]),
    ("Output container", "MKV", "muxer", ["matroska"]),
    ("Output container", "WebM", "muxer", ["webm"]),
    ("Output container", "MOV", "muxer", ["mov"]),
    ("Output container", "AVI", "muxer", ["avi"]),
    ("Output container", "TS", "muxer", ["mpegts"]),
    ("Output container", "M4A", "muxer", ["ipod"]),
    ("Output container", "MP3", "muxer", ["mp3"]),
    ("Output container", "FLAC", "muxer", ["flac"]),
    ("Output container", "WAV", "muxer", ["wav"]),
    ("Output container", "OGG / Opus", "muxer", ["ogg", "opus"]),
    ("Subtitles", "SRT", "decoder", ["subrip"]),
    ("Subtitles", "ASS / SSA", "decoder", ["ass"]),
    ("Subtitles", "PGS", "decoder", ["pgssub"]),
    ("Subtitles", "VobSub", "decoder", ["dvdsub"]),
    ("Subtitles", "Burn-in (libass filter)", "filter", ["subtitles", "ass"]),
    ("HDR", "Tone mapping (zscale + tonemap)", "filter", ["zscale", "tonemap"]),
    ("HDR", "Tone mapping (libplacebo)", "filter", ["libplacebo"]),
]

# Hardware encoder rows need every listed encoder; other rows need any one.
ALL_REQUIRED_AREAS = {"Hardware encoder", "HDR"}


def run(ffmpeg, *args):
    return subprocess.run([ffmpeg, "-hide_banner", *args], capture_output=True, text=True, errors="replace").stdout


def names(ffmpeg, kind):
    if kind == "protocol":
        out = run(ffmpeg, "-protocols")
        return {line.strip() for line in out.splitlines() if re.fullmatch(r"\s+[a-z0-9_]+", line)}
    flag = {"demuxer": "-demuxers", "muxer": "-muxers", "decoder": "-decoders", "encoder": "-encoders",
            "filter": "-filters"}[kind]
    out = run(ffmpeg, flag)
    found = set()
    for line in out.splitlines():
        if kind in ("demuxer", "muxer"):
            m = re.match(r"\s*[D ][E ]d?\s+(\S+)", line)
            if m:
                found.update(m.group(1).split(","))
        elif kind == "filter":
            m = re.match(r"\s*[T.][S.][C.]?\s+(\S+)\s", line)
            if m:
                found.add(m.group(1))
        else:
            m = re.match(r"\s*[VAS][F.][S.][X.][B.][D.]\s+(\S+)", line)
            if m:
                found.add(m.group(1))
    return found


def main():
    ffmpeg = sys.argv[1]
    out_path = sys.argv[2] if len(sys.argv) > 2 else None
    version = run(ffmpeg, "-version").splitlines()[0]
    cache = {}
    rows, missing = [], 0
    for area, what, kind, comps in REQUIRED:
        have = cache.setdefault(kind, names(ffmpeg, kind))
        present = [c for c in comps if c in have]
        ok = (len(present) == len(comps)) if area in ALL_REQUIRED_AREAS else bool(present)
        missing += not ok
        status = "yes" if ok else ("partial" if present else "**missing**")
        rows.append(f"| {area} | {what} | {kind} | {', '.join(f'`{c}`' for c in comps)} | {status} |")
    md = "\n".join([
        f"Checked build: `{version}`",
        "",
        f"{len(REQUIRED) - missing} of {len(REQUIRED)} required items present.",
        "",
        "| Area | Brief asks for | Kind | FFmpeg component | Present |",
        "| --- | --- | --- | --- | --- |",
        *rows,
    ])
    if out_path:
        with open(out_path, "w", encoding="utf-8") as f:
            f.write(md + "\n")
    print(md)
    sys.exit(1 if missing else 0)


if __name__ == "__main__":
    main()
