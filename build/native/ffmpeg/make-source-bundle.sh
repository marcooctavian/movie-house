#!/usr/bin/env bash
# Packs the complete corresponding source of a Movie House FFmpeg build (GPL-3.0 section 6): FFmpeg at the pinned
# commit, the source archive of every library the build used, and the build recipe with Movie House's changes.
# Usage: make-source-bundle.sh <prepared-and-built ffmpeg-builds dir> <movie-house repo dir> <output .tar>
set -euo pipefail

FB="$(cd "$1" && pwd)"
REPO="$(cd "$2" && pwd)"
OUT="$3"
# shellcheck source=pins.env
source "$REPO/build/native/ffmpeg/pins.env"

WORK="$(mktemp -d)"
trap 'rm -rf -- "$WORK"' EXIT
ROOT="$WORK/movie-house-ffmpeg-source"
mkdir -p "$ROOT/libraries"

# The library sources the build used, as listed in the Dockerfile generate.sh wrote.
mapfile -t ARCHIVES < <(grep -oE '\.cache/downloads/[A-Za-z0-9._+-]+\.tar\.xz' "$FB/Dockerfile" | sort -u)
(( ${#ARCHIVES[@]} >= 20 )) || { echo "only ${#ARCHIVES[@]} source archives found in the Dockerfile" >&2; exit 1; }
for archive in "${ARCHIVES[@]}"; do
    cp -L "$FB/$archive" "$ROOT/libraries/"
done

# FFmpeg itself.
git clone --quiet --filter=blob:none --no-checkout "$FFMPEG_REPO" "$WORK/ffmpeg"
git -C "$WORK/ffmpeg" archive --format=tar --prefix=ffmpeg/ "$FFMPEG_COMMIT" | xz -T0 > "$ROOT/ffmpeg-$FFMPEG_COMMIT.tar.xz"

# The recipe as built: FFmpeg-Builds after prepare.sh, and Movie House's build files.
tar -C "$FB" --exclude=./.git --exclude=./.cache --exclude=./artifacts --exclude=./ffbuild -cJf "$ROOT/recipe-ffmpeg-builds.tar.xz" .
tar -C "$REPO" -cJf "$ROOT/recipe-movie-house.tar.xz" build/native/ffmpeg scripts/check_no_dvdcss.py .github/workflows/native-ffmpeg.yml

cat > "$ROOT/README.txt" <<EOF
Complete corresponding source for Movie House's FFmpeg build (win64, GPL, shared libraries).

ffmpeg-$FFMPEG_COMMIT.tar.xz     FFmpeg at commit $FFMPEG_COMMIT ($FFMPEG_REPO)
libraries/                      source of each library linked into FFmpeg, as downloaded by FFmpeg-Builds
recipe-ffmpeg-builds.tar.xz     FFmpeg-Builds at $FFBUILDS_COMMIT after Movie House's changes (build/native/ffmpeg/prepare.sh)
recipe-movie-house.tar.xz       Movie House's build files and CI workflow

Build tools: Docker images ghcr.io/ffmpeg-builds/ffmpeg-builds/base@$BASE_IMAGE_DIGEST
and ghcr.io/ffmpeg-builds/ffmpeg-builds/base-win64@$TOOLCHAIN_IMAGE_DIGEST.
To rebuild: unpack recipe-ffmpeg-builds.tar.xz, then run
  QUICKBUILD=1 ./makeimage.sh $TARGET $VARIANT $FFMPEG_ADDIN && ./build.sh $TARGET $VARIANT $FFMPEG_ADDIN
Licence of the build as a whole: GPL-3.0-or-later. Each library keeps its own licence (see its archive).
EOF

tar -C "$WORK" -cf "$OUT" movie-house-ffmpeg-source
echo "make-source-bundle.sh: $OUT with ${#ARCHIVES[@]} library archives"
