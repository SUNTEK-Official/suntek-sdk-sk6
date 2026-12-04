# SK6W Windows ESC/POS Printer C# Sample (`WinSDKDemo`)

Reference WinForms sample project demonstrating USB, Serial (`COM`), Ethernet (`NET`), and Parallel (`LPT`) 80mm ESC/POS printing through `printer.sdk.dll`.

## Prerequisites

1. Download **`suntek-sk6w-printer-sdk-windows-esc-v2.1.5.zip`** from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases).
2. Copy `printer.sdk.dll` from the matching architecture folder (`lib/x64/` or `lib/x86/`) into the application build output directory (`bin/Debug/` or `bin/Release/`).
3. Open `WinSDKDemo.sln` in Visual Studio, select the matching target platform (`x64` or `x86`), and build.

## Integration Guide

See [`../../docs/windows-printer-driver-and-sdk.md`](../../docs/windows-printer-driver-and-sdk.md) for the complete `printer.sdk.dll` API reference and Windows USB Spooler troubleshooting notes.
