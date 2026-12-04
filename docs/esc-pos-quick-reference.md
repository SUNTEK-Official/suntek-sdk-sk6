# 80 mm ESC/POS Command Quick Reference

| Item | Details |
| :--- | :--- |
| **Target Hardware** | SUNTEK SK6 / SK6W Integrated 80 mm Thermal Receipt Printer |
| **Supported OS** | Windows 10 / 11 (x64 &amp; x86), Linux, Android 11 - 14 |
| **Interface / Protocol** | Raw ESC/POS over USB / Serial / Ethernet Port `9100` |
| **Full Reference Manual** | [`esc-pos-command-reference.pdf`](./esc-pos-command-reference.pdf) (53 pages) |

---

## 1. Overview & Usage Notes

The SK6 and SK6W integrated 80 mm thermal receipt printer implements the standard **ESC/POS** byte-stream protocol. Send these byte sequences directly over:
- **Windows**: `WriteData(hPrinter, buf, len)` in `printer.sdk.dll` (or high-level helpers in [`windows-printer-driver-and-sdk.md`](./windows-printer-driver-and-sdk.md))
- **Linux**: `lp -d suntek-pos80 -o raw` or direct writes to `/dev/usb/lp0`
- **Android**: `UsbDeviceConnection.bulkTransfer(...)` or serial port write

> [!NOTE]
> For non-ASCII text on standard firmware code pages, select a matching code table with `ESC t n` (`1B 74 n`) or encode Chinese text as `GB18030` / `GBK` (code page `936`) when using Simplified Chinese font firmware.

---

## 2. Core Receipt Commands

| Command | ASCII | Hex Bytes | Description &amp; Parameters |
| :--- | :--- | :--- | :--- |
| **Initialize printer** | `ESC @` | `1B 40` | Clears print buffer and resets print modes to power-on defaults |
| **Print &amp; line feed** | `LF` | `0A` | Prints buffered line and advances one line |
| **Print &amp; feed n lines** | `ESC d n` | `1B 64 n` | Prints buffer and feeds `n` lines (`0 <= n <= 255`) |
| **Select alignment** | `ESC a n` | `1B 61 n` | `n = 0`/`48` Left, `1`/`49` Center, `2`/`50` Right (effective at line start) |
| **Select font** | `ESC M n` | `1B 4D n` | `n = 0`/`48` Font A (`12x24`), `1`/`49` Font B (`9x17`) |
| **Emphasized (bold)** | `ESC E n` | `1B 45 n` | `n = 0` Off, `n = 1` On |
| **Character size** | `GS ! n` | `1D 21 n` | Bits 0-2 height (`0..7` -> 1x..8x); bits 4-7 width (`0x00..0x70` -> 1x..8x). Example: `0x11` = 2x width &amp; height |
| **Code page** | `ESC t n` | `1B 74 n` | `0` PC437, `2` PC850, `16` WPC1252, `17` PC866, `18` PC852, `19` PC858 |
| **International charset** | `ESC R n` | `1B 52 n` | `0` USA, `1` France, `2` Germany, `3` UK, `8` Japan, `15` Chinese |
| **Cut paper** | `GS V m` | `1D 56 m` | `m = 0`/`48` One point left uncut, `1`/`49` Partial cut (partial cut only); or `1D 56 42 n` (feed `n` units then partial cut) |
| **Open cash drawer** | `ESC p m t1 t2` | `1B 70 m t1 t2` | `m = 0`/`48` Pin 2, `1`/`49` Pin 5; ON time = `t1 * 2 ms`, OFF time = `t2 * 2 ms` (e.g. `1B 70 00 19 FF`) |

---

## 3. Barcodes & QR Codes

### 3.1 1D Barcode (`GS k`)

```text
Format 1 (NUL-terminated): 1D 6B m d1...dk 00    (0 <= m <= 6)
Format 2 (Length-prefixed): 1D 6B m n d1...dn    (65 <= m <= 73)
```

Common `m` values in Format 2: `65` UPC-A, `67` EAN13, `68` EAN8, `69` CODE39, `72` CODE93, `73` CODE128.
Set height with `GS h n` (`1D 68 n`, default `162`), module width with `GS w n` (`1D 77 n`, `2 <= n <= 6`), and HRI text position with `GS H n` (`1D 48 n`: `0` none, `1` above, `2` below, `3` both).

### 3.2 QR Code (`GS ( k`)

Send the 4-step QR sequence (`cn = 0x31`):

```text
1. Select model (Model 2):       1D 28 6B 04 00 31 41 32 00
2. Set module size (n = 1..16):  1D 28 6B 03 00 31 43 06
3. Set error correction (L/M/Q/H = 30/31/32/33):
                                 1D 28 6B 03 00 31 45 31
4. Store data (pL,pH = len+3):   1D 28 6B pL pH 31 50 30 <data bytes>
5. Print stored symbol:          1D 28 6B 03 00 31 51 30
```

Example printing `"Welcome pos test"` (16 bytes -> `len + 3 = 19 = 0x13`):

```text
1D 28 6B 04 00 31 41 32 00
1D 28 6B 03 00 31 43 03
1D 28 6B 03 00 31 45 30
1D 28 6B 13 00 31 50 30 57 65 6C 63 6F 6D 65 20 70 6F 73 20 74 65 73 74
1D 28 6B 03 00 31 51 30
```

### 3.3 Raster Bit Image (`GS v 0`)

```text
1D 76 30 m xL xH yL yH d1...dk
```

- `m`: `0` Normal (`200x200 DPI`), `1` Double-width, `2` Double-height, `3` Quadruple.
- `xL + xH * 256`: horizontal bytes per row (`<= 72` bytes = `576` dots max on 80 mm paper; MSB first, `1` = black dot, `0` = white).
- `yL + yH * 256`: vertical dot rows (`k = widthBytes * rows`). For tall images, split into `128`-row horizontal bands (`yL = 0x80, yH = 0x00`) to avoid exceeding printer receive buffer limits or printing garbled `?` text.

---

## 4. Real-Time Status Query (`DLE EOT n`)

Send `10 04 n` (`1 <= n <= 4`) and read **1 status byte** back from the printer:

| Query (`10 04 n`) | Purpose | Key Bit Checks (1 = Condition Active) |
| :--- | :--- | :--- |
| `10 04 01` | Printer status | Bit 2 (`0x04`): cash drawer pin status; Bit 3 (`0x08`): offline (`1`) / online (`0`) |
| `10 04 02` | Offline cause | Bit 2 (`0x04`): upper cover open; Bit 3 (`0x08`): feed button pressed; Bit 5 (`0x20`): out of paper; Bit 6 (`0x40`): error condition |
| `10 04 03` | Error status | Bit 3 (`0x08`): auto-cutter error; Bit 5 (`0x20`): unrecoverable error; Bit 6 (`0x40`): print head temp/voltage out of range |
| `10 04 04` | Paper roll sensor | Bits 2-3 (`0x0C`): paper near end; Bits 5-6 (`0x60`): paper roll end (out of paper) |

For the complete 53-page command specification, graphics commands (`GS v 0`, `ESC *`), and page-mode layout commands, open [`esc-pos-command-reference.pdf`](./esc-pos-command-reference.pdf).

---

## Support

- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Official Website**: [https://www.suntekai.com](https://www.suntekai.com)
