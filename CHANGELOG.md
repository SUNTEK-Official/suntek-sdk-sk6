# Changelog

All notable changes to this repository are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Future SK6 and SK6W peripheral integration notes and firmware updates.

## [1.0.0] - 2026-12-04

### Added
- Initial release of the unified **SUNTEK SK6 (Android)** and **SK6W (Windows / Linux)** self-service kiosk SDK and developer documentation.
- Added SK6W 80mm ESC/POS Windows printer driver (`v2025.10.22.01`), ESC-only Windows SDK (`v2.1.5`), Linux CUPS `.deb`/`.rpm` driver (`v3.13.19`), and Windows printer diagnostic utility (`v4.0.7`) to GitHub Releases with `SHA256SUMS.txt`.
- Added pure-English developer guides covering Windows driver/SDK integration and Spooler troubleshooting, Linux CUPS vs. raw ESC/POS printing, Android system SDK + USB/serial printing, and the 80mm ESC/POS command reference (Markdown quick reference + full PDF manual).
- Added SK6 Android system SDK (`SdkApiJar_V1.250915.0914.aar`), Android sample (`com.suntek.sample.sk6`), Windows C# ESC/POS sample (`windows/sample-csharp-esc/`), and WS2812B serial LED strip documentation for both Android and Windows.
