# SK6 / SK6W WS2812B LED Serial Protocol & Android Integration

| Item | Details |
| :--- | :--- |
| **Target Hardware** | SUNTEK SK6 (Android `/dev/ttyS1`) &amp; SK6W (Windows/Linux `COMn` / `/dev/ttyUSB*`) |
| **Baud Rate** | `115200 bps, 8N1` (Binary frames, no ASCII newlines) |
| **Android System API** | `SdkApi.getInstance().Hardware().openSerial(...)` ([`android-printer-and-system-guide.md`](./android-printer-and-system-guide.md)) |

---

## 1. Overview

The kiosk bottom LED strip is driven by an STC8G1K08A controller board: the host sends binary frames over UART, and the LED board outputs WS2812B data on pin 8 (`P3.3`).
The current protocol version is `VER = 1`. The firmware ships with a default count of `11` LEDs and accepts `1-1024` LEDs at runtime, so applications should query status after connecting or explicitly configure the installed LED count.

---

## 2. Serial Settings

| Item | Value |
| :--- | :--- |
| **Device node (SK6 Android)** | `/dev/ttyS1` (opened via `SdkApi.getInstance().Hardware().openSerial`) |
| **Device node (SK6W Windows/Linux)** | Assigned USB-UART `COMn` or `/dev/ttyUSB0` |
| **Baud rate** | `115200` |
| **Framing** | `8` data bits, No parity, `1` stop bit, No flow control (`8N1`) |
| **Payload mode** | Raw binary bytes — never ASCII hex text or CR/LF |

Wiring: host TX -> MCU pin 5 (P3.0/RXD), host RX -> MCU pin 6 (P3.1/TXD), common GND mandatory, 3.3V powers the MCU. The WS2812B strip uses its own 5V supply sharing common ground with 3.3V.

---

## 3. Frame Layout & CRC16

```text
AA 55 | VER | CMD | LEN | PAYLOAD | CRC16_L | CRC16_H
```

The header is always `AA 55` and `VER` is always `01`. CRC16 (Modbus, polynomial `0xA001`) covers `VER, CMD, LEN, PAYLOAD` only (excluding header and checksum):

```text
crc = 0xFFFF
for byte in VER + CMD + LEN + PAYLOAD:
    crc ^= byte
    repeat 8:
        crc = (crc & 1) ? ((crc >> 1) ^ 0xA001) : (crc >> 1)
send (crc & 0xFF) first, then (crc >> 8)
```

The response command code is `CMD + 0x80`; a normal success reply carries the single payload byte `00`:

```text
AA 55 01 81 01 00 50 60
```

Always validate the full response frame (header, command code, length, status byte, and CRC).

---

## 4. Command Set

| `CMD` | Method | `PAYLOAD` | Purpose |
| :---: | :--- | :--- | :--- |
| `01` | `setStatic` | `R G B BRIGHTNESS` | Set all LEDs to a fixed color (switches to static mode and turns output on) |
| `02` | `setEffect` | `MODE R G B BRIGHTNESS SPEED DIRECTION` | Start a dynamic light effect |
| `03` | `setBrightness` | `BRIGHTNESS` | Adjust brightness (`00`..`FF`) |
| `04` | `setLedCount` | `COUNT_L COUNT_H` (little endian) | Set installed LED count (`1..1024`) |
| `05` | `setSpeed` | `SPEED` | Set dynamic effect speed (`01`..`FF`; e.g., slow `20`, med `80`, fast `C0`) |
| `06` | `setDirection` | `DIRECTION` | `00` forward, `01` reverse, `02` bounce (`MODE 4` requires `02`) |
| `07` | `setPower` | `00` / `01` | Display off / restore |
| `08` | `getStatus` | none | Read current running state (13-byte payload) |
| `09` | `getInfo` | none | Read protocol version, `MAX_COUNT`, and capability flags |
| `0A` | `saveDefault` | none | Save current state as power-on default (writes EEPROM) |
| `0B` | `getDefault` | none | Read saved power-on default |

---

## 5. Color Byte Order & Brightness

The protocol always carries color as **`R G B`** (`00`-`FF`). The firmware converts `R G B` to WS2812B `G R B` order internally — **do not swap channels on the host**.

| Color | `R` | `G` | `B` | Hex |
| :--- | :---: | :---: | :---: | :--- |
| Off | `00` | `00` | `00` | `000000` |
| Red | `FF` | `00` | `00` | `FF0000` |
| Green | `00` | `FF` | `00` | `00FF00` |
| Blue | `00` | `00` | `FF` | `0000FF` |
| Yellow | `FF` | `FF` | `00` | `FFFF00` |
| Purple | `FF` | `00` | `FF` | `FF00FF` |
| Cyan | `00` | `FF` | `FF` | `00FFFF` |
| White | `FF` | `FF` | `FF` | `FFFFFF` |
| Orange | `FF` | `80` | `00` | `FF8000` |

Brightness values: `00` (off), `40` (25%), `80` (50%), `C0` (75%), `FF` (100%).

---

## 6. Verified Command Frames

```text
Set brightness 50%:    AA5501030180F1E8
Set speed 128:         AA550105018011E9
Set forward:           AA5501060100E049
Set reverse:           AA55010601012189
Set bounce:            AA55010601026188
Display off:           AA5501070100B189
Display restore:       AA55010701017049
Query status:          AA5501080027C0
Query info (fw):       AA550109002650
Save power-on default: AA55010A0026A0
Query default:         AA55010B002730
Set 11 LEDs:           AA550104020B00BE00
Set 60 LEDs:           AA550104023C00A830

Static red:            AA55010104FF0000FF8B85
Static green:          AA5501010400FF00FF8BA1
Static blue:           AA550101040000FFFFFA61
Static white 50%:      AA55010104FFFFFF80BBA5
Static white 100%:     AA55010104FFFFFFFFFA45
Static orange 78%:     AA55010104FF8000C8CBBB

MODE 2 rainbow flow:   AA5501020702000000FF80000B74
MODE 3 cyan trail:     AA550102070300FFFFC84000DE7A
MODE 4 rainbow bounce: AA5501020704000000FF8002ECB5
```

- **MODE 2** (one-way rainbow flow): uses the firmware color wheel (`R/G/B` ignored).
- **MODE 3** (single-color fading trail): uses `R/G/B` as the trail base color; supports forward, reverse, and bounce.
- **MODE 4** (rainbow bounce): uses the color wheel; `DIRECTION` must be `02`.

---

## 7. Status & Capability Replies

`getStatus` (`08`) returns a 13-byte payload:

```text
STATUS MODE POWER BRIGHTNESS SPEED DIRECTION COUNT_L COUNT_H R G B PHASE_L PHASE_H
Example: AA5501880D000101FF80000B00FFFFFF0000F831
  -> STATUS=00 MODE=01 POWER=01 BRIGHTNESS=FF SPEED=80 DIRECTION=00 COUNT=11 RGB=FFFFFF PHASE=0000
```

`getInfo` (`09`) returns `STATUS VERSION MAX_COUNT(2B) CAPABILITY`:

```text
Request: AA550109002650
Reply:   AA550189050001000403DA67
  -> STATUS=00 VERSION=01 MAX_COUNT=0x0400(1024) CAPABILITY=03
```

---

## 8. Android Code Example (`SdkApiJar` + `Ws2812bLedFrameBuilder`)

See [`android/sample-android/app/src/main/java/com/suntek/sample/sk6/Ws2812bLedFrameBuilder.java`](../android/sample-android/app/src/main/java/com/suntek/sample/sk6/Ws2812bLedFrameBuilder.java) for the complete frame builder.

```java
SdkApi.newInstance(this); // Allow ~2s for IPC service connection

ApiHardware hw = SdkApi.getInstance().Hardware();
int fd = hw.openSerial("/dev/ttyS1", 115200);

byte[] req = Ws2812bLedFrameBuilder.buildFrame(0x09, new byte[0]); // GET_INFO
hw.writeSerial(fd, req, req.length);
byte[] rsp = new byte[64];
int len = hw.readSerial(fd, rsp, rsp.length);

byte[] color = Ws2812bLedFrameBuilder.buildStaticColorFrame(0xFF, 0x80, 0x00, 0xC8);
hw.writeSerial(fd, color, color.length);

hw.closeSerial(fd);
```

Serialize sends on a single locked queue (one request -> full ACK -> next request) with at least a `500 ms` read timeout.

### Status Error Codes

| Status | Recommended Action |
| :---: | :--- |
| `00` | Success — update local state |
| `01` | Firmware protocol version mismatch |
| `02` | Invalid parameters — fix payload values before retrying |
| `03` | Unsupported command — check firmware version or command code |
| `04` | CRC/framing error — check serial noise and CRC16 calculation |

---

## Support

- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Official Website**: [https://www.suntekai.com](https://www.suntekai.com)
