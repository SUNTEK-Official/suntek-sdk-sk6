# SK6W Windows Verification Demo (`SUNTEK.Sk6w.Demo`)

Full-featured WinForms verification application covering all **SK6W 80 mm ESC/POS Thermal Receipt Printer** capabilities and **WS2812B Serial LED Strip** controls.

## Features Covered

- **Connection**: USB auto-enumeration (`ListPrinters`), Serial (`COMn`), Ethernet (`NET,IP,9100`), Parallel (`LPTn`), `GetPrinterState`, `PrintSelfTest`, `PrinterInitialize`
- **Text &amp; Typography**: Font A (`12x24`) &amp; Font B (`9x17`), alignment, bold, 1-dot/2-dot underline, inverse white-on-black (`GS B`), 1x–8x width/height scaling, line spacing, character pitch, code pages, international charsets, and GB18030 test
- **Receipts &amp; Page Mode**: 80 mm retail receipt, queue/kitchen ticket with buzzer beep, Page Mode (`576x320` rotated layout), and an all-in-one verification suite
- **Barcodes &amp; 2D Codes**: All 9 1D symbologies (`65`..`73`), `PrintSymbol` QR (`49`) / PDF417 (`48`), and raw ESC/POS `GS ( k` QR via `WriteData`
- **Safe Image Printing &amp; Hardware**: Automatic white-background compositing, proportional scaling (`<= 576 px`, `<= 288 px` for double-width), Floyd-Steinberg dithering, and `128`-row banded `GS v 0` raster printing, plus `FeedLine`, `CutPaper`, `OpenCashDrawer` (Pin 2 / Pin 5), `ESC_Beep`, `DLE EOT 1..4`, and raw HEX sender
- **WS2812B LED Strip**: COM port (`115200 8N1`), `GET_INFO` / `GET_STATUS` / `GET_DEFAULT`, static RGB colors, brightness, dynamic modes `2`/`3`/`4`, LED count, power on/off, and `SAVE_DEFAULT`

## Build & Run on Windows 10 / 11

### Option A: Ready-to-Run Release Package (Recommended)

Download **`suntek-sk6w-windows-demo-v1.1.0.zip`** from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases), extract it locally, and double-click `build-and-run.bat` (compiles automatically with Windows built-in `.NET Framework 4.x csc.exe` — no Visual Studio installation required).

### Option B: Build from Source Tree

1. Download **`suntek-sk6w-printer-sdk-windows-esc-v2.1.5.zip`** from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases).
2. Copy `lib/x64/printer.sdk.dll` and `lib/x86/printer.sdk.dll` into `windows/sample-windows-demo/lib/x64/` and `windows/sample-windows-demo/lib/x86/` respectively.
3. Double-click `build-and-run.bat` (or pass `x86` for 32-bit), or open `SuntekSk6wDemo.sln` in Visual Studio.

## Support

- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Official Website**: [https://www.suntekai.com](https://www.suntekai.com)
