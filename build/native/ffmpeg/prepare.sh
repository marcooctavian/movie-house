#!/usr/bin/env bash
# Turns a checkout of FFmpeg-Builds (at FFBUILDS_COMMIT) into Movie House's FFmpeg recipe.
# Usage: build/native/ffmpeg/prepare.sh <ffmpeg-builds-dir>
#
# Every change is checked after it is made: if upstream moved the code it edits, this script fails instead of
# silently producing a different build. See docs/build/native-builds.md.
set -euo pipefail

HERE="$(cd "$(dirname "$0")" && pwd)"
# shellcheck source=pins.env
source "$HERE/pins.env"
cd "$1"

fail() { echo "prepare.sh: $*" >&2; exit 1; }

[[ "$(git rev-parse HEAD)" == "$FFBUILDS_COMMIT" ]] || fail "FFmpeg-Builds is not at the pinned commit $FFBUILDS_COMMIT"

# 1. Use upstream's tool images, pinned by digest, whatever repository runs the build.
sed -i 's|^REPO="${GITHUB_REPOSITORY:-ffmpeg-builds/ffmpeg-builds}"$|REPO="ffmpeg-builds/ffmpeg-builds"|' util/vars.sh
grep -qx 'REPO="ffmpeg-builds/ffmpeg-builds"' util/vars.sh || fail "could not pin REPO in util/vars.sh"

sed -i 's|/base-${TARGET}:latest${DOCKER_TAG_SUFFIX:-} AS|/base-${TARGET}@'"$TOOLCHAIN_IMAGE_DIGEST"' AS|' generate.sh
grep -qF "/base-\${TARGET}@$TOOLCHAIN_IMAGE_DIGEST AS" generate.sh || fail "could not pin the toolchain image in generate.sh"

sed -i 's|/base:latest${DOCKER_TAG_SUFFIX:-}"|/base@'"$BASE_IMAGE_DIGEST"'"|' download.sh
grep -qF "/base@$BASE_IMAGE_DIGEST\"" download.sh || fail "could not pin the base image in download.sh"

# 2. Build one FFmpeg commit, not whatever the release branch holds on the day.
sed -i "s|^    cd ffmpeg\$|    cd ffmpeg\n    git checkout --detach $FFMPEG_COMMIT|" build.sh
grep -qx "    git checkout --detach $FFMPEG_COMMIT" build.sh || fail "could not pin the FFmpeg commit in build.sh"
grep -qx "GIT_BRANCH=\"release/$FFMPEG_ADDIN\"" "addins/$FFMPEG_ADDIN.sh" || fail "addin $FFMPEG_ADDIN is not release/$FFMPEG_ADDIN"

# 3. No libdvdcss: remove it, build libdvdread without it, and patch libdvdread so it never loads it at run time.
DVDREAD=scripts.d/50-dvd/40-libdvdread.sh
rm -f scripts.d/50-dvd/30-libdvdcss.sh
sed -i 's|-Dlibdvdcss=enabled|-Dlibdvdcss=disabled|' "$DVDREAD"
grep -q -- '-Dlibdvdcss=disabled' "$DVDREAD" || fail "could not disable libdvdcss in $DVDREAD"
grep -q '^ffbuild_dockerbuild() {$' "$DVDREAD" || fail "ffbuild_dockerbuild not found in $DVDREAD"
{
    sed -n '1,/^ffbuild_dockerbuild() {$/p' "$DVDREAD"
    echo "    # Movie House: never link or load libdvdcss; unencrypted discs only."
    echo "    git apply --verbose <<'MOVIEHOUSE_PATCH'"
    cat "$HERE/patches/libdvdread-no-dvdcss.patch"
    echo "MOVIEHOUSE_PATCH"
    sed -n '/^ffbuild_dockerbuild() {$/,$p' "$DVDREAD" | tail -n +2
} > "$DVDREAD.new"
mv "$DVDREAD.new" "$DVDREAD"
grep -q "Movie House build: no copy-protection support" "$DVDREAD" || fail "could not add the libdvdread patch"
if find scripts.d -iname '*dvdcss*' | grep -q .; then fail "a libdvdcss stage is still present"; fi

# 4. Libraries Movie House does not ship.
while read -r entry; do
    [[ -z "$entry" || "$entry" == \#* ]] && continue
    path="scripts.d/$entry"
    if [[ -d "$path" ]]; then
        scripts=("$path"/*.sh)
    elif [[ -f "$path" ]]; then
        scripts=("$path")
    else
        fail "drop.txt names $entry, which FFmpeg-Builds no longer has"
    fi
    for script in "${scripts[@]}"; do
        printf '\n# Movie House: not built (build/native/ffmpeg/drop.txt).\nffbuild_enabled() {\n    return -1\n}\n' >> "$script"
    done
done < "$HERE/drop.txt"

echo "prepare.sh: FFmpeg-Builds $FFBUILDS_COMMIT prepared for FFmpeg $FFMPEG_COMMIT ($TARGET $VARIANT $FFMPEG_ADDIN)"
