# Changelog

All notable changes to this repository are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Future SK6 and SK6W peripheral integration notes and firmware updates.

## [1.1.0] - 2026-12-04

### Added
- Added the full-featured SK6W Windows WinForms printer and WS2812B LED verification demo under `windows/sample-windows-demo/` (with one-click `build-and-run.bat` and pre-bundled `suntek-sk6w-windows-demo-v1.1.0.zip` in GitHub Releases).
- Added automatic image preprocessing (`<= 576`-dot scaling, white-background compositing, Floyd-Steinberg dithering) and `128`-row banded `GS v 0` raster printing for arbitrary PC images.
- Documented the 80 mm `576`-dot image width limit and `GS v 0` raster command specification in `docs/windows-printer-driver-and-sdk.md` and `docs/esc-pos-quick-reference.md`.

### Changed
- Updated `docs/esc-pos-quick-reference.md` (`GS V m` cut-mode description) and completed the full 47-function `printer.sdk.esc.h` API list in `docs/windows-printer-driver-and-sdk.md`.

## [1.0.0] - 2026-12-04

### Added
- Initial release of the unified **SUNTEK SK6 (Android)** and **SK6W (Windows / Linux)** self-service kiosk SDK and developer documentation.
- Added SK6W 80mm ESC/POS Windows printer driver (`v2025.10.22.01`), ESC-only Windows SDK (`v2.1.5`), Linux CUPS `.deb`/`.rpm` driver (`v3.13.19`), and Windows printer diagnostic utility (`v4.0.7`) to GitHub Releases with `SHA256SUMS.txt`.
- Added pure-English developer guides covering Windows driver/SDK integration and Spooler troubleshooting, Linux CUPS vs. raw ESC/POS printing, Android system SDK + USB/serial printing, and the 80mm ESC/POS command reference (Markdown quick reference + full PDF manual).
- Added SK6 Android system SDK (`SdkApiJar_V1.250915.0914.aar`), Android sample (`com.suntek.sample.sk6`), Windows C# ESC/POS sample (`windows/sample-csharp-esc/`), and WS2812B serial LED strip documentation for both Android and Windows.
