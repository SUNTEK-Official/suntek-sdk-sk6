# SK6W Linux 80 mm Printer Integration Guide (CUPS Driver & Raw ESC/POS)

| Item | Details |
| :--- | :--- |
| **Target Hardware** | SUNTEK SK6W (x86_64 Kiosk with 80 mm Thermal Receipt Printer) |
| **Supported OS** | Ubuntu / Debian / Linux Mint (`.deb`), RHEL / Fedora / CentOS (`.rpm`) |
| **Supported Architectures** | `x64`, `x86`, `aarch64`, `armv7l` (inside `printer-driver-pos` v3.13.19) |
| **Prebuilt Drivers** | [GitHub Releases](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases) (`SHA256SUMS.txt` verified) |

---

## 1. Overview: Two Supported Linux Printing Approaches

When deploying **Linux** on an **SK6W** kiosk, choose the integration method that matches your application architecture:

| Approach | Best For | Advantages |
| :--- | :--- | :--- |
| **Option A: CUPS Driver Package (`printer-driver-pos` v3.13.19)** | Browser printing (Chromium/Electron), PDF/HTML receipts, standard Linux print dialogs | Provides `POS-80.ppd` and CUPS raster filters (`rastertosnailep`); configures CUPS USB quirks automatically |
| **Option B: CUPS Raw Queue or Direct `/dev/usb/lp*` (Raw ESC/POS)** | Native POS / Kiosk services sending ESC/POS byte streams directly | Zero raster overhead, exact receipt layout, cutter &amp; cash drawer pulses, immune to CUPS IEEE-1284 USB reset loops |

---

## 2. Option A: Installing the CUPS Driver Package (`.deb` / `.rpm`)

Download **`suntek-sk6w-printer-driver-linux-v3.13.19.zip`** from [**GitHub Releases**](https://github.com/SUNTEK-Official/suntek-sdk-sk6/releases), verify `SHA256SUMS.txt`, and unpack it.

### 2.1 Debian / Ubuntu / Linux Mint (`.deb`)

```bash
# Ensure CUPS is installed and running
sudo apt update
sudo apt install -y cups libcupsimage2

# Install the driver package
sudo apt install ./debian-ubuntu/printer-driver-pos_3.13.19_all.deb
# Or if using dpkg:
# sudo dpkg -i ./debian-ubuntu/printer-driver-pos_3.13.19_all.deb
# sudo apt -f install
```

### 2.2 RHEL / Fedora / CentOS (`.rpm`)

```bash
sudo dnf install -y cups
sudo rpm -ivh ./redhat-fedora/printer-driver-pos-3.13.19.noarch.rpm
```

### 2.3 Configure the Queue in CUPS

1. Connect the printer over USB and verify it appears in `lsusb` and `lpinfo -v`.
2. If the package post-install script did not auto-create the queue, open the CUPS web UI at `http://localhost:631`, choose **Administration &rarr; Add Printer**, select the USB receipt printer, and pick **`POS-80`** (`/usr/share/cups/model/pos/POS-80.ppd`) as the model driver.
3. Or add it from the command line:

```bash
lpinfo -v | grep usb://
sudo lpadmin -p suntek-pos80 -E -v "<your-usb-uri>" -P /usr/share/cups/model/pos/POS-80.ppd
sudo lpadmin -d suntek-pos80
```

> [!NOTE]
> **Operational Note on `printer-driver-pos` Post-Install Behavior**:
> The upstream `printer-driver-pos` `.deb` `postinst` script performs two system-wide actions:
> 1. Appends `no-reattach soft-reset unidir` entries to `/usr/share/cups/usb/org.cups.usb-quirks` so CUPS handles USB thermal printers cleanly.
> 2. Registers a root crontab job (`*/1 * * * * /opt/pos_printer/printer-driver-pos/bin/mvimg.sh`) that moves temporary filter files (`/tmp/prnimg*.bmp`) into `/var/log/prnlog/`. In hardened kiosk deployments where raster image debug logging is unwanted, inspect `sudo crontab -l` and remove that cron entry (`sudo crontab -e`) after installation if not needed.

---

## 3. Option B: Direct Raw ESC/POS Printing (Driverless / CUPS Raw)

For kiosk applications generating raw ESC/POS bytes (fastest print speed, zero raster conversion delay, exact cut/cash-drawer timing), avoid CUPS `usb://` IEEE-1284 Device-ID probing by using either a **CUPS `usbraw` queue** or **direct `/dev/usb/lp*` writes**.

### 3.1 Verify USB Printer Device Node

```bash
lsusb
ls -l /dev/usb/lp*
```

If `/dev/usb/lp0` (or `/dev/usb/lp1`) exists, test the hardware path directly as root:

```bash
printf '\x1b@SUNTEK SK6W RAW TEST\n\n\n\x1dV\x01' | sudo tee /dev/usb/lp0 > /dev/null
```

### 3.2 Configure a CUPS Raw Queue (Multi-Process Safe)

A CUPS raw queue serializes concurrent print jobs from unprivileged application users (`-o raw` passes bytes straight to the device without filtering):

```bash
# 1. Create minimal raw backend pointing to your active /dev/usb/lp0 (adjust node if lp1)
sudo tee /usr/lib/cups/backend/usbraw >/dev/null <<'EOF'
#!/bin/bash
exec >> /var/log/usbraw.log 2>&1
if [ -n "$6" ] && [ "$6" != "-" ] && [ -e "$6" ]; then
    dd if="$6" of=/dev/usb/lp0 status=none
else
    dd of=/dev/usb/lp0 status=none
fi
EOF
sudo chmod 755 /usr/lib/cups/backend/usbraw

# 2. Register raw CUPS queue and set as default
sudo lpadmin -p suntek-pos80 -E -v usbraw:/dev/usb/lp0 -m raw
sudo lpadmin -d suntek-pos80
```

### 3.3 Send ESC/POS Receipt Data from Applications

```python
import subprocess

payload = (
    b"\x1b@"                         # Initialize
    b"\x1ba\x01"                     # Center align
    b"SUNTEK SK6W KIOSK\n"
    b"\x1ba\x00"                     # Left align
    b"Item A                  $5.00\n"
    b"-------------------------------\n"
    b"\n\n\n"
    b"\x1dV\x01"                     # Partial cut
)

subprocess.run(["lp", "-d", "suntek-pos80", "-o", "raw"], input=payload, check=True)
```

> [!IMPORTANT]
> Always pass **`-o raw`** when submitting ESC/POS byte streams through `lp` or `lpr`. Omitting `-o raw` causes CUPS to treat raw ESC/POS bytes as plain text or mangled document input.

---

## 4. Troubleshooting

| Symptom | Likely Cause | Recommended Fix |
| :--- | :--- | :--- |
| `/dev/usb/lp0` permission denied | Unprivileged user lacks `lp` group membership | Run `sudo usermod -aG lp "$USER"` and re-login, or submit via CUPS `lp -d suntek-pos80 -o raw` |
| Printer stops responding / USB resets in `dmesg` | Stock `usb://` backend sending IEEE-1284 queries | Ensure `/usr/share/cups/usb/org.cups.usb-quirks` has `soft-reset unidir`, or switch to the `usbraw` backend in Section 3.2 |
| Prints hex/garbled text from `lp` | `-o raw` flag omitted on raw ESC/POS stream | Add `-o raw` to `lp` commands, or print text/PDFs through the `POS-80.ppd` queue in Section 2 |
| CUPS web UI (`http://localhost:631`) refuses admin changes | Current user not in `lpadmin` group | Run `sudo usermod -aG lpadmin "$USER"` and re-login |

---

## Support

- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Official Website**: [https://www.suntekai.com](https://www.suntekai.com)
