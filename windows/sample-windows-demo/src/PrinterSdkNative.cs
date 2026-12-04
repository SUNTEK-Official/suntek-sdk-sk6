using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace SUNTEK.Sk6w.Demo
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct PrinterInfo
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string ModelName;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string PortNumber;
    }

    public static class PrinterSdkNative
    {
        private const string DllName = "printer.sdk.dll";

        public const int ERROR_CM_SUCCESS = 0;
        public const int ERROR_CM_INVALID_PARAMETER = -1;
        public const int ERROR_CM_INVALID_HANDLE = -2;
        public const int ERROR_CM_NOT_IMPLEMENTED = -3;
        public const int ERROR_CM_INSUFFICIENT_MEMORY = -4;
        public const int ERROR_IMAGE_LOAD_FAILED = -5;
        public const int ERROR_IMAGE_INVALID_FORMAT = -6;
        public const int ERROR_IO_INVALID_HANDLE = -7;
        public const int ERROR_IO_OPEN_FAILED = -8;
        public const int ERROR_IO_WRITE_FAILED = -9;
        public const int ERROR_IO_WRITE_TIMEOUT = -10;
        public const int ERROR_IO_READ_FAILED = -11;
        public const int ERROR_IO_READ_TIMEOUT = -12;
        public const int ERROR_IO_SERIAL_INVALID_BAUDRATE = -13;
        public const int ERROR_IO_SERIAL_INVALID_HANDSHAKE = -14;
        public const int ERROR_IO_EHTERNET_CONNECT_ABORT = -15;
        public const int ERROR_IO_INVALID_USB_PATH = -16;
        public const int ERROR_IO_USB_DEVICE_NOT_FOUND = -17;
        public const int ERROR_IO_UPDATE_FAIL = -18;
        public const int ERROR_CM_BUFFER_TOO_SMALL = -19;
        public const int ERROR_FILE_SEND_FAILE = -20;
        public const int ERROR_OPEN_REGISTRY_FAIL = -21;

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        public static extern int PrinterCreator(ref IntPtr handle, string model);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        public static extern int ReleasePrinter(IntPtr handle);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern int ListPrinters(IntPtr buffer, uint size, out uint needSize);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        public static extern int OpenPort(IntPtr handle, string setting);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        public static extern int ClosePort(IntPtr handle);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int WriteData(IntPtr handle, byte[] buffer, int size);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int ReadData(IntPtr handle, byte[] buffer, uint size);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int ReadDataTimeout(IntPtr handle, int timeout, byte[] buffer, uint size);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern void SetConnectTimeout(int timeout);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrinterInitialize(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintSelfTest(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int FeedLine(IntPtr hPrinter, int lines);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintAndFeedLine(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetAlign(IntPtr hPrinter, int align);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintText(IntPtr hPrinter, string data, int alignment, int textSize);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintTextS(IntPtr hPrinter, string data);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetRelativeHorizontal(IntPtr hPrinter, int position);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int ESC_Beep(IntPtr hPrinter, int count, int time);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintBarCode(IntPtr hPrinter, int bcType, string data, int width, int height, int alignment, int hriPosition);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintSymbol(IntPtr hPrinter, int type, string data, int errLevel, int width, int height, int alignment);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int CutPaper(IntPtr hPrinter, int cutMode);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int CutPaperWithDistance(IntPtr hPrinter, int distance);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int OpenCashDrawer(IntPtr hPrinter, int pinMode, int onTime, int ofTime);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SelectStandardMode(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SelectPageMode(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetPrintAreaInPageMode(IntPtr hPrinter, int horizontal, int vertical, int width, int height);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int CancelPrintDataInPageMode(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SelectPrintDirectionInPageMode(IntPtr hPrinter, int direction);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetAbsolutePrintPosition(IntPtr hPrinter, int position);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetAbsoluteVerticalPrintPositionInPageMode(IntPtr hPrinter, int position);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintDataInPageMode(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int PrintAndReturnStandardMode(IntPtr hPrinter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetTextLineSpace(IntPtr hPrinter, int lineSpace);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetCharacterPitch(IntPtr hPrinter, int space);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetTextBold(IntPtr hPrinter, int bold);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetTextFont(IntPtr hPrinter, int font);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int GetPrinterState(IntPtr hPrinter, ref int printerStatus);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetCodePage(IntPtr hPrinter, int codepage);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetInternationalCharacter(IntPtr hPrinter, int characterSet);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetPrintSpeed(IntPtr hPrinter, int speed);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern int PrintImageW(IntPtr hPrinter, string imagePathW, int scaleMode);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int SetHorizontalAndVerticalMotionUnits(IntPtr hPrinter, int horizontal, int vertical);

        public static List<PrinterInfo> EnumerateUsbPrinters()
        {
            List<PrinterInfo> list = new List<PrinterInfo>();
            uint needSize = 0;
            ListPrinters(IntPtr.Zero, 0, out needSize);
            if (needSize == 0)
            {
                return list;
            }

            IntPtr buffer = Marshal.AllocHGlobal((int)needSize);
            try
            {
                int rc = ListPrinters(buffer, needSize, out needSize);
                if (rc == ERROR_CM_SUCCESS)
                {
                    int structSize = Marshal.SizeOf(typeof(PrinterInfo));
                    int count = (int)needSize / structSize;
                    IntPtr ptr = buffer;
                    for (int i = 0; i < count; i++)
                    {
                        PrinterInfo info = (PrinterInfo)Marshal.PtrToStructure(ptr, typeof(PrinterInfo));
                        list.Add(info);
                        ptr = new IntPtr(ptr.ToInt64() + structSize);
                    }
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
            return list;
        }

        public static string FormatErrorCode(int code)
        {
            switch (code)
            {
                case ERROR_CM_SUCCESS: return "0 (ERROR_CM_SUCCESS)";
                case ERROR_CM_INVALID_PARAMETER: return "-1 (ERROR_CM_INVALID_PARAMETER)";
                case ERROR_CM_INVALID_HANDLE: return "-2 (ERROR_CM_INVALID_HANDLE)";
                case ERROR_CM_NOT_IMPLEMENTED: return "-3 (ERROR_CM_NOT_IMPLEMENTED)";
                case ERROR_CM_INSUFFICIENT_MEMORY: return "-4 (ERROR_CM_INSUFFICIENT_MEMORY)";
                case ERROR_IMAGE_LOAD_FAILED: return "-5 (ERROR_IMAGE_LOAD_FAILED)";
                case ERROR_IMAGE_INVALID_FORMAT: return "-6 (ERROR_IMAGE_INVALID_FORMAT)";
                case ERROR_IO_INVALID_HANDLE: return "-7 (ERROR_IO_INVALID_HANDLE)";
                case ERROR_IO_OPEN_FAILED: return "-8 (ERROR_IO_OPEN_FAILED)";
                case ERROR_IO_WRITE_FAILED: return "-9 (ERROR_IO_WRITE_FAILED)";
                case ERROR_IO_WRITE_TIMEOUT: return "-10 (ERROR_IO_WRITE_TIMEOUT)";
                case ERROR_IO_READ_FAILED: return "-11 (ERROR_IO_READ_FAILED)";
                case ERROR_IO_READ_TIMEOUT: return "-12 (ERROR_IO_READ_TIMEOUT)";
                case ERROR_IO_SERIAL_INVALID_BAUDRATE: return "-13 (ERROR_IO_SERIAL_INVALID_BAUDRATE)";
                case ERROR_IO_SERIAL_INVALID_HANDSHAKE: return "-14 (ERROR_IO_SERIAL_INVALID_HANDSHAKE)";
                case ERROR_IO_EHTERNET_CONNECT_ABORT: return "-15 (ERROR_IO_EHTERNET_CONNECT_ABORT)";
                case ERROR_IO_INVALID_USB_PATH: return "-16 (ERROR_IO_INVALID_USB_PATH)";
                case ERROR_IO_USB_DEVICE_NOT_FOUND: return "-17 (ERROR_IO_USB_DEVICE_NOT_FOUND)";
                case ERROR_IO_UPDATE_FAIL: return "-18 (ERROR_IO_UPDATE_FAIL)";
                case ERROR_CM_BUFFER_TOO_SMALL: return "-19 (ERROR_CM_BUFFER_TOO_SMALL)";
                case ERROR_FILE_SEND_FAILE: return "-20 (ERROR_FILE_SEND_FAILE)";
                case ERROR_OPEN_REGISTRY_FAIL: return "-21 (ERROR_OPEN_REGISTRY_FAIL)";
                default:
                    if (code > 0)
                    {
                        return string.Format("{0} (Windows System Error)", code);
                    }
                    return code.ToString(CultureInfo.InvariantCulture);
            }
        }

        public static string FormatPrinterStatus(int status)
        {
            if (status == 0x12)
            {
                return string.Format("0x{0:X2} Ready (Online, Cover Closed, Paper OK)", status);
            }
            List<string> flags = new List<string>();
            if ((status & 0x04) != 0) flags.Add("Cover Opened");
            if ((status & 0x08) != 0) flags.Add("Feed Key Pressed");
            if ((status & 0x20) != 0) flags.Add("Out of Paper");
            if ((status & 0x40) != 0) flags.Add("Error Condition");
            if (flags.Count == 0) flags.Add("Abnormal/Offline");
            return string.Format("0x{0:X2} ({1})", status, string.Join(", ", flags.ToArray()));
        }

        public static byte[] ParseHexString(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
            {
                throw new ArgumentException("Hex string is empty.");
            }
            string cleaned = hex.Replace("0x", "").Replace("0X", "").Replace(",", " ").Replace("-", " ").Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
            string[] tokens = cleaned.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 1 && tokens[0].Length > 2 && tokens[0].Length % 2 == 0)
            {
                string flat = tokens[0];
                byte[] res = new byte[flat.Length / 2];
                for (int i = 0; i < res.Length; i++)
                {
                    res[i] = byte.Parse(flat.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                }
                return res;
            }
            byte[] bytes = new byte[tokens.Length];
            for (int i = 0; i < tokens.Length; i++)
            {
                bytes[i] = byte.Parse(tokens[i], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            }
            return bytes;
        }
    }
}
