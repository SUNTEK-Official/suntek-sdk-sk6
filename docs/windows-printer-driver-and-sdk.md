# SK6W Windows 80 mm Printer Driver, Troubleshooting & ESC/POS SDK Guide

| Item | Details |
| :--- | :--- |
| **Target Hardware** | SUNTEK SK6W (80 mm Integrated Thermal Receipt Printer) |
| **Supported OS** | Windows 10 / 11 (x64 &amp; x86) |
| **Interface / Protocol** | USB (`USBPRINT`), Serial (`COM`), Ethernet (`9100`), Parallel (`LPT`) — **ESC/POS** |
| **Prebuilt Tools &amp; Drivers** | [GitHub Releases](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases) (`SHA256SUMS.txt` verified) |

---

## 1. Overview & Integration Paths

On **SUNTEK SK6W (Windows)** kiosks, two printing paths are available for the built-in 80 mm thermal receipt printer:

1. **Direct ESC/POS SDK (`printer.sdk.dll` v2.1.5 — Recommended for Kiosk Applications)**:
   Communicates directly with the USB print endpoint (`USBPRINT`), serial COM port, or TCP/IP port `9100` without going through Windows Print Spooler GDI rendering. Gives deterministic receipt formatting, auto-cutter control, cash-drawer kick-out, and real-time cover-open / out-of-paper status polling.
2. **Windows Print Spooler Driver (`v2025.10.22.01`)**:
   Standard Windows printer queue (`Devices and Printers`) for printing from browsers, PDFs, or legacy GDI desktop apps.

> [!IMPORTANT]
> Use the **ESC/POS** SDK (`printer.sdk.dll`) and 80 mm thermal receipt driver for SK6W.

---

## 2. Windows Driver Installation & Spooler Troubleshooting

### Step 1: Install the Windows Receipt Printer Driver

1. Download **`suntek-sk6w-printer-driver-windows-v2025.10.22.zip`** from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases) and verify its SHA-256 checksum.
2. Extract the archive and run `SUNTEK-POS80-Printer-Driver-Setup.exe` as **Administrator**.
3. Power on the printer, connect USB, select **80mm** receipt printer model (`POS-80` / `80C`), and complete the installation.

### Step 2: Fix "Diagnostic Tool Prints, but Windows Native Printing Does Not"

Because diagnostic utilities (`POS Printer Test` / `printer.sdk.dll`) write directly to the USB device path while Notepad, browsers, and "Print Test Page" go through the **Windows Print Spooler**, native printing can silently stall if the Spooler port or bidirectional probe is misconfigured:

1. **Verify the Active `USB00x` Port Binding**:
   - Open **Device Manager &rarr; Universal Serial Bus controllers** and confirm **USB Printing Support** is present without warning icons.
   - Open **Control Panel &rarr; Devices and Printers**, right-click the installed 80 mm printer, select **Printer properties &rarr; Ports**, and check which `USB00x` port is active for this device. Installers often default to `USB001` or `LPT1`, whereas embedded Windows motherboards commonly enumerate the printer on `USB002` or `USB003`. Select the matching `USB00x` port and click **Apply**.
2. **Disable Bidirectional Support (Critical)**:
   - On the same **Ports** tab, **uncheck `Enable bidirectional support`**, click **Apply**, and print a Windows test page. Many 80 mm ESC/POS firmware builds hang Spooler queues when Windows sends continuous IEEE-1284 status polls.
3. **Check for Virtual COM (VCOM) Mode**:
   - If the printer appears under **Ports (COM &amp; LPT)** as a `COMn` port instead of **USB Printing Support**, Windows Spooler cannot use `USB00x`. Either bind the Windows printer queue to that `COMn` port (`115200 bps, 8N1`), switch the printer back to USB Print mode, or connect via `printer.sdk.dll` using `"COMn,115200"`.
4. **Clear Stalled Spooler Jobs &amp; Test Hardware Link**:
   - Cancel pending documents in the print queue (or restart the `Print Spooler` service via `net stop spooler && net start spooler`).
   - Run `POS Printer Test.exe` from `suntek-sk6w-printer-test-tool-windows-v4.0.7.zip` (GitHub Releases) to confirm hardware connectivity.

---

## 3. Windows ESC/POS SDK (`printer.sdk.dll` v2.1.5) Reference

Download **`suntek-sk6w-printer-sdk-windows-esc-v2.1.5.zip`** from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases). C headers are also committed at [`windows/printer-sdk/include/`](../windows/printer-sdk/include/), the minimal WinForms sample at [`windows/sample-csharp-esc/`](../windows/sample-csharp-esc/), and the full-featured SK6W printer + LED verification demo at [`windows/sample-windows-demo/`](../windows/sample-windows-demo/quick-start.md).

### 3.1 Port Connection Strings (`OpenPort`)

| Interface | `setting` Format | Examples | Notes |
| :--- | :--- | :--- | :--- |
| **USB** | `USB,<ModelOrPort>` | `USB,USB001` or `USB,POS-80` | Enumerate connected USB ports with `ListPrinters` |
| **Serial** | `COMn,<baud>` | `COM3,115200` | Standard COM port and baud rate |
| **Ethernet** | `NET,<IP>[,<port>]` | `NET,192.0.2.10` or `NET,192.0.2.10,9100` | Default TCP port is `9100` |
| **Parallel** | `LPTn` | `LPT1` | Legacy parallel port |

### 3.2 Lifecycle & Core Functions (`printersdk.h` &amp; `printer.sdk.esc.h`)

All functions return `0` (`ERROR_CM_SUCCESS`) on success, a negative SDK error code, or a positive Windows system error code (`ReadData` returns byte count `> 0` on success).

#### Handle &amp; Port Management

```c
int PrinterCreator(void** handle, const char* model);
int ReleasePrinter(void* handle);
int ListPrinters(unsigned char* buffer, unsigned int size, unsigned int* needSize);
int ListComPorts(unsigned char* buffer, unsigned int size, unsigned int* needSize);
int OpenPort(void* handle, const TCHAR* setting);
int ClosePort(void* handle);
int WriteData(void* handle, unsigned char* buffer, int size);
int ReadData(void* handle, unsigned char* buffer, unsigned int size);
void SetConnectTimeout(int timeout);
```

`ListPrinters` populates an array of `PRINTERINFO` structs (`ModelName[32]`, `PortNumber[260]`). Call once with `buffer = NULL, size = 0` to obtain `needSize`, allocate `needSize` bytes, and call `ListPrinters` again.

#### Text, Formatting, Barcodes, Images &amp; Hardware Control

```c
int PrinterInitialize(void* hPrinter);
int PrintSelfTest(void* hPrinter);
int SetAlign(void* hPrinter, int align);                              // 0/48=Left, 1/49=Center, 2/50=Right
int SetTextFont(void* hPrinter, int font);                            // 0/48=Font A, 1/49=Font B
int SetTextBold(void* hPrinter, int bold);                            // 0=Off, 1=On
int SetTextLineSpace(void* hPrinter, int lineSpace);                  // 0..255
int SetCodePage(void* hPrinter, int codepage);                        // 0=PC437, 2=PC850, 16=WPC1252, ...
int SetInternationalCharacter(void* hPrinter, int characterSet);      // 0=USA, 1=France, 2=Germany, ...
int PrintText(void* hPrinter, const char* data, int alignment, int textSize);
int PrintTextS(void* hPrinter, const char* data);
int SetRelativeHorizontal(void* hPrinter, int position);
int FeedLine(void* hPrinter, int lines);                              // 0..255
int PrintAndFeedLine(void* hPrinter);
int PrintBarCode(void* hPrinter, int bcType, const char* data, int width, int height, int alignment, int hriPosition);
int PrintSymbol(void* hPrinter, int type, const char* data, int errLevel, int width, int height, int alignment);
int PrintImage(void* hPrinter, const char* imagePath, int scaleMode);
int PrintImageW(void* hPrinter, const wchar_t* imagePathW, int scaleMode);
int CutPaper(void* hPrinter, int cutMode);                            // 0=Full cut, 1=Partial cut
int CutPaperWithDistance(void* hPrinter, int distance);               // 0..255
int OpenCashDrawer(void* hPrinter, int pinMode, int onTime, int ofTime); // pinMode: 0=Pin2, 1=Pin5; units 2 ms
int GetPrinterState(void* hPrinter, unsigned int* printerStatus);
```

Additional advanced functions in `printer.sdk.esc.h`:
- **NV Bitmaps**: `DefineNVImageCompatible` / `DefineNVImageCompatibleW`, `PrintNVImageCompatible`
- **Page Mode**: `SelectPageMode`, `SelectStandardMode`, `SetPrintAreaInPageMode`, `SelectPrintDirectionInPageMode`, `SetAbsolutePrintPosition`, `SetAbsoluteVerticalPrintPositionInPageMode`, `PrintDataInPageMode`, `PrintAndReturnStandardMode`, `CancelPrintDataInPageMode`
- **Black Mark**: `EnableBlackMark`, `GoHomeWithBlackMark`, `SetBlackMarkDistance`, `SetBlackMarkHeight`, `SetBlackMarkAdjust`
- **Other**: `ESC_Beep`, `SetPrintSpeed`, `SetCharacterPitch`, `SetHorizontalAndVerticalMotionUnits`, `PositionNextLabel`, `DefineUserDefinedCharacters`, `DeleteUserDefinedCharacter`, `EnableUserDefinedCharacter`, `FirmwareUpgrade`

#### Key Constants (`PrintText` / `PrintBarCode` / `PrintSymbol` / `PrintImage`)

- **PrintText (`textSize`)**: bitwise OR of width (`0`=1x, `16`=2x, `32`=3x, ..., `112`=8x) and height (`0`=1x, `1`=2x, `2`=3x, ..., `7`=8x). Example: `0x11` (`17`) = 2x width &amp; 2x height.
- **PrintBarCode (`bcType`)**: `65` UPC-A, `66` UPC-E, `67` EAN13, `68` EAN8, `69` CODE39, `70` ITF, `71` CODABAR, `72` CODE93, `73` CODE128. `width`: `1..6`, `height`: `1..255`, `hriPosition`: `0` None, `1` Above, `2` Below, `3` Both.
- **PrintSymbol (`type`)**: `49` QR Code and `48` PDF417 (verified on SK6W `printer.sdk.dll` v2.1.5; see also `101` PDF417, `102` Truncated PDF417, `103` QR Code Model 1, `104` QR Code Model 2 in firmware reference). For QR Code, `errLevel`: `48`=L(7%), `49`=M(15%), `50`=Q(25%), `51`=H(30%).
- **PrintImage (`scaleMode`)**: `0` Normal, `1` Double width, `2` Double height, `3` Quadruple. **80 mm printable width limit**: `576` dots (`72` bytes/row) in Normal/Double-height mode, or `288` dots in Double-width/Quadruple mode.

> [!WARNING]
> **Image Width &amp; Buffer Limit (`PrintImage` / `PrintImageW`)**:
> `PrintImage` / `PrintImageW` does **not** automatically resize oversized images. Passing a wide or tall PC photo directly (width `> 576` px or oversized height) causes the printer firmware to reject the raster header and fall back to text mode, printing meters of `?` characters.
>
> For arbitrary user-selected images, always preprocess in your application before printing:
> 1. Composite transparent PNGs onto a solid **white** background and resize proportionally to `<= 576` px (`<= 288` px if double-width).
> 2. Convert to 1-bit monochrome (threshold or Floyd-Steinberg dithering).
> 3. Transmit via `WriteData` in `128`-row horizontal `GS v 0` (`1D 76 30`) bands (so `yH = 0` and each band stays under ~9.2 KB).

#### `GetPrinterState` Status Bitmask

| Status Value / Bit Mask | Meaning |
| :--- | :--- |
| `status == 0x12` | Printer ready (online, cover closed, paper present, no errors) |
| `(status & 0x04) != 0` | Upper cover open |
| `(status & 0x08) != 0` | Feed button pressed |
| `(status & 0x20) != 0` | Out of paper |
| `(status & 0x40) != 0` | Error condition active |

---

## 4. Error Codes (`printersdk.h`)

| Constant | Value | Description | Recommended Developer Action |
| :--- | :---: | :--- | :--- |
| `ERROR_CM_SUCCESS` | `0` | Operation succeeded | Proceed normally |
| `ERROR_CM_INVALID_PARAMETER` | `-1` | Invalid argument passed | Validate port string, buffer lengths, and parameter ranges |
| `ERROR_CM_INVALID_HANDLE` | `-2` | Invalid or released printer handle | Ensure `PrinterCreator` succeeded and handle was not freed |
| `ERROR_CM_NOT_IMPLEMENTED` | `-3` | Function not supported | Check API availability for the selected interface |
| `ERROR_CM_INSUFFICIENT_MEMORY` | `-4` | Memory allocation failure | Free unused handles or increase buffer size |
| `ERROR_IMAGE_LOAD_FAILED` | `-5` | Failed to load image file | Verify file path exists and read permissions |
| `ERROR_IMAGE_INVALID_FORMAT` | `-6` | Unsupported image format | Convert image to standard BMP, PNG, or JPG |
| `ERROR_IO_INVALID_HANDLE` | `-7` | Invalid I/O handle | Re-call `OpenPort` before sending data |
| `ERROR_IO_OPEN_FAILED` | `-8` | Failed to open communication port | Check cable, port string (`USB00x`/`COMn`), and exclusive locks |
| `ERROR_IO_WRITE_FAILED` | `-9` | Port write failed | Reconnect port and verify printer power |
| `ERROR_IO_WRITE_TIMEOUT` | `-10` | Write operation timed out | Check paper/cover errors or increase timeout |
| `ERROR_IO_READ_FAILED` | `-11` | Port read failed | Verify bidirectional port state and retry |
| `ERROR_IO_READ_TIMEOUT` | `-12` | Read operation timed out | Printer did not respond within timeout window |
| `ERROR_IO_SERIAL_INVALID_BAUDRATE` | `-13` | Unsupported serial baud rate | Use `9600`, `19200`, `38400`, or `115200` |
| `ERROR_IO_SERIAL_INVALID_HANDSHAKE` | `-14` | Invalid serial handshake configuration | Check serial flow control parameters |
| `ERROR_IO_EHTERNET_CONNECT_ABORT` | `-15` | Ethernet connection aborted | Check LAN cable, IP, and port `9100` reachability |
| `ERROR_IO_INVALID_USB_PATH` | `-16` | Invalid USB device path | Re-enumerate ports using `ListPrinters` |
| `ERROR_IO_USB_DEVICE_NOT_FOUND` | `-17` | USB printer device not found | Verify USB power, cable, and Device Manager entry |
| `ERROR_IO_UPDATE_FAIL` | `-18` | Firmware update failed | Re-verify firmware package and connection stability |
| `ERROR_CM_BUFFER_TOO_SMALL` | `-19` | Output buffer too small | Allocate at least `needSize` bytes returned by `ListPrinters` |
| `ERROR_FILE_SEND_FAILE` | `-20` | Failed to transmit file | Verify file readability and open port |
| `ERROR_OPEN_REGISTRY_FAIL` | `-21` | Failed to query Windows registry | Run with standard device access permissions |

---

## 5. Minimal Code Examples

### C# P/Invoke Example (Matches `windows/sample-csharp-esc/`)

```csharp
using System;
using System.Runtime.InteropServices;

class ReceiptSample
{
    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
    static extern int PrinterCreator(ref IntPtr printer, string model);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
    static extern int ReleasePrinter(IntPtr printer);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
    static extern int OpenPort(IntPtr printer, string setting);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
    static extern int ClosePort(IntPtr printer);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    static extern int PrinterInitialize(IntPtr printer);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    static extern int PrintText(IntPtr printer, string data, int alignment, int textSize);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    static extern int PrintSymbol(IntPtr printer, int type, string data, int errLevel, int width, int height, int alignment);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    static extern int CutPaper(IntPtr printer, int cutMode);

    [DllImport("printer.sdk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    static extern int GetPrinterState(IntPtr printer, ref int status);

    static void Main()
    {
        IntPtr printer = IntPtr.Zero;
        PrinterCreator(ref printer, "");
        try
        {
            if (OpenPort(printer, "USB,USB001") != 0)
            {
                Console.WriteLine("Failed to open printer port.");
                return;
            }
            int status = 0;
            if (GetPrinterState(printer, ref status) == 0 && status == 0x12)
            {
                PrinterInitialize(printer);
                PrintText(printer, "SUNTEK SK6W Kiosk\r\n", 1, 0x11);
                PrintSymbol(printer, 49, "https://www.suntekai.com", 49, 6, 6, 1);
                CutPaper(printer, 1);
            }
            ClosePort(printer);
        }
        finally
        {
            ReleasePrinter(printer);
        }
    }
}
```

### C/C++ Example (`printersdk.h` + `printer.sdk.esc.h`)

```cpp
#include "printer.sdk.esc.h"
#include <stdio.h>
#include <tchar.h>

int main(void)
{
    void* hPrinter = NULL;
    if (PrinterCreator(&hPrinter, "") != ERROR_CM_SUCCESS) {
        return -1;
    }
    // Use PortOpen(hPrinter, "USB,USB001") if passing a plain const char* instead of TCHAR
    if (OpenPort(hPrinter, _T("USB,USB001")) == ERROR_CM_SUCCESS) {
        PrinterInitialize(hPrinter);
        PrintText(hPrinter, "SUNTEK SK6W Receipt\r\n", 1, 0);
        CutPaper(hPrinter, 1);
        ClosePort(hPrinter);
    }
    ReleasePrinter(hPrinter);
    return 0;
}
```

---

## Support

- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Official Website**: [https://www.suntekai.com](https://www.suntekai.com)
