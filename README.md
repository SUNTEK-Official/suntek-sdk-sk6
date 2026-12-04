<div align="center">
  <a href="https://www.suntekai.com">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/SUNTEK-Official/.github/main/profile/assets/logo-dark.png">
      <source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/SUNTEK-Official/.github/main/profile/assets/logo-light.png">
      <img alt="SUNTEK Technology Co., Ltd." src="https://raw.githubusercontent.com/SUNTEK-Official/.github/main/profile/assets/logo-light.png" height="44">
    </picture>
  </a>

  <h1>SUNTEK SK6 / SK6W Self-Service Kiosk SDK</h1>

  <p>
    <strong>Official Hardware SDK &amp; Developer Kit</strong> &middot; <em>Enjoy Smarter Service</em><br>
    Multi-platform SDK, 80 mm ESC/POS thermal receipt printer drivers, and serial RGB LED control documentation for <strong>SK6</strong> (Android) and <strong>SK6W</strong> (Windows / Linux) self-service kiosks by <strong>SUNTEK Technology Co., Ltd.</strong>
  </p>

  <p>
    <a href="./LICENSE"><img src="https://img.shields.io/badge/License-Commercial_SDK-172A88?style=for-the-badge" alt="License"></a>
    <a href="https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases"><img src="https://img.shields.io/github/v/release/SUNTEK-Official/suntek-sdk-sk6?style=for-the-badge&color=F39800&label=Release" alt="Latest Release"></a>
    <img src="https://img.shields.io/badge/Platforms-Android_%7C_Windows_%7C_Linux-2563EB?style=for-the-badge" alt="Platforms">
    <a href="https://www.suntekai.com/products/compact-self-service-kiosk-sk6/"><img src="https://img.shields.io/badge/Products-SK6_%7C_SK6W-18339F?style=for-the-badge" alt="Official Website"></a>
    <a href="mailto:support@suntekai.com"><img src="https://img.shields.io/badge/Support-support%40suntekai.com-0B1437?style=for-the-badge" alt="Support"></a>
  </p>

  <p>
    <a href="#hardware-showcase--compatibility">Hardware</a> &nbsp;&bull;&nbsp;
    <a href="#architecture--key-capabilities">Architecture</a> &nbsp;&bull;&nbsp;
    <a href="#supported-interfaces--physical-connections">Interfaces</a> &nbsp;&bull;&nbsp;
    <a href="#5-minute-quick-start">Quick Start</a> &nbsp;&bull;&nbsp;
    <a href="#sample-apps--prebuilt-downloads">Downloads</a> &nbsp;&bull;&nbsp;
    <a href="#troubleshooting--faq">FAQ</a> &nbsp;&bull;&nbsp;
    <a href="#documentation-changelog--support">Support</a>
  </p>

  <img src="https://raw.githubusercontent.com/SUNTEK-Official/.github/main/profile/assets/banner-product-family.webp" alt="SUNTEK Commercial Hardware" width="100%">
</div>

---

## Hardware Showcase & Compatibility

<table>
  <tr>
    <td align="center" width="38%">
      <a href="https://www.suntekai.com/products/compact-self-service-kiosk-sk6/">
        <img src="./assets/prod-sk6.webp" alt="SUNTEK SK6 / SK6W" height="150">
      </a>
      <br>
      <strong>SUNTEK SK6 / SK6W</strong><br>
      <sub>Compact Self-Service Kiosk &middot; Android / Windows / Linux</sub><br>
      <a href="https://www.suntekai.com/products/compact-self-service-kiosk-sk6/">Official Product Page</a>
    </td>
    <td valign="top" width="62%">
      <ul>
        <li><strong>SK6 (Android Edition)</strong>: Embedded ARM platform (Android 11 - 14) with <code>SdkApiJar</code> system IPC, USB Host / serial 80 mm ESC/POS printer, and WS2812B LED bar</li>
        <li><strong>SK6W (x86 Edition)</strong>: Windows 10 / 11 (x64 &amp; x86) or customer-installed Linux (Ubuntu / Debian / Mint / RHEL) with 80 mm ESC/POS thermal receipt printer and serial WS2812B LED bar</li>
        <li><strong>Integrated Receipt Printer</strong>: 80 mm thermal receipt printer using the standard <strong>ESC/POS</strong> command set</li>
        <li><strong>Application Signing (Android)</strong>: Standard Google Play or enterprise release certificate via preinstalled <code>com.sdkapi.sdkapiservice</code></li>
      </ul>
    </td>
  </tr>
</table>

| Model Variant | Supported OS | System / Board SDK | Built-In 80 mm Printer Protocol | Status |
| :--- | :--- | :--- | :--- | :---: |
| **SK6** | Android 11 - 14 (`arm64-v8a` / `armeabi-v7a`) | `SdkApiJar` (`com.sdkapi.sdkapiservice`) + `/dev/ttyS1` LED | **ESC/POS** (USB Host / Serial) | Supported |
| **SK6W (Windows)** | Windows 10 / 11 (x64 &amp; x86) | Native COM (`115200 8N1`) WS2812B LED | **ESC/POS** (`printer.sdk.dll` v2.1.5 + Windows Driver) | Supported |
| **SK6W (Linux)** | Debian / Ubuntu / Linux Mint / RHEL / Fedora | Standard `termios` UART (`115200 8N1`) LED | **ESC/POS** (CUPS Driver v3.13.19 or Raw `/dev/usb/lp*`) | Supported |

> [!IMPORTANT]
> **Use ESC/POS only for SK6 / SK6W receipt printing.** The integrated 80 mm thermal printer speaks **ESC/POS**. On Windows, production kiosk software should prefer direct **`printer.sdk.dll` (`ESC`)** calls or verify Windows Spooler port binding (`USB00x`) and disable **Enable bidirectional support** if Windows native test-page printing stalls while diagnostic tools succeed.

---

## Architecture & Key Capabilities

- **SK6W Windows & Linux Receipt Printing**: Full Windows `printer.sdk.dll` (`ESC`) C/C++ and C# P/Invoke integration, Windows Print Spooler driver, Linux CUPS `.deb`/`.rpm` packages, and driverless Linux CUPS Raw / `/dev/usb/lp*` workflows.
- **SK6 Android System & Peripheral Integration**: `SdkApiJar` AAR for device telemetry, display, watchdog, GPIO, UART, and CAN bus control alongside USB Host / serial ESC/POS printing.
- **WS2812B RGB Status Light Control**: Shared `AA 55` Modbus-CRC16 serial protocol (`115200 bps, 8N1`) across Android (`/dev/ttyS1`) and Windows/Linux COM ports.

```mermaid
flowchart LR
    KioskApp["ISV Kiosk Application"] --> WinSDK["Windows SK6W (printer.sdk.dll ESC / Spooler)"]
    KioskApp --> LinuxPrint["Linux SK6W (CUPS POS-80 / Raw USB)"]
    KioskApp --> AndroidSDK["Android SK6 (SdkApiJar IPC + USB Host)"]
    WinSDK --> Printer["80 mm ESC/POS Thermal Receipt Printer"]
    LinuxPrint --> Printer
    AndroidSDK --> Printer
    KioskApp --> LED["WS2812B Serial LED Bar (115200 bps 8N1)"]
```

---

## Supported Interfaces & Physical Connections

| Hardware Feature | Platform | Interface / Device Target | Notes |
| :--- | :--- | :--- | :--- |
| **80 mm Thermal Printer (SDK)** | SK6W Windows | `printer.sdk.dll` (`ESC` API: `USB,<Port>`, `COMn,rate`, `NET,<IP>`) | Recommended for deterministic kiosk receipt, cutter, cash drawer, and real-time status polling |
| **80 mm Thermal Printer (Driver)** | SK6W Windows | Windows Print Spooler (`USB00x`) | Disable **Enable bidirectional support** if Spooler jobs hang |
| **80 mm Thermal Printer (CUPS / Raw)** | SK6W Linux | `printer-driver-pos` (`POS-80.ppd`) or `/dev/usb/lp*` (`-o raw`) | CUPS Raw avoids IEEE-1284 USB probe resets |
| **80 mm Thermal Printer (Android)** | SK6 Android | Android `UsbManager` (USB Host) or UART | Send raw ESC/POS bytes directly (see `docs/esc-pos-quick-reference.md`) |
| **System Control & IO IPC** | SK6 Android | `com.sdkapi.sdkapiservice` (`SdkApiJar`) | Standard app signing supported |
| **WS2812B RGB LED Strip** | SK6 &amp; SK6W | `/dev/ttyS1` (Android) or USB-UART `COMn` (Windows), `115200 8N1` | Binary hex frames (`AA 55 ... CRC16`), no trailing CR/LF |

---

## Repository Directory Layout

```text
suntek-sdk-sk6/
├── assets/                                   # Product hardware photo (shared brand assets loaded from .github)
├── android/
│   ├── docs/sdk-api-guidance-en.pdf          # Complete SK6 Android system API manual
│   ├── sample-android/                       # Android Studio sample (com.suntek.sample.sk6, targetSdk 35)
│   └── sdk/SdkApiJar_V1.250915.0914.aar      # SK6 Android system IPC library
├── windows/
│   ├── printer-sdk/include/                  # Official ESC/POS C headers (printersdk.h, printer.sdk.esc.h)
│   ├── sample-csharp-esc/                    # Minimal WinForms ESC/POS sample source
│   └── sample-windows-demo/                  # Full-featured SK6W printer & LED verification demo (C# 5.0 / VS)
├── docs/
│   ├── windows-printer-driver-and-sdk.md     # SK6W Windows driver, Spooler fix & printer.sdk.dll reference
│   ├── linux-printer-cups-and-raw-guide.md   # SK6W Linux CUPS (.deb/.rpm) & raw ESC/POS printing guide
│   ├── android-printer-and-system-guide.md   # SK6 Android system SDK & ESC/POS integration guide
│   ├── esc-pos-quick-reference.md            # Essential 80 mm ESC/POS hex commands & status bits
│   ├── esc-pos-command-reference.pdf         # Full 53-page 80 mm ESC/POS programming manual
│   ├── windows-led-control-guide.md          # SK6W Windows serial LED quick guide
│   └── ws2812b-led-serial-protocol.md        # Complete WS2812B frame protocol & Android integration
├── CHANGELOG.md
├── LICENSE
└── THIRD_PARTY_NOTICES.md
```

---

## 5-Minute Quick Start

### Option 1: SK6W Windows (`printer.sdk.dll` ESC/POS)

Download `suntek-sk6w-printer-sdk-windows-esc-v2.1.5.zip` from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases), link `printer.sdk.dll` (`x64` or `x86`), and initialize the `ESC` lifecycle:

```csharp
IntPtr printer = IntPtr.Zero;
PrinterDemo.PrinterCreator(ref printer, "");
if (PrinterDemo.OpenPort(printer, "USB,USB001") == 0)
{
    PrinterDemo.PrinterInitialize(printer);
    PrinterDemo.PrintText(printer, "SUNTEK SK6W Receipt Test\r\n", 1, 0);
    PrinterDemo.CutPaper(printer, 1);
    PrinterDemo.ClosePort(printer);
}
PrinterDemo.ReleasePrinter(printer);
```

See [`docs/windows-printer-driver-and-sdk.md`](./docs/windows-printer-driver-and-sdk.md) for `ListPrinters` USB enumeration, `GetPrinterState` bitmasks, and Windows Print Spooler troubleshooting.

### Option 2: SK6W Linux (CUPS Driver or Raw ESC/POS)

```bash
# Option A: Install CUPS .deb driver (Debian / Ubuntu / Linux Mint)
sudo apt install ./printer-driver-pos_3.13.19_all.deb

# Option B: Driverless CUPS Raw queue (recommended for raw ESC/POS apps)
sudo lpadmin -p suntek-pos80 -E -v usbraw:/dev/usb/lp0 -m raw
printf '\x1b@SUNTEK SK6W Test\n\n\n\x1dV\x01' | lp -d suntek-pos80 -o raw
```

See [`docs/linux-printer-cups-and-raw-guide.md`](./docs/linux-printer-cups-and-raw-guide.md) for `.rpm` instructions, USB quirks, and cron notes.

### Option 3: SK6 Android (`SdkApiJar` + ESC/POS)

```bash
cd android/sample-android && ./gradlew assembleDebug
```

See [`docs/android-printer-and-system-guide.md`](./docs/android-printer-and-system-guide.md) for `SdkApiJar` initialization, USB Host printing, and `/dev/ttyS1` LED integration.

---

## Sample Apps & Prebuilt Downloads

Download all binary drivers, precompiled Windows SDK DLLs, Linux `.deb`/`.rpm` installers, and diagnostic tools from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases) and verify integrity with `SHA256SUMS.txt` before deployment:

| Release Asset | Target Platform | Contents | Download |
| :--- | :--- | :--- | :--- |
| `suntek-sk6w-windows-demo-v1.1.0.zip` | Windows 10 / 11 (x64 &amp; x86) | Full-featured SK6W 80 mm printer &amp; WS2812B LED WinForms verification demo (`printer.sdk.dll` + `build-and-run.bat`) | [Latest Release](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases/latest) |
| `suntek-sk6w-printer-driver-windows-v2025.10.22.zip` | Windows 10 / 11 (x64 &amp; x86) | 80 mm thermal receipt printer Windows driver installer (`SUNTEK-POS80-Printer-Driver-Setup.exe`) | [Latest Release](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases/latest) |
| `suntek-sk6w-printer-sdk-windows-esc-v2.1.5.zip` | Windows 10 / 11 (x64 &amp; x86) | ESC-only `printer.sdk.dll` / `.lib` (`x86` &amp; `x64`), C headers, C#/MFC/VB demos, and ESC/POS reference | [Latest Release](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases/latest) |
| `suntek-sk6w-printer-driver-linux-v3.13.19.zip` | Linux (Ubuntu / Debian / Mint / RHEL) | CUPS driver packages (`printer-driver-pos_3.13.19_all.deb` &amp; `printer-driver-pos-3.13.19.noarch.rpm`) | [Latest Release](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases/latest) |
| `suntek-sk6w-printer-test-tool-windows-v4.0.7.zip` | Windows 10 / 11 | Standalone Windows USB / COM / LPT / LAN receipt printer diagnostic utility | [Latest Release](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases/latest) |
| `SHA256SUMS.txt` | All | SHA-256 checksums for every Release archive | [Latest Release](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases/latest) |

```powershell
# Windows PowerShell checksum verification
Get-FileHash .\suntek-sk6w-printer-sdk-windows-esc-v2.1.5.zip -Algorithm SHA256
```

```bash
# macOS / Linux checksum verification
shasum -a 256 -c SHA256SUMS.txt
```

---

## Troubleshooting & FAQ

<details>
<summary><b>Windows diagnostic tool prints over USB, but Windows native printing (Print Test Page / Notepad) does nothing</b></summary>
<p>The diagnostic tool and <code>printer.sdk.dll</code> write ESC/POS bytes directly to the USB print endpoint, bypassing the Windows Print Spooler. When Windows native printing fails:</p>
<ol>
  <li>Open <b>Control Panel &rarr; Devices and Printers &rarr; Printer properties &rarr; Ports</b> and confirm the checked port matches the active <code>USB00x</code> port assigned to <b>USB Printing Support</b> in Device Manager (installers often default to <code>USB001</code> or <code>LPT1</code> while the motherboard assigns <code>USB002</code>/<code>USB003</code>).</li>
  <li>On the same <b>Ports</b> tab, uncheck <b>Enable bidirectional support</b> — many 80 mm ESC/POS receipt printers stall when Windows Spooler polls IEEE-1284 status.</li>
  <li>Verify the printer is in USB Print mode rather than Virtual COM mode; see <a href="./docs/windows-printer-driver-and-sdk.md"><code>docs/windows-printer-driver-and-sdk.md</code></a> for full steps.</li>
</ol>
</details>

<details>
<summary><b>Linux CUPS jobs hang or USB resets repeatedly in dmesg</b></summary>
<p>Stock CUPS <code>usb://</code> probing can reset certain thermal printer USB controllers. Install <code>printer-driver-pos</code> (which adds USB quirks) or configure a driverless CUPS raw queue pointing to <code>/dev/usb/lp*</code> as described in <a href="./docs/linux-printer-cups-and-raw-guide.md"><code>docs/linux-printer-cups-and-raw-guide.md</code></a>.</p>
</details>

---

## Documentation, Changelog & Support

- **Windows Driver, Spooler Fix & SDK**: [`docs/windows-printer-driver-and-sdk.md`](./docs/windows-printer-driver-and-sdk.md)
- **Linux CUPS & Raw ESC/POS Guide**: [`docs/linux-printer-cups-and-raw-guide.md`](./docs/linux-printer-cups-and-raw-guide.md)
- **Android System & Printer Guide**: [`docs/android-printer-and-system-guide.md`](./docs/android-printer-and-system-guide.md)
- **ESC/POS Quick Reference**: [`docs/esc-pos-quick-reference.md`](./docs/esc-pos-quick-reference.md) &middot; [Full PDF Manual](./docs/esc-pos-command-reference.pdf)
- **WS2812B LED Protocol**: [`docs/ws2812b-led-serial-protocol.md`](./docs/ws2812b-led-serial-protocol.md) &middot; [Windows LED Guide](./docs/windows-led-control-guide.md)
- **Release History**: [`CHANGELOG.md`](./CHANGELOG.md) &middot; **Third-Party Notices**: [`THIRD_PARTY_NOTICES.md`](./THIRD_PARTY_NOTICES.md)
- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Security Disclosures**: See [`SECURITY.md`](https://github.com/SUNTEK-Official/.github/blob/main/SECURITY.md) or email [support@suntekai.com](mailto:support@suntekai.com)

---

<div align="center">
  <img src="https://raw.githubusercontent.com/SUNTEK-Official/.github/main/profile/assets/banner-about-factory.webp" alt="SUNTEK Smart Manufacturing Facility" width="100%">
  <br><br>
  <strong>SUNTEK Technology Co., Ltd.</strong> &mdash; <em>Smart Commercial Terminal Hardware Manufacturer Since 2010</em><br>
  <sub>80+ Export Countries &middot; 5,000,000+ Terminals Shipped &middot; 500+ ODM Projects &middot; ISO 9001 / ISO 14001 / ISO 27001 / CE / RoHS</sub><br>
  <sub><a href="https://www.suntekai.com">www.suntekai.com</a> &middot; Copyright &copy; 2026 SUNTEK Technology Co., Ltd. All rights reserved.</sub>
</div>
