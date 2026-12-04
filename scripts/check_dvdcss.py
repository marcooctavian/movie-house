"""Fail unless the build contains libdvdcss, so Movie House can read CSS-encrypted DVDs.

Usage: python scripts/check_dvdcss.py <zip-or-folder> [<zip-or-folder> ...]

Scans every .dll and .exe (inside zip archives too) for libdvdcss's own strings ("DVDCSS_METHOD", the variable that
picks its decryption method). FFmpeg-Builds links libdvdcss statically into libdvdread, which ends up in
avformat-*.dll. Exit code 1 if no binary contains it, because then encrypted DVDs would fail to open
(docs/build/native-builds.md, D-017).
"""
import pathlib
import sys
import zipfile

MARKER = b"DVDCSS_METHOD"
BINARY_SUFFIXES = (".dll", ".exe")


def scan(path, found):
    path = pathlib.Path(path)
    count = 0
    if path.is_dir():
        for file in sorted(path.rglob("*")):
            if file.suffix.lower() in BINARY_SUFFIXES:
                if MARKER in file.read_bytes():
                    found.append(str(file))
                count += 1
    elif path.suffix.lower() == ".zip":
        with zipfile.ZipFile(path) as archive:
            for info in archive.infolist():
                if info.filename.lower().endswith(BINARY_SUFFIXES):
                    if MARKER in archive.read(info):
                        found.append(f"{path}!{info.filename}")
                    count += 1
    else:
        sys.exit(f"Not a folder or zip: {path}")
    return count


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    found = []
    total = sum(scan(arg, found) for arg in sys.argv[1:])
    if total == 0:
        sys.exit("No .dll or .exe files found: nothing was checked.")
    if not found:
        print(f"libdvdcss not found in any of {total} binaries: encrypted DVDs would not open.")
        sys.exit(1)
    print(f"libdvdcss found in {len(found)} of {total} binaries:")
    print("\n".join(found))


if __name__ == "__main__":
    main()
