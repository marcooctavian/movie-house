# Contributing to Movie House

Thanks for helping. Movie House is a Windows 11 media player and converter, licensed GPL-3.0-or-later.

## Before you start

- Look for an existing issue, or open one, so the work is agreed before you write code.
- Read `docs/architecture.md` and the decisions in `docs/decisions.md`.

## Building

Requirements: Windows 11, the .NET 10 SDK. Visual Studio is optional; everything builds with the `dotnet` CLI.
FFmpeg and libmpv are downloaded by the build from the pinned releases in `third_party/versions.json`.

## Pull requests

- One change per pull request, small enough to review in one sitting.
- Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/): `feat:`, `fix:`, `docs:`,
  `build:`, `chore:`, `test:`.
- Add or update tests; CI must pass (build, tests, format).
- User-visible text: short, plain sentences. Errors say what happened and what to do next.
- Accessibility is part of done: keyboard use, screen reader names, high contrast and text scaling.

## Rules that are not negotiable

- **Copy protection: DVD only, through libdvdcss.** Movie House reads CSS-encrypted DVDs through libdvdcss, as built
  by the upstream recipes (D-017). Blu-ray is unencrypted only: no AACS or BD+ code or keys. Write no decryption code
  of your own.
- **No copied code** from projects whose licence or terms don't allow it. In particular, nothing from HandBrake:
  write it yourself.
- **The original file is never changed.** Conversions write a new file.

By contributing you agree that your contribution is licensed under GPL-3.0-or-later.
