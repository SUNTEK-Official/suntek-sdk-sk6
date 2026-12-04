# LED Control Board - Windows Serial Port Guide

| Item | Details |
| :--- | :--- |
| **Target Hardware** | SUNTEK SK6W (WS2812B Serial RGB LED Strip Controller) |
| **Supported OS** | Windows 10 / 11 (x64 &amp; x86) |
| **Interface / Protocol** | USB-to-Serial `COMn` (`115200 bps, 8N1`, Binary Hex Frames) |
| **Full Protocol Reference** | [`ws2812b-led-serial-protocol.md`](./ws2812b-led-serial-protocol.md) |

On Windows, controlling the LED board requires no dedicated SDK: open the assigned COM port at `115200 8N1` and send the commands as **raw hex bytes** (using any serial terminal such as SSCOM, PuTTY, Tera Term, or your application's `SerialPort` API).

---

## 1. Serial Port Settings

Connect the LED controller board to the Windows motherboard (USB-to-serial adapter), check its `COMn` number in **Device Manager**, and open it with these exact parameters:

```text
Baud rate:    115200
Data bits:    8
Parity:       None
Stop bits:    1
Flow control: None
```

Wiring reference: TX -> P3.0/RXD, RX -> P3.1/TXD, and tie GND to P9 GND (common ground is mandatory). The MCU is powered from 3.3V (pin 2); the WS2812B strip uses its own 5V supply, with all grounds shared.

---

## 2. Sending Commands (Important)

- Set your serial terminal to **HEX send** (hexadecimal transmit) and **HEX display**.
- Send raw binary bytes only — **no spaces, no carriage return (`\r`), and no line feed (`\n`)**. Each frame is one continuous byte sequence.
- For example, transmit `AA55010104FF0000FF8B85` without appending a newline.

A query frame (`GET_INFO` / `GET_STATUS`) only reads information and does not light the LEDs. To illuminate the strip, send a `SET_STATIC` (`CMD=01`) or `SET_EFFECT` (`CMD=02`) frame.

---

## 3. Verified Fixed-Color Commands

Send the following byte sequences in hex:

```text
Red 100%:    AA55010104FF0000FF8B85
Green 100%:  AA5501010400FF00FF8BA1
Blue 100%:   AA550101040000FFFFFA61
White 100%:  AA55010104FFFFFFFFFA45
White 50%:   AA55010104FFFFFF80BBA5
Orange 78%:  AA55010104FF8000C8CBBB
```

The payload format is `R G B BRIGHTNESS` (brightness `00` to `FF`). The firmware converts `R G B` to the WS2812B `G R B` order internally — do **not** swap color channels on the host side. `SET_STATIC` switches to fixed-color mode and turns the output on; brightness `00` turns output off.

Expected reply to a `SET_STATIC` frame:

```text
Send:  AA55010104FFFFFFFFFA45
Reply: AA55018101005060
```

---

## 4. Other Useful Commands

```text
Set LED count to 11:        AA550104020B00BE00
Set LED count to 60:        AA550104023C00A830
Rainbow flow (mode 2):      AA5501020702000000FF80000B74
Cyan trail (mode 3):        AA550102070300FFFFC84000DE7A
Rainbow back-and-forth (4): AA5501020704000000FF8002ECB5
Power off:                  AA5501070100B189
Power on:                   AA55010701017049
Save as power-on default:   AA55010A0026A0
Read info (GET_INFO):       AA550109002650
```

Set the actual number of LEDs installed on the kiosk; the firmware default is `11`.

---

## 5. Frame Format Reference

```text
AA 55 VER CMD LEN PAYLOAD CRC16_L CRC16_H
```

- Header `AA 55`, `VER = 01`.
- CRC16 (Modbus, polynomial `0xA001`) is computed over `VER + CMD + LEN + PAYLOAD`; transmit `CRC16_L` first, then `CRC16_H`.
- Reply `CMD` equals request `CMD + 0x80`; a normal success reply carries the 1-byte payload `00`.

---

## 6. Troubleshooting

| Symptom | Check |
| :--- | :--- |
| No reply / no light | Correct `COM` port; `115200 8N1`; GND connected; MCU has 3.3V |
| Garbage reply | HEX send and HEX display both enabled |
| Command ignored | No spaces, CR, or LF appended to the hex frame |
| Wrong colors | Do not swap R/G/B — firmware handles GRB order internally |

---

## Support

- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Official Website**: [https://www.suntekai.com](https://www.suntekai.com)
