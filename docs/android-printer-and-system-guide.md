# SK6 Android System SDK & 80 mm Receipt Printer Guide

| Item | Details |
| :--- | :--- |
| **Target Hardware** | SUNTEK SK6 (Android Self-Service Kiosk) |
| **Supported OS** | Android 11 - 14 (`arm64-v8a` / `armeabi-v7a`) |
| **System SDK** | `android/sdk/SdkApiJar_V1.250915.0914.aar` (`com.sdkapi.sdkapiservice`) |
| **Full System API Manual** | [`android/docs/sdk-api-guidance-en.pdf`](../android/docs/sdk-api-guidance-en.pdf) |

---

## 1. Overview & Signing Model

On **SUNTEK SK6 (Android)** kiosks:
- **Board & System Hardware Control** (`DeviceInfo`, `Display`, `SystemCtrl`, `TimerSwitch`, `Watchdog`, `Hardware` GPIO/UART/CAN, `Scale`) runs through `SdkApiJar_V1.250915.0914.aar`, which communicates over AIDL with the preinstalled `com.sdkapi.sdkapiservice` system service. Sign your application with your **own Google Play or enterprise release key** — no platform key is needed.
- **80 mm Thermal Receipt Printer** connects over internal **USB Host** (`UsbManager`) or serial UART and uses standard **ESC/POS** commands ([`esc-pos-quick-reference.md`](./esc-pos-quick-reference.md) / [`esc-pos-command-reference.pdf`](./esc-pos-command-reference.pdf)).
- **Bottom WS2812B RGB LED Strip** is controlled via `SdkApi.getInstance().Hardware().openSerial("/dev/ttyS1", 115200)` using the `AA 55` binary protocol documented in [`ws2812b-led-serial-protocol.md`](./ws2812b-led-serial-protocol.md).

---

## 2. Integrating `SdkApiJar` in Android Studio

1. Copy [`android/sdk/SdkApiJar_V1.250915.0914.aar`](../android/sdk/SdkApiJar_V1.250915.0914.aar) into your app module's `app/libs/` directory.
2. Add the dependency in `app/build.gradle`:

```gradle
dependencies {
    implementation files('libs/SdkApiJar_V1.250915.0914.aar')
}
```

3. Bind `SdkApi` once during startup (allow ~2 seconds for IPC binding before checking `getServiceConnectionStatus()`):

```java
SdkApi.newInstance(getApplicationContext());
boolean connected = SdkApi.getInstance().getServiceConnectionStatus();
// ...
SdkApi.getInstance().unBindApiSdkService();
```

See the complete Gradle project in [`android/sample-android/`](../android/sample-android/) and the 186-page reference manual [`android/docs/sdk-api-guidance-en.pdf`](../android/docs/sdk-api-guidance-en.pdf).

---

## 3. Printing Receipts on SK6 Android (ESC/POS over USB Host)

Android applications print directly to the integrated 80 mm ESC/POS printer using standard Android `UsbManager` without requiring root privileges or third-party print-service APKs:

1. Declare `<uses-feature android:name="android.hardware.usb.host" />` in `AndroidManifest.xml`.
2. Enumerate connected USB devices via `UsbManager.getDeviceList()`, locate the printer interface (`USB_CLASS_PRINTER = 7`), and request USB permission via `UsbManager.requestPermission(...)`.
3. Claim the interface and send raw ESC/POS byte arrays (`1B 40 ... 1D 56 01`) to the `USB_DIR_OUT` bulk endpoint via `UsbDeviceConnection.bulkTransfer(...)`.
4. Read real-time printer status by sending `10 04 01` .. `10 04 04` and reading 1 byte from the `USB_DIR_IN` bulk endpoint.

```java
// Minimal ESC/POS bulk transfer helper on an already-claimed UsbDeviceConnection
byte[] receipt = new byte[] {
    0x1B, 0x40,                         // ESC @ Initialize
    0x1B, 0x61, 0x01,                   // Center align
    'S','U','N','T','E','K',' ','S','K','6','\n',
    0x0A, 0x0A, 0x0A,
    0x1D, 0x56, 0x01                    // Partial cut
};
int written = connection.bulkTransfer(outEndpoint, receipt, receipt.length, 3000);
```

For serial-connected printers on a configured UART node, open the port through `SdkApi.getInstance().Hardware().openSerial(portPath, 115200)` and transmit the same ESC/POS bytes using `writeSerial(...)`.

---

## 4. Troubleshooting

| Symptom | Likely Cause | Recommended Fix |
| :--- | :--- | :--- |
| `getServiceConnectionStatus()` is `false` | Checked immediately after `newInstance()` | Wait ~2 seconds or retry before calling `Hardware()` / `Display()` APIs |
| `UsbManager` permission denied | Missing `PendingIntent` permission prompt | Call `requestPermission()` with a `BroadcastReceiver` before `openDevice()` |
| Garbled receipt characters | Character encoding mismatch with printer code page | Send `ESC t n` (`1B 74 n`) or encode text to the active single-byte / GB18030 code page |

---

## Support

- **Technical Support**: [support@suntekai.com](mailto:support@suntekai.com)
- **Official Website**: [https://www.suntekai.com](https://www.suntekai.com)
