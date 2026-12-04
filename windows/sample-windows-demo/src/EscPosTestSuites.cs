using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Threading;

namespace SUNTEK.Sk6w.Demo
{
    public static class EscPosTestSuites
    {
        private static int SendRaw(IntPtr printer, byte[] data)
        {
            return PrinterSdkNative.WriteData(printer, data, data.Length);
        }

        private static void CheckCall(string label, int rc, Action<string> log)
        {
            if (rc != PrinterSdkNative.ERROR_CM_SUCCESS && log != null)
            {
                log(string.Format("[WARN] {0} returned {1}", label, PrinterSdkNative.FormatErrorCode(rc)));
            }
        }

        public static void PrintCustomText(
            IntPtr printer,
            string text,
            int alignment,
            int font,
            bool bold,
            int underlineMode,
            bool inverse,
            int widthScale,
            int heightScale,
            int lineSpace,
            int charPitch,
            int codePage,
            int intlCharset,
            bool cutAfter,
            Action<string> log)
        {
            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);
            CheckCall("SetCodePage", PrinterSdkNative.SetCodePage(printer, codePage), log);
            CheckCall("SetInternationalCharacter", PrinterSdkNative.SetInternationalCharacter(printer, intlCharset), log);
            CheckCall("SetTextFont", PrinterSdkNative.SetTextFont(printer, font), log);
            CheckCall("SetTextBold", PrinterSdkNative.SetTextBold(printer, bold ? 1 : 0), log);
            CheckCall("SetTextLineSpace", PrinterSdkNative.SetTextLineSpace(printer, lineSpace), log);
            CheckCall("SetCharacterPitch", PrinterSdkNative.SetCharacterPitch(printer, charPitch), log);

            // ESC - n (1B 2D n): 0=off, 1=1-dot, 2=2-dot
            CheckCall("Underline", SendRaw(printer, new byte[] { 0x1B, 0x2D, (byte)underlineMode }), log);
            // GS B n (1D 42 n): 0=off, 1=white-on-black reverse
            CheckCall("Inverse", SendRaw(printer, new byte[] { 0x1D, 0x42, (byte)(inverse ? 1 : 0) }), log);

            int textSize = ((widthScale & 0x07) << 4) | (heightScale & 0x07);
            string payload = text.EndsWith("\n") ? text : (text + "\r\n");
            CheckCall("PrintText", PrinterSdkNative.PrintText(printer, payload, alignment, textSize), log);

            // Reset modes cleanly
            SendRaw(printer, new byte[] { 0x1B, 0x2D, 0x00, 0x1D, 0x42, 0x00 });
            PrinterSdkNative.SetTextBold(printer, 0);
            PrinterSdkNative.SetAlign(printer, 0);
            PrinterSdkNative.FeedLine(printer, 3);
            if (cutAfter)
            {
                CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);
            }
            if (log != null) log("Printed custom styled text.");
        }

        public static void PrintTypographyMatrix(IntPtr printer, Action<string> log)
        {
            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);

            PrinterSdkNative.PrintText(printer, "SUNTEK SK6W TYPOGRAPHY TEST\r\n", 1, 0x11);
            PrinterSdkNative.PrintText(printer, "================================================\r\n", 0, 0x00);

            // Font A vs Font B
            PrinterSdkNative.SetTextFont(printer, 0);
            PrinterSdkNative.PrintTextS(printer, "Font A (12x24, 48 cols): 0123456789 ABCDEFG abcdefg\r\n");
            PrinterSdkNative.SetTextFont(printer, 1);
            PrinterSdkNative.PrintTextS(printer, "Font B (9x17, 64 cols): 0123456789 ABCDEFG abcdefg !@#$%\r\n");
            PrinterSdkNative.SetTextFont(printer, 0);

            // Alignment
            PrinterSdkNative.PrintText(printer, "[LEFT ALIGN]\r\n", 0, 0x00);
            PrinterSdkNative.PrintText(printer, "[CENTER ALIGN]\r\n", 1, 0x00);
            PrinterSdkNative.PrintText(printer, "[RIGHT ALIGN]\r\n", 2, 0x00);
            PrinterSdkNative.SetAlign(printer, 0);

            // Text styles: Bold, Underline, Inverse
            PrinterSdkNative.SetTextBold(printer, 1);
            PrinterSdkNative.PrintTextS(printer, "Bold Emphasized Text (SetTextBold 1)\r\n");
            PrinterSdkNative.SetTextBold(printer, 0);

            SendRaw(printer, new byte[] { 0x1B, 0x2D, 0x01 });
            PrinterSdkNative.PrintTextS(printer, "Underline 1-dot (ESC - 1)\r\n");
            SendRaw(printer, new byte[] { 0x1B, 0x2D, 0x02 });
            PrinterSdkNative.PrintTextS(printer, "Underline 2-dot (ESC - 2)\r\n");
            SendRaw(printer, new byte[] { 0x1B, 0x2D, 0x00 });

            SendRaw(printer, new byte[] { 0x1D, 0x42, 0x01 });
            PrinterSdkNative.PrintTextS(printer, "  INVERSE WHITE-ON-BLACK (GS B 1)  \r\n");
            SendRaw(printer, new byte[] { 0x1D, 0x42, 0x00 });

            // Character scaling
            PrinterSdkNative.PrintText(printer, "Scale 1x1 Normal\r\n", 0, 0x00);
            PrinterSdkNative.PrintText(printer, "Scale 2x1 Double-Width\r\n", 0, 0x10);
            PrinterSdkNative.PrintText(printer, "Scale 1x2 Double-Height\r\n", 0, 0x01);
            PrinterSdkNative.PrintText(printer, "Scale 2x2 Quadruple\r\n", 0, 0x11);
            PrinterSdkNative.PrintText(printer, "Scale 3x3 Large\r\n", 1, 0x22);
            PrinterSdkNative.SetAlign(printer, 0);

            // Line spacing & Character pitch
            PrinterSdkNative.SetTextLineSpace(printer, 16);
            PrinterSdkNative.PrintTextS(printer, "Tight line space (16 dots) line 1\r\n");
            PrinterSdkNative.PrintTextS(printer, "Tight line space (16 dots) line 2\r\n");
            PrinterSdkNative.SetTextLineSpace(printer, 64);
            PrinterSdkNative.PrintTextS(printer, "Wide line space (64 dots) line 1\r\n");
            PrinterSdkNative.PrintTextS(printer, "Wide line space (64 dots) line 2\r\n");
            PrinterSdkNative.SetTextLineSpace(printer, 30);

            PrinterSdkNative.SetCharacterPitch(printer, 6);
            PrinterSdkNative.PrintTextS(printer, "Expanded pitch +6 dots\r\n");
            PrinterSdkNative.SetCharacterPitch(printer, 0);

            // Absolute & Relative horizontal positioning
            PrinterSdkNative.PrintTextS(printer, "Col0");
            PrinterSdkNative.SetAbsolutePrintPosition(printer, 200);
            PrinterSdkNative.PrintTextS(printer, "Abs@200");
            PrinterSdkNative.SetRelativeHorizontal(printer, 100);
            PrinterSdkNative.PrintTextS(printer, "Rel+100\r\n");

            PrinterSdkNative.PrintText(printer, "================================================\r\n", 0, 0x00);
            PrinterSdkNative.FeedLine(printer, 4);
            CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);
            if (log != null) log("Typography matrix test completed.");
        }

        public static void PrintMultiLanguageSample(IntPtr printer, Action<string> log)
        {
            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);
            PrinterSdkNative.PrintText(printer, "MULTI-LANGUAGE & CODEPAGE TEST\r\n", 1, 0x10);

            // WPC1252 (16) Western European
            PrinterSdkNative.SetCodePage(printer, 16);
            byte[] wpc1252 = Encoding.GetEncoding(1252).GetBytes("WPC1252: Cafe Creme - 12.50 EUR - Resume\r\n");
            SendRaw(printer, wpc1252);

            // GB18030 Chinese (requires Chinese font firmware; harmless fallback on non-CN models)
            Encoding gbEnc;
            try
            {
                gbEnc = Encoding.GetEncoding(54936);
            }
            catch
            {
                gbEnc = Encoding.GetEncoding(936);
            }
            byte[] cnHeader = Encoding.ASCII.GetBytes("GB18030 Test: ");
            byte[] cnBody = gbEnc.GetBytes("\u6b22\u8fce\u4f7f\u7528 SUNTEK SK6W 80mm \u70ed\u654f\u6253\u5370\u673a\r\n");
            SendRaw(printer, cnHeader);
            SendRaw(printer, cnBody);

            PrinterSdkNative.SetCodePage(printer, 0);
            PrinterSdkNative.FeedLine(printer, 4);
            CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);
            if (log != null) log("Multi-language / codepage test sent.");
        }

        public static void PrintRetailReceipt(IntPtr printer, Action<string> log)
        {
            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);

            PrinterSdkNative.SetTextBold(printer, 1);
            PrinterSdkNative.PrintText(printer, "SUNTEK KIOSK STORE\r\n", 1, 0x11);
            PrinterSdkNative.SetTextBold(printer, 0);
            PrinterSdkNative.PrintText(printer, "Self-Service Terminal SK6W #042\r\n", 1, 0x00);
            PrinterSdkNative.PrintText(printer, "https://www.suntekai.com\r\n", 1, 0x00);
            PrinterSdkNative.PrintText(printer, "------------------------------------------------\r\n", 0, 0x00);

            PrinterSdkNative.PrintTextS(printer, string.Format("Receipt: #SK6W-{0:yyyyMMdd-HHmm}\r\n", DateTime.Now));
            PrinterSdkNative.PrintTextS(printer, string.Format("Date:    {0:yyyy-MM-dd HH:mm:ss}\r\n", DateTime.Now));
            PrinterSdkNative.PrintTextS(printer, "Payment: Contactless Card (**** 8421)\r\n");
            PrinterSdkNative.PrintTextS(printer, "------------------------------------------------\r\n");
            PrinterSdkNative.SetTextBold(printer, 1);
            PrinterSdkNative.PrintTextS(printer, "Item                      Qty    Price     Total\r\n");
            PrinterSdkNative.SetTextBold(printer, 0);
            PrinterSdkNative.PrintTextS(printer, "------------------------------------------------\r\n");
            PrinterSdkNative.PrintTextS(printer, "Artisan Roast Coffee       2     $4.50     $9.00\r\n");
            PrinterSdkNative.PrintTextS(printer, "Club Sandwich Combo        1    $11.90    $11.90\r\n");
            PrinterSdkNative.PrintTextS(printer, "Sparkling Mineral Water    1     $2.50     $2.50\r\n");
            PrinterSdkNative.PrintTextS(printer, "------------------------------------------------\r\n");
            PrinterSdkNative.PrintTextS(printer, "Subtotal                                  $23.40\r\n");
            PrinterSdkNative.PrintTextS(printer, "Sales Tax (8.0%)                           $1.87\r\n");
            PrinterSdkNative.SetTextBold(printer, 1);
            PrinterSdkNative.PrintText(printer, "TOTAL     $25.27\r\n", 2, 0x11);
            PrinterSdkNative.SetTextBold(printer, 0);
            PrinterSdkNative.SetAlign(printer, 0);
            PrinterSdkNative.PrintTextS(printer, "------------------------------------------------\r\n");

            PrinterSdkNative.PrintText(printer, "Scan for E-Receipt\r\n", 1, 0x00);
            PrinterSdkNative.PrintSymbol(printer, 49, "https://www.suntekai.com/receipt/SK6W042", 49, 6, 6, 1);
            PrinterSdkNative.FeedLine(printer, 1);
            PrinterSdkNative.PrintBarCode(printer, 73, "SK6W202612040042", 2, 70, 1, 2);
            PrinterSdkNative.SetAlign(printer, 0);
            PrinterSdkNative.FeedLine(printer, 1);
            PrinterSdkNative.PrintText(printer, "Thank you for choosing SUNTEK!\r\n", 1, 0x00);
            PrinterSdkNative.FeedLine(printer, 4);
            CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);
            if (log != null) log("Retail receipt printed.");
        }

        public static void PrintKitchenQueueTicket(IntPtr printer, Action<string> log)
        {
            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);
            SendRaw(printer, new byte[] { 0x1D, 0x42, 0x01 });
            PrinterSdkNative.PrintText(printer, "  ORDER PICKUP TICKET  \r\n", 1, 0x10);
            SendRaw(printer, new byte[] { 0x1D, 0x42, 0x00 });
            PrinterSdkNative.FeedLine(printer, 1);
            PrinterSdkNative.SetTextBold(printer, 1);
            PrinterSdkNative.PrintText(printer, "#A-108\r\n", 1, 0x22);
            PrinterSdkNative.SetTextBold(printer, 0);
            PrinterSdkNative.PrintText(printer, "------------------------------------------------\r\n", 0, 0x00);
            PrinterSdkNative.PrintText(printer, "2x Iced Latte (Oat Milk, Less Ice)\r\n", 0, 0x01);
            PrinterSdkNative.PrintText(printer, "1x Croissant (Warm)\r\n", 0, 0x01);
            PrinterSdkNative.PrintText(printer, "------------------------------------------------\r\n", 0, 0x00);
            PrinterSdkNative.PrintText(printer, string.Format("Issued: {0:HH:mm:ss}\r\n", DateTime.Now), 1, 0x00);
            PrinterSdkNative.ESC_Beep(printer, 1, 2);
            PrinterSdkNative.FeedLine(printer, 4);
            CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);
            if (log != null) log("Kitchen/Queue ticket printed.");
        }

        public static void PrintPageModeDemo(IntPtr printer, Action<string> log)
        {
            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);
            CheckCall("SelectPageMode", PrinterSdkNative.SelectPageMode(printer), log);
            // 80mm printable width = 576 dots
            CheckCall("SetPrintAreaInPageMode", PrinterSdkNative.SetPrintAreaInPageMode(printer, 0, 0, 576, 320), log);

            CheckCall("SelectPrintDirectionInPageMode(0)", PrinterSdkNative.SelectPrintDirectionInPageMode(printer, 0), log);
            PrinterSdkNative.SetAbsolutePrintPosition(printer, 20);
            PrinterSdkNative.SetAbsoluteVerticalPrintPositionInPageMode(printer, 60);
            PrinterSdkNative.PrintTextS(printer, "PageMode Top->Right (Dir 0)");

            PrinterSdkNative.SetAbsolutePrintPosition(printer, 20);
            PrinterSdkNative.SetAbsoluteVerticalPrintPositionInPageMode(printer, 140);
            PrinterSdkNative.PrintTextS(printer, "80mm Area: 576 x 320 dots");

            CheckCall("SelectPrintDirectionInPageMode(3)", PrinterSdkNative.SelectPrintDirectionInPageMode(printer, 3), log);
            PrinterSdkNative.SetAbsolutePrintPosition(printer, 40);
            PrinterSdkNative.SetAbsoluteVerticalPrintPositionInPageMode(printer, 80);
            PrinterSdkNative.PrintTextS(printer, "Rotated Dir 3");

            CheckCall("PrintAndReturnStandardMode", PrinterSdkNative.PrintAndReturnStandardMode(printer), log);
            PrinterSdkNative.FeedLine(printer, 4);
            CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);
            if (log != null) log("Page Mode layout printed.");
        }

        public static void PrintAllBarcodes(IntPtr printer, Action<string> log)
        {
            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);
            PrinterSdkNative.PrintText(printer, "ALL 9 1D BARCODE SYMBOLOGIES\r\n", 1, 0x10);

            KeyValuePair<string, KeyValuePair<int, string>>[] items = new KeyValuePair<string, KeyValuePair<int, string>>[]
            {
                new KeyValuePair<string, KeyValuePair<int, string>>("UPC-A (65)", new KeyValuePair<int, string>(65, "614141999996")),
                new KeyValuePair<string, KeyValuePair<int, string>>("UPC-E (66)", new KeyValuePair<int, string>(66, "040100002931")),
                new KeyValuePair<string, KeyValuePair<int, string>>("EAN13 / JAN13 (67)", new KeyValuePair<int, string>(67, "2112345678917")),
                new KeyValuePair<string, KeyValuePair<int, string>>("EAN8 / JAN8 (68)", new KeyValuePair<int, string>(68, "21234569")),
                new KeyValuePair<string, KeyValuePair<int, string>>("CODE39 (69)", new KeyValuePair<int, string>(69, "SUNTEK123")),
                new KeyValuePair<string, KeyValuePair<int, string>>("ITF (70)", new KeyValuePair<int, string>(70, "10614141999993")),
                new KeyValuePair<string, KeyValuePair<int, string>>("CODABAR (71)", new KeyValuePair<int, string>(71, "B1234567890B")),
                new KeyValuePair<string, KeyValuePair<int, string>>("CODE93 (72)", new KeyValuePair<int, string>(72, "SK6W12345")),
                new KeyValuePair<string, KeyValuePair<int, string>>("CODE128 (73)", new KeyValuePair<int, string>(73, "SK6W-20261204"))
            };

            for (int i = 0; i < items.Length; i++)
            {
                string label = items[i].Key;
                int bcType = items[i].Value.Key;
                string payload = items[i].Value.Value;
                PrinterSdkNative.PrintText(printer, label + "\r\n", 1, 0x00);
                CheckCall(label, PrinterSdkNative.PrintBarCode(printer, bcType, payload, 3, 90, 1, 2), log);
                PrinterSdkNative.FeedLine(printer, 1);
            }
            PrinterSdkNative.SetAlign(printer, 0);
            PrinterSdkNative.FeedLine(printer, 3);
            CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);
            if (log != null) log("All 9 1D barcodes printed.");
        }

        public static void PrintRawQrCode(IntPtr printer, string data, int moduleSize, int eccLevel, int alignment, Action<string> log)
        {
            byte[] payload = Encoding.UTF8.GetBytes(data);
            int storeLen = payload.Length + 3;
            byte pL = (byte)(storeLen & 0xFF);
            byte pH = (byte)((storeLen >> 8) & 0xFF);

            List<byte> cmd = new List<byte>();
            // ESC @ or alignment
            cmd.AddRange(new byte[] { 0x1B, 0x61, (byte)alignment });
            // 1. Model 2
            cmd.AddRange(new byte[] { 0x1D, 0x28, 0x6B, 0x04, 0x00, 0x31, 0x41, 0x32, 0x00 });
            // 2. Module size (1..16)
            cmd.AddRange(new byte[] { 0x1D, 0x28, 0x6B, 0x03, 0x00, 0x31, 0x43, (byte)moduleSize });
            // 3. ECC (48=L, 49=M, 50=Q, 51=H)
            cmd.AddRange(new byte[] { 0x1D, 0x28, 0x6B, 0x03, 0x00, 0x31, 0x45, (byte)eccLevel });
            // 4. Store data
            cmd.AddRange(new byte[] { 0x1D, 0x28, 0x6B, pL, pH, 0x31, 0x50, 0x30 });
            cmd.AddRange(payload);
            // 5. Print stored symbol
            cmd.AddRange(new byte[] { 0x1D, 0x28, 0x6B, 0x03, 0x00, 0x31, 0x51, 0x30 });

            int rc = SendRaw(printer, cmd.ToArray());
            CheckCall("Raw GS ( k QR", rc, log);
            PrinterSdkNative.SetAlign(printer, 0);
            if (log != null) log(string.Format("Sent raw GS ( k QR ({0} bytes payload, module={1}, ecc={2}).", payload.Length, moduleSize, eccLevel));
        }

        public static string GenerateTestLogoBitmap(string outputPath)
        {
            using (Bitmap bmp = new Bitmap(384, 128, PixelFormat.Format24bppRgb))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                using (Pen borderPen = new Pen(Color.Black, 4))
                {
                    g.DrawRectangle(borderPen, 4, 4, 375, 119);
                }
                using (Brush blackBrush = new SolidBrush(Color.Black))
                using (Font titleFont = new Font("Arial", 18, FontStyle.Bold))
                using (Font subFont = new Font("Arial", 10, FontStyle.Regular))
                {
                    g.DrawString("SUNTEK SK6W", titleFont, blackBrush, new PointF(20, 18));
                    g.DrawString("80mm Bitmap & Logo Print Test", subFont, blackBrush, new PointF(22, 54));
                    g.DrawString("www.suntekai.com", subFont, blackBrush, new PointF(22, 76));
                }
                for (int x = 280; x < 360; x += 16)
                {
                    for (int y = 20; y < 100; y += 16)
                    {
                        if (((x / 16) + (y / 16)) % 2 == 0)
                        {
                            g.FillRectangle(Brushes.Black, x, y, 16, 16);
                        }
                    }
                }
                bmp.Save(outputPath, ImageFormat.Bmp);
            }
            return outputPath;
        }

        public static void PrintImageBandedRaster(
            IntPtr printer,
            string imagePath,
            int scaleMode,
            int maxDotsWidth,
            bool useDithering,
            Action<string> log)
        {
            int effectiveMaxW = (scaleMode == 1 || scaleMode == 3)
                ? Math.Min(maxDotsWidth, 288)
                : Math.Min(maxDotsWidth, 576);
            if (effectiveMaxW < 8) effectiveMaxW = 8;

            int srcW;
            int srcH;
            int targetW;
            int targetH;
            byte[] monoPacked;
            int widthBytes;

            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
            using (Image srcImg = Image.FromStream(fs))
            {
                srcW = srcImg.Width;
                srcH = srcImg.Height;
                if (srcW <= 0 || srcH <= 0)
                {
                    throw new InvalidOperationException("Image has zero dimensions.");
                }

                targetW = srcW > effectiveMaxW ? effectiveMaxW : srcW;
                targetW = (targetW / 8) * 8;
                if (targetW < 8) targetW = 8;
                targetH = Math.Max(1, (int)Math.Round((double)srcH * targetW / srcW));

                using (Bitmap resized = new Bitmap(targetW, targetH, PixelFormat.Format24bppRgb))
                {
                    using (Graphics g = Graphics.FromImage(resized))
                    {
                        g.Clear(Color.White);
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(srcImg, new Rectangle(0, 0, targetW, targetH));
                    }

                    double[,] luma = new double[targetH, targetW];
                    BitmapData bd = resized.LockBits(
                        new Rectangle(0, 0, targetW, targetH),
                        ImageLockMode.ReadOnly,
                        PixelFormat.Format24bppRgb);
                    try
                    {
                        int stride = Math.Abs(bd.Stride);
                        byte[] raw = new byte[stride * targetH];
                        System.Runtime.InteropServices.Marshal.Copy(bd.Scan0, raw, 0, raw.Length);
                        for (int y = 0; y < targetH; y++)
                        {
                            int rowOff = y * stride;
                            for (int x = 0; x < targetW; x++)
                            {
                                int p = rowOff + x * 3;
                                byte b = raw[p];
                                byte gr = raw[p + 1];
                                byte r = raw[p + 2];
                                luma[y, x] = 0.299 * r + 0.587 * gr + 0.114 * b;
                            }
                        }
                    }
                    finally
                    {
                        resized.UnlockBits(bd);
                    }

                    widthBytes = (targetW + 7) / 8;
                    monoPacked = new byte[widthBytes * targetH];

                    for (int y = 0; y < targetH; y++)
                    {
                        for (int x = 0; x < targetW; x++)
                        {
                            double oldVal = luma[y, x];
                            bool isBlack = oldVal < 128.0;
                            if (isBlack)
                            {
                                monoPacked[y * widthBytes + (x >> 3)] |= (byte)(0x80 >> (x & 7));
                            }
                            if (useDithering)
                            {
                                double newVal = isBlack ? 0.0 : 255.0;
                                double err = oldVal - newVal;
                                if (x + 1 < targetW) luma[y, x + 1] += err * (7.0 / 16.0);
                                if (y + 1 < targetH)
                                {
                                    if (x > 0) luma[y + 1, x - 1] += err * (3.0 / 16.0);
                                    luma[y + 1, x] += err * (5.0 / 16.0);
                                    if (x + 1 < targetW) luma[y + 1, x + 1] += err * (1.0 / 16.0);
                                }
                            }
                        }
                    }
                }
            }

            const int BandHeight = 128;
            int totalBands = (targetH + BandHeight - 1) / BandHeight;
            byte modeByte = (byte)(scaleMode & 0x03);
            byte xL = (byte)(widthBytes & 0xFF);
            byte xH = (byte)((widthBytes >> 8) & 0xFF);

            CheckCall("PrinterInitialize", PrinterSdkNative.PrinterInitialize(printer), log);
            CheckCall("SetAlign(Center)", PrinterSdkNative.SetAlign(printer, 1), log);

            for (int yStart = 0; yStart < targetH; yStart += BandHeight)
            {
                int bandRows = Math.Min(BandHeight, targetH - yStart);
                byte yL = (byte)(bandRows & 0xFF);
                byte yH = (byte)((bandRows >> 8) & 0xFF);
                int dataLen = widthBytes * bandRows;

                byte[] packet = new byte[8 + dataLen];
                packet[0] = 0x1D; // GS
                packet[1] = 0x76; // v
                packet[2] = 0x30; // 0
                packet[3] = modeByte;
                packet[4] = xL;
                packet[5] = xH;
                packet[6] = yL;
                packet[7] = yH;
                Array.Copy(monoPacked, yStart * widthBytes, packet, 8, dataLen);

                int rc = SendRaw(printer, packet);
                if (rc != PrinterSdkNative.ERROR_CM_SUCCESS)
                {
                    if (log != null)
                    {
                        log(string.Format("[ERROR] GS v 0 band write failed at y={0}: {1}",
                            yStart, PrinterSdkNative.FormatErrorCode(rc)));
                    }
                    PrinterSdkNative.SetAlign(printer, 0);
                    return;
                }
                if (totalBands > 1 && yStart + BandHeight < targetH)
                {
                    Thread.Sleep(15);
                }
            }

            PrinterSdkNative.SetAlign(printer, 0);
            if (log != null)
            {
                log(string.Format(
                    "Printed banded GS v 0 raster: {0}x{1} -> {2}x{3} px ({4} B/row, {5} band(s), dither={6}).",
                    srcW, srcH, targetW, targetH, widthBytes, totalBands, useDithering));
            }
        }

        public static void QueryRealtimeStatusRaw(IntPtr printer, Action<string> log)
        {
            string[] labels = new string[]
            {
                "DLE EOT 1 (Printer Status)",
                "DLE EOT 2 (Offline Cause)",
                "DLE EOT 3 (Error Status)",
                "DLE EOT 4 (Paper Sensor)"
            };
            for (int n = 1; n <= 4; n++)
            {
                byte[] query = new byte[] { 0x10, 0x04, (byte)n };
                int wrc = SendRaw(printer, query);
                if (wrc != PrinterSdkNative.ERROR_CM_SUCCESS)
                {
                    if (log != null) log(string.Format("{0}: write failed {1}", labels[n - 1], PrinterSdkNative.FormatErrorCode(wrc)));
                    continue;
                }
                byte[] buf = new byte[8];
                int rrc = PrinterSdkNative.ReadDataTimeout(printer, 500, buf, (uint)buf.Length);
                if (rrc > 0)
                {
                    if (log != null) log(string.Format("{0}: RX=0x{1:X2}", labels[n - 1], buf[0]));
                }
                else
                {
                    if (log != null) log(string.Format("{0}: read {1}", labels[n - 1], PrinterSdkNative.FormatErrorCode(rrc)));
                }
            }
        }

        public static void RunAllInOneTestSuite(IntPtr printer, Action<string> log)
        {
            if (log != null) log("=== Starting All-In-One SK6W Printer Verification Suite ===");
            int status = 0;
            int stRc = PrinterSdkNative.GetPrinterState(printer, ref status);
            if (log != null)
            {
                log(stRc == 0
                    ? "GetPrinterState: " + PrinterSdkNative.FormatPrinterStatus(status)
                    : "GetPrinterState failed: " + PrinterSdkNative.FormatErrorCode(stRc));
            }
            PrintTypographyMatrix(printer, log);
            PrintRetailReceipt(printer, log);
            PrintAllBarcodes(printer, log);

            PrinterSdkNative.PrinterInitialize(printer);
            PrinterSdkNative.PrintText(printer, "2D CODES (SDK QR + RAW GS(k) QR + PDF417)\r\n", 1, 0x10);
            PrinterSdkNative.PrintSymbol(printer, 49, "https://www.suntekai.com", 48, 8, 8, 1);
            PrinterSdkNative.FeedLine(printer, 1);
            PrintRawQrCode(printer, "SUNTEK SK6W RAW GS(k) QR", 6, 49, 1, log);
            PrinterSdkNative.FeedLine(printer, 1);
            PrinterSdkNative.PrintSymbol(printer, 48, "SK6W-PDF417-VERIFY-2026", 48, 8, 6, 1);
            PrinterSdkNative.FeedLine(printer, 3);
            PrinterSdkNative.CutPaper(printer, 1);

            string bmpPath = Path.Combine(Path.GetTempPath(), "suntek_sk6w_test_logo.bmp");
            GenerateTestLogoBitmap(bmpPath);
            PrinterSdkNative.PrinterInitialize(printer);
            PrinterSdkNative.PrintText(printer, "GENERATED TEST BITMAP (BANDED GS v 0)\r\n", 1, 0x00);
            PrintImageBandedRaster(printer, bmpPath, 0, 576, true, log);
            PrinterSdkNative.FeedLine(printer, 4);
            CheckCall("CutPaper", PrinterSdkNative.CutPaper(printer, 1), log);

            if (log != null) log("=== All-In-One Verification Suite Completed ===");
        }
    }
}
