"""Fail if any shipped binary contains libdvdcss, linked in or loaded at run time.

Usage: python scripts/check_no_dvdcss.py <zip-or-folder> [<zip-or-folder> ...]

Scans every .dll and .exe (inside zip archives too) for the text "dvdcss" in any letter case. That catches the
library linked in (its DVDCSS_ functions and messages) and code that would load it later ("libdvdcss-2.dll").
Movie House reads unencrypted discs only (docs/build/native-builds.md, D-012). Exit code 1 on any match.
"""
import pathlib
import re
import sys
import zipfile

PATTERN = re.compile(rb"dvdcss", re.IGNORECASE)
BINARY_SUFFIXES = (".dll", ".exe")


def scan_bytes(name, data, problems):
    hits = {m.group(0) for m in PATTERN.finditer(data)}
    if hits:
        context = sorted({data[max(0, m.start() - 20):m.end() + 20] for m in PATTERN.finditer(data)})[:3]
        problems.append(f"{name}: {len(hits)} kind(s) of match, e.g. {context}")


def scan(path, problems):
    path = pathlib.Path(path)
    count = 0
    if path.is_dir():
        for file in sorted(path.rglob("*")):
            if file.suffix.lower() in BINARY_SUFFIXES:
                scan_bytes(str(file), file.read_bytes(), problems)
                count += 1
    elif path.suffix.lower() == ".zip":
        with zipfile.ZipFile(path) as archive:
            for info in archive.infolist():
                if info.filename.lower().endswith(BINARY_SUFFIXES):
                    scan_bytes(f"{path}!{info.filename}", archive.read(info), problems)
                    count += 1
    else:
        sys.exit(f"Not a folder or zip: {path}")
    return count


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    problems = []
    total = sum(scan(arg, problems) for arg in sys.argv[1:])
    if total == 0:
        sys.exit("No .dll or .exe files found: nothing was checked.")
    if problems:
        print(f"libdvdcss found in {len(problems)} of {total} binaries:")
        print("\n".join(problems))
        sys.exit(1)
    print(f"No libdvdcss in {total} binaries.")


if __name__ == "__main__":
    main()
