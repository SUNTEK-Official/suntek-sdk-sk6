using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;

namespace SUNTEK.Sk6w.Demo
{
    public class MainForm : Form
    {
        private IntPtr _printer = IntPtr.Zero;
        private bool _portOpen = false;
        private readonly LedSerialController _led = new LedSerialController();

        // Connection controls
        private RadioButton _rbUsb;
        private RadioButton _rbCom;
        private RadioButton _rbNet;
        private RadioButton _rbLpt;
        private ComboBox _cbUsb;
        private Button _btnRefreshUsb;
        private ComboBox _cbCom;
        private ComboBox _cbBaud;
        private TextBox _tbIp;
        private TextBox _tbNetPort;
        private ComboBox _cbLpt;
        private Button _btnOpen;
        private Button _btnClose;
        private Button _btnStatus;
        private Button _btnSelfTest;
        private Button _btnInit;

        // Tab 1: Text & Styles
        private TextBox _tbCustomText;
        private ComboBox _cbAlign;
        private ComboBox _cbFont;
        private CheckBox _chkBold;
        private ComboBox _cbUnderline;
        private CheckBox _chkInverse;
        private NumericUpDown _numWScale;
        private NumericUpDown _numHScale;
        private NumericUpDown _numLineSpace;
        private NumericUpDown _numCharPitch;
        private ComboBox _cbCodePage;
        private ComboBox _cbIntl;
        private CheckBox _chkCutAfterText;

        // Tab 3: Barcodes & 2D
        private ComboBox _cbBarcodeType;
        private TextBox _tbBarcodeData;
        private NumericUpDown _numBarcodeW;
        private NumericUpDown _numBarcodeH;
        private ComboBox _cbBarcodeHri;
        private TextBox _tb2dData;
        private NumericUpDown _num2dSize;
        private ComboBox _cb2dEcc;

        // Tab 4: Image & Hardware
        private TextBox _tbImagePath;
        private ComboBox _cbImageScale;
        private NumericUpDown _numMaxImgW;
        private CheckBox _chkDither;
        private PictureBox _picPreview;
        private NumericUpDown _numFeedLines;
        private NumericUpDown _numCutDist;
        private TextBox _tbRawHex;

        // Tab 5: WS2812B LED
        private ComboBox _cbLedCom;
        private Button _btnLedOpen;
        private Button _btnLedClose;
        private NumericUpDown _numLedR;
        private NumericUpDown _numLedG;
        private NumericUpDown _numLedB;
        private TrackBar _trkBrightness;
        private Label _lblBrightnessVal;
        private ComboBox _cbLedMode;
        private TrackBar _trkSpeed;
        private Label _lblSpeedVal;
        private ComboBox _cbLedDir;
        private NumericUpDown _numLedCount;

        // Log
        private TextBox _tbLog;
        private readonly List<Control> _printerActionControls = new List<Control>();
        private readonly List<Control> _ledActionControls = new List<Control>();

        public MainForm()
        {
            Text = "SUNTEK SK6W 80mm ESC/POS Printer & LED Verification Demo";
            Size = new Size(1060, 780);
            MinimumSize = new Size(980, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            BuildLayout();
            InitializePrinterSdk();
            RefreshUsbPrinters();
            RefreshComPorts();
            UpdatePrinterUiState();
            UpdateLedUiState();
            FormClosing += MainForm_FormClosing;
        }

        private void BuildLayout()
        {
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 148;
            topPanel.Padding = new Padding(10, 8, 10, 4);

            GroupBox grpConn = BuildConnectionGroup();
            grpConn.Dock = DockStyle.Fill;
            topPanel.Controls.Add(grpConn);

            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 185;
            bottomPanel.Padding = new Padding(10, 4, 10, 10);

            GroupBox grpLog = BuildLogGroup();
            grpLog.Dock = DockStyle.Fill;
            bottomPanel.Controls.Add(grpLog);

            Panel midPanel = new Panel();
            midPanel.Dock = DockStyle.Fill;
            midPanel.Padding = new Padding(10, 4, 10, 4);

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.TabPages.Add(BuildTextStylesTab());
            tabs.TabPages.Add(BuildReceiptsSuitesTab());
            tabs.TabPages.Add(BuildBarcodes2dTab());
            tabs.TabPages.Add(BuildImageHardwareTab());
            tabs.TabPages.Add(BuildLedTab());
            midPanel.Controls.Add(tabs);

            Controls.Add(midPanel);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
        }

        private GroupBox BuildConnectionGroup()
        {
            GroupBox grp = new GroupBox();
            grp.Text = "Printer Port Connection (printer.sdk.dll ESC)";

            _rbUsb = new RadioButton();
            _rbUsb.Text = "USB";
            _rbUsb.Location = new Point(14, 24);
            _rbUsb.Size = new Size(55, 22);
            _rbUsb.Checked = true;

            _cbUsb = new ComboBox();
            _cbUsb.Location = new Point(74, 23);
            _cbUsb.Size = new Size(255, 23);
            _cbUsb.DropDownStyle = ComboBoxStyle.DropDown;

            _btnRefreshUsb = new Button();
            _btnRefreshUsb.Text = "Refresh";
            _btnRefreshUsb.Location = new Point(335, 22);
            _btnRefreshUsb.Size = new Size(68, 25);
            _btnRefreshUsb.Click += delegate { RefreshUsbPrinters(); };

            _rbCom = new RadioButton();
            _rbCom.Text = "COM";
            _rbCom.Location = new Point(14, 58);
            _rbCom.Size = new Size(55, 22);

            _cbCom = new ComboBox();
            _cbCom.Location = new Point(74, 57);
            _cbCom.Size = new Size(105, 23);

            _cbBaud = new ComboBox();
            _cbBaud.Location = new Point(185, 57);
            _cbBaud.Size = new Size(90, 23);
            _cbBaud.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            _cbBaud.SelectedItem = "115200";

            _rbLpt = new RadioButton();
            _rbLpt.Text = "LPT";
            _rbLpt.Location = new Point(285, 58);
            _rbLpt.Size = new Size(48, 22);

            _cbLpt = new ComboBox();
            _cbLpt.Location = new Point(335, 57);
            _cbLpt.Size = new Size(68, 23);
            _cbLpt.Items.AddRange(new object[] { "LPT1", "LPT2", "LPT3" });
            _cbLpt.SelectedIndex = 0;

            _rbNet = new RadioButton();
            _rbNet.Text = "NET";
            _rbNet.Location = new Point(14, 92);
            _rbNet.Size = new Size(55, 22);

            _tbIp = new TextBox();
            _tbIp.Location = new Point(74, 91);
            _tbIp.Size = new Size(160, 23);
            _tbIp.Text = "192.0.2.10";

            Label lblColon = new Label();
            lblColon.Text = "Port:";
            lblColon.Location = new Point(242, 94);
            lblColon.Size = new Size(36, 20);

            _tbNetPort = new TextBox();
            _tbNetPort.Location = new Point(280, 91);
            _tbNetPort.Size = new Size(60, 23);
            _tbNetPort.Text = "9100";

            _btnOpen = new Button();
            _btnOpen.Text = "Open Port";
            _btnOpen.Location = new Point(430, 22);
            _btnOpen.Size = new Size(110, 32);
            _btnOpen.Click += BtnOpen_Click;

            _btnClose = new Button();
            _btnClose.Text = "Close Port";
            _btnClose.Location = new Point(548, 22);
            _btnClose.Size = new Size(110, 32);
            _btnClose.Click += BtnClose_Click;

            _btnStatus = new Button();
            _btnStatus.Text = "GetPrinterState";
            _btnStatus.Location = new Point(430, 62);
            _btnStatus.Size = new Size(110, 30);
            _btnStatus.Click += delegate { RunPrinterAction("GetPrinterState", CheckStateAction); };

            _btnSelfTest = new Button();
            _btnSelfTest.Text = "Print Self-Test";
            _btnSelfTest.Location = new Point(548, 62);
            _btnSelfTest.Size = new Size(110, 30);
            _btnSelfTest.Click += delegate
            {
                RunPrinterAction("PrintSelfTest", delegate
                {
                    int rc = PrinterSdkNative.PrintSelfTest(_printer);
                    Log("PrintSelfTest -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            _btnInit = new Button();
            _btnInit.Text = "Initialize (ESC @)";
            _btnInit.Location = new Point(666, 62);
            _btnInit.Size = new Size(125, 30);
            _btnInit.Click += delegate
            {
                RunPrinterAction("PrinterInitialize", delegate
                {
                    int rc = PrinterSdkNative.PrinterInitialize(_printer);
                    Log("PrinterInitialize -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Label lblHint = new Label();
            lblHint.Text = "Tip: Select USB port from dropdown or type USB model name. Native Windows Spooler is bypassed.";
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(430, 102);
            lblHint.Size = new Size(570, 20);

            _printerActionControls.Add(_btnStatus);
            _printerActionControls.Add(_btnSelfTest);
            _printerActionControls.Add(_btnInit);

            grp.Controls.AddRange(new Control[]
            {
                _rbUsb, _cbUsb, _btnRefreshUsb,
                _rbCom, _cbCom, _cbBaud, _rbLpt, _cbLpt,
                _rbNet, _tbIp, lblColon, _tbNetPort,
                _btnOpen, _btnClose, _btnStatus, _btnSelfTest, _btnInit, lblHint
            });
            return grp;
        }

        private TabPage BuildTextStylesTab()
        {
            TabPage tp = new TabPage("1. Text & Typography");
            tp.Padding = new Padding(10);

            Label lblText = new Label();
            lblText.Text = "Custom Text:";
            lblText.Location = new Point(16, 18);
            lblText.Size = new Size(90, 20);

            _tbCustomText = new TextBox();
            _tbCustomText.Location = new Point(110, 15);
            _tbCustomText.Size = new Size(460, 65);
            _tbCustomText.Multiline = true;
            _tbCustomText.Text = "SUNTEK SK6W 80mm ESC/POS Print Style Test\r\nLine 2: 0123456789 ABCDEFG abcdefg";

            Label lblAlign = new Label();
            lblAlign.Text = "Align:";
            lblAlign.Location = new Point(16, 96);
            lblAlign.Size = new Size(50, 20);

            _cbAlign = new ComboBox();
            _cbAlign.Location = new Point(70, 93);
            _cbAlign.Size = new Size(100, 23);
            _cbAlign.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbAlign.Items.AddRange(new object[] { "0 - Left", "1 - Center", "2 - Right" });
            _cbAlign.SelectedIndex = 0;

            Label lblFont = new Label();
            lblFont.Text = "Font:";
            lblFont.Location = new Point(185, 96);
            lblFont.Size = new Size(42, 20);

            _cbFont = new ComboBox();
            _cbFont.Location = new Point(230, 93);
            _cbFont.Size = new Size(140, 23);
            _cbFont.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbFont.Items.AddRange(new object[] { "0 - Font A (12x24)", "1 - Font B (9x17)" });
            _cbFont.SelectedIndex = 0;

            _chkBold = new CheckBox();
            _chkBold.Text = "Bold";
            _chkBold.Location = new Point(385, 95);
            _chkBold.Size = new Size(60, 22);

            _chkInverse = new CheckBox();
            _chkInverse.Text = "Inverse (GS B)";
            _chkInverse.Location = new Point(450, 95);
            _chkInverse.Size = new Size(115, 22);

            Label lblUnder = new Label();
            lblUnder.Text = "Underline:";
            lblUnder.Location = new Point(16, 132);
            lblUnder.Size = new Size(70, 20);

            _cbUnderline = new ComboBox();
            _cbUnderline.Location = new Point(90, 129);
            _cbUnderline.Size = new Size(110, 23);
            _cbUnderline.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbUnderline.Items.AddRange(new object[] { "0 - Off", "1 - 1-dot", "2 - 2-dot" });
            _cbUnderline.SelectedIndex = 0;

            Label lblW = new Label();
            lblW.Text = "Width x:";
            lblW.Location = new Point(212, 132);
            lblW.Size = new Size(56, 20);

            _numWScale = new NumericUpDown();
            _numWScale.Location = new Point(270, 129);
            _numWScale.Size = new Size(50, 23);
            _numWScale.Minimum = 1;
            _numWScale.Maximum = 8;
            _numWScale.Value = 1;

            Label lblH = new Label();
            lblH.Text = "Height x:";
            lblH.Location = new Point(332, 132);
            lblH.Size = new Size(60, 20);

            _numHScale = new NumericUpDown();
            _numHScale.Location = new Point(394, 129);
            _numHScale.Size = new Size(50, 23);
            _numHScale.Minimum = 1;
            _numHScale.Maximum = 8;
            _numHScale.Value = 1;

            Label lblLs = new Label();
            lblLs.Text = "LineSpace:";
            lblLs.Location = new Point(16, 168);
            lblLs.Size = new Size(72, 20);

            _numLineSpace = new NumericUpDown();
            _numLineSpace.Location = new Point(90, 165);
            _numLineSpace.Size = new Size(60, 23);
            _numLineSpace.Minimum = 0;
            _numLineSpace.Maximum = 255;
            _numLineSpace.Value = 30;

            Label lblCp = new Label();
            lblCp.Text = "CharPitch:";
            lblCp.Location = new Point(165, 168);
            lblCp.Size = new Size(68, 20);

            _numCharPitch = new NumericUpDown();
            _numCharPitch.Location = new Point(236, 165);
            _numCharPitch.Size = new Size(55, 23);
            _numCharPitch.Minimum = 0;
            _numCharPitch.Maximum = 255;
            _numCharPitch.Value = 0;

            Label lblCodePage = new Label();
            lblCodePage.Text = "CodePage:";
            lblCodePage.Location = new Point(16, 204);
            lblCodePage.Size = new Size(72, 20);

            _cbCodePage = new ComboBox();
            _cbCodePage.Location = new Point(90, 201);
            _cbCodePage.Size = new Size(160, 23);
            _cbCodePage.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbCodePage.Items.AddRange(new object[]
            {
                "0 - PC437 (Std Europe)",
                "2 - PC850 (Multilingual)",
                "16 - WPC1252 (Latin-1)",
                "17 - PC866 (Cyrillic)",
                "18 - PC852 (Latin-2)",
                "19 - PC858 (Euro)"
            });
            _cbCodePage.SelectedIndex = 0;

            Label lblIntl = new Label();
            lblIntl.Text = "Intl Charset:";
            lblIntl.Location = new Point(265, 204);
            lblIntl.Size = new Size(80, 20);

            _cbIntl = new ComboBox();
            _cbIntl.Location = new Point(348, 201);
            _cbIntl.Size = new Size(140, 23);
            _cbIntl.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbIntl.Items.AddRange(new object[]
            {
                "0 - USA",
                "1 - France",
                "2 - Germany",
                "3 - UK",
                "8 - Japan",
                "15 - Chinese"
            });
            _cbIntl.SelectedIndex = 0;

            _chkCutAfterText = new CheckBox();
            _chkCutAfterText.Text = "Cut paper after printing";
            _chkCutAfterText.Location = new Point(16, 240);
            _chkCutAfterText.Size = new Size(180, 22);
            _chkCutAfterText.Checked = true;

            Button btnPrintCustom = new Button();
            btnPrintCustom.Text = "Print Custom Styled Text";
            btnPrintCustom.Location = new Point(620, 15);
            btnPrintCustom.Size = new Size(320, 42);
            btnPrintCustom.Click += BtnPrintCustomText_Click;

            Button btnMatrix = new Button();
            btnMatrix.Text = "Print Full Typography Matrix (All Styles)";
            btnMatrix.Location = new Point(620, 70);
            btnMatrix.Size = new Size(320, 42);
            btnMatrix.Click += delegate
            {
                RunPrinterAction("PrintTypographyMatrix", delegate { EscPosTestSuites.PrintTypographyMatrix(_printer, Log); });
            };

            Button btnMultiLang = new Button();
            btnMultiLang.Text = "Print Multi-Language / GB18030 Test";
            btnMultiLang.Location = new Point(620, 125);
            btnMultiLang.Size = new Size(320, 42);
            btnMultiLang.Click += delegate
            {
                RunPrinterAction("PrintMultiLanguageSample", delegate { EscPosTestSuites.PrintMultiLanguageSample(_printer, Log); });
            };

            _printerActionControls.Add(btnPrintCustom);
            _printerActionControls.Add(btnMatrix);
            _printerActionControls.Add(btnMultiLang);

            tp.Controls.AddRange(new Control[]
            {
                lblText, _tbCustomText, lblAlign, _cbAlign, lblFont, _cbFont, _chkBold, _chkInverse,
                lblUnder, _cbUnderline, lblW, _numWScale, lblH, _numHScale,
                lblLs, _numLineSpace, lblCp, _numCharPitch, lblCodePage, _cbCodePage, lblIntl, _cbIntl,
                _chkCutAfterText, btnPrintCustom, btnMatrix, btnMultiLang
            });
            return tp;
        }

        private TabPage BuildReceiptsSuitesTab()
        {
            TabPage tp = new TabPage("2. Receipts & Suites");
            tp.Padding = new Padding(14);

            Button btnRetail = new Button();
            btnRetail.Text = "Print 80mm Retail Receipt (Header + Table + QR + Barcode + Cut)";
            btnRetail.Location = new Point(20, 22);
            btnRetail.Size = new Size(460, 46);
            btnRetail.Click += delegate
            {
                RunPrinterAction("PrintRetailReceipt", delegate { EscPosTestSuites.PrintRetailReceipt(_printer, Log); });
            };

            Button btnKitchen = new Button();
            btnKitchen.Text = "Print Queue / Kitchen Order Ticket (Inverse + 3x3 + Beep)";
            btnKitchen.Location = new Point(20, 82);
            btnKitchen.Size = new Size(460, 46);
            btnKitchen.Click += delegate
            {
                RunPrinterAction("PrintKitchenQueueTicket", delegate { EscPosTestSuites.PrintKitchenQueueTicket(_printer, Log); });
            };

            Button btnPageMode = new Button();
            btnPageMode.Text = "Print Page Mode Layout Demo (576x320 Area + Rotated Text)";
            btnPageMode.Location = new Point(20, 142);
            btnPageMode.Size = new Size(460, 46);
            btnPageMode.Click += delegate
            {
                RunPrinterAction("PrintPageModeDemo", delegate { EscPosTestSuites.PrintPageModeDemo(_printer, Log); });
            };

            Button btnSuite = new Button();
            btnSuite.Text = "RUN ALL-IN-ONE FULL VERIFICATION SUITE (Recommended)";
            btnSuite.Font = new Font(Font, FontStyle.Bold);
            btnSuite.Location = new Point(20, 212);
            btnSuite.Size = new Size(460, 56);
            btnSuite.Click += delegate
            {
                RunPrinterAction("RunAllInOneTestSuite", delegate { EscPosTestSuites.RunAllInOneTestSuite(_printer, Log); });
            };

            Label lblDesc = new Label();
            lblDesc.Location = new Point(510, 24);
            lblDesc.Size = new Size(460, 240);
            lblDesc.Text =
                "Suite Coverage:\r\n\r\n" +
                "- Retail Receipt: tests 48-column 80mm alignment, bold totals, QR code, CODE128, and partial cut.\r\n\r\n" +
                "- Queue Ticket: tests white-on-black inverse header, 3x3 oversized order ID, and buzzer beep.\r\n\r\n" +
                "- Page Mode: tests SelectPageMode, SetPrintAreaInPageMode(0,0,576,320), direction rotation, and PrintAndReturnStandardMode.\r\n\r\n" +
                "- All-In-One Suite: sequentially runs status check, full typography matrix, retail receipt, all 9 1D barcodes, SDK+Raw QR/PDF417, and generated test bitmap.";

            _printerActionControls.Add(btnRetail);
            _printerActionControls.Add(btnKitchen);
            _printerActionControls.Add(btnPageMode);
            _printerActionControls.Add(btnSuite);

            tp.Controls.AddRange(new Control[] { btnRetail, btnKitchen, btnPageMode, btnSuite, lblDesc });
            return tp;
        }

        private TabPage BuildBarcodes2dTab()
        {
            TabPage tp = new TabPage("3. Barcodes & 2D Codes");

            GroupBox grp1d = new GroupBox();
            grp1d.Text = "1D Barcodes (PrintBarCode)";
            grp1d.Location = new Point(14, 12);
            grp1d.Size = new Size(480, 325);

            Label lblType = new Label();
            lblType.Text = "Symbology:";
            lblType.Location = new Point(14, 28);
            lblType.Size = new Size(78, 20);

            _cbBarcodeType = new ComboBox();
            _cbBarcodeType.Location = new Point(98, 25);
            _cbBarcodeType.Size = new Size(210, 23);
            _cbBarcodeType.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbBarcodeType.Items.AddRange(new object[]
            {
                "65 - UPC-A",
                "66 - UPC-E",
                "67 - EAN13 / JAN13",
                "68 - EAN8 / JAN8",
                "69 - CODE39",
                "70 - ITF",
                "71 - CODABAR",
                "72 - CODE93",
                "73 - CODE128"
            });
            _cbBarcodeType.SelectedIndexChanged += CbBarcodeType_SelectedIndexChanged;

            Label lblBData = new Label();
            lblBData.Text = "Payload:";
            lblBData.Location = new Point(14, 62);
            lblBData.Size = new Size(78, 20);

            _tbBarcodeData = new TextBox();
            _tbBarcodeData.Location = new Point(98, 59);
            _tbBarcodeData.Size = new Size(260, 23);

            Label lblBW = new Label();
            lblBW.Text = "Width (1-6):";
            lblBW.Location = new Point(14, 96);
            lblBW.Size = new Size(78, 20);

            _numBarcodeW = new NumericUpDown();
            _numBarcodeW.Location = new Point(98, 93);
            _numBarcodeW.Size = new Size(58, 23);
            _numBarcodeW.Minimum = 1;
            _numBarcodeW.Maximum = 6;
            _numBarcodeW.Value = 3;

            Label lblBH = new Label();
            lblBH.Text = "Height:";
            lblBH.Location = new Point(170, 96);
            lblBH.Size = new Size(52, 20);

            _numBarcodeH = new NumericUpDown();
            _numBarcodeH.Location = new Point(226, 93);
            _numBarcodeH.Size = new Size(64, 23);
            _numBarcodeH.Minimum = 1;
            _numBarcodeH.Maximum = 255;
            _numBarcodeH.Value = 100;

            Label lblHri = new Label();
            lblHri.Text = "HRI Text:";
            lblHri.Location = new Point(14, 130);
            lblHri.Size = new Size(78, 20);

            _cbBarcodeHri = new ComboBox();
            _cbBarcodeHri.Location = new Point(98, 127);
            _cbBarcodeHri.Size = new Size(180, 23);
            _cbBarcodeHri.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbBarcodeHri.Items.AddRange(new object[] { "0 - None", "1 - Above", "2 - Below", "3 - Both" });
            _cbBarcodeHri.SelectedIndex = 2;

            _cbBarcodeType.SelectedIndex = 8; // triggers default payload

            Button btnPrint1d = new Button();
            btnPrint1d.Text = "Print Selected 1D Barcode + Cut";
            btnPrint1d.Location = new Point(16, 175);
            btnPrint1d.Size = new Size(440, 42);
            btnPrint1d.Click += BtnPrintSingleBarcode_Click;

            Button btnPrintAll1d = new Button();
            btnPrintAll1d.Text = "Print All 9 Barcode Symbologies + Cut";
            btnPrintAll1d.Location = new Point(16, 230);
            btnPrintAll1d.Size = new Size(440, 42);
            btnPrintAll1d.Click += delegate
            {
                RunPrinterAction("PrintAllBarcodes", delegate { EscPosTestSuites.PrintAllBarcodes(_printer, Log); });
            };

            grp1d.Controls.AddRange(new Control[]
            {
                lblType, _cbBarcodeType, lblBData, _tbBarcodeData,
                lblBW, _numBarcodeW, lblBH, _numBarcodeH,
                lblHri, _cbBarcodeHri, btnPrint1d, btnPrintAll1d
            });

            GroupBox grp2d = new GroupBox();
            grp2d.Text = "2D Codes (QR Code & PDF417)";
            grp2d.Location = new Point(510, 12);
            grp2d.Size = new Size(480, 325);

            Label lbl2d = new Label();
            lbl2d.Text = "2D Content:";
            lbl2d.Location = new Point(14, 28);
            lbl2d.Size = new Size(80, 20);

            _tb2dData = new TextBox();
            _tb2dData.Location = new Point(100, 25);
            _tb2dData.Size = new Size(356, 65);
            _tb2dData.Multiline = true;
            _tb2dData.Text = "https://www.suntekai.com";

            Label lbl2dSize = new Label();
            lbl2dSize.Text = "Module Size:";
            lbl2dSize.Location = new Point(14, 106);
            lbl2dSize.Size = new Size(84, 20);

            _num2dSize = new NumericUpDown();
            _num2dSize.Location = new Point(100, 103);
            _num2dSize.Size = new Size(64, 23);
            _num2dSize.Minimum = 1;
            _num2dSize.Maximum = 16;
            _num2dSize.Value = 8;

            Label lblEcc = new Label();
            lblEcc.Text = "ECC Level:";
            lblEcc.Location = new Point(185, 106);
            lblEcc.Size = new Size(72, 20);

            _cb2dEcc = new ComboBox();
            _cb2dEcc.Location = new Point(260, 103);
            _cb2dEcc.Size = new Size(135, 23);
            _cb2dEcc.DropDownStyle = ComboBoxStyle.DropDownList;
            _cb2dEcc.Items.AddRange(new object[] { "48 - L (7%)", "49 - M (15%)", "50 - Q (25%)", "51 - H (30%)" });
            _cb2dEcc.SelectedIndex = 1;

            Button btnSdkQr = new Button();
            btnSdkQr.Text = "Print QR Code (SDK PrintSymbol type=49)";
            btnSdkQr.Location = new Point(16, 150);
            btnSdkQr.Size = new Size(440, 40);
            btnSdkQr.Click += delegate
            {
                RunPrinterAction("PrintSdkQr", delegate
                {
                    int ecc = 48 + _cb2dEcc.SelectedIndex;
                    int sz = (int)_num2dSize.Value;
                    PrinterSdkNative.PrinterInitialize(_printer);
                    PrinterSdkNative.PrintText(_printer, "QR Code (SDK PrintSymbol 49)\r\n", 1, 0x00);
                    int rc = PrinterSdkNative.PrintSymbol(_printer, 49, _tb2dData.Text, ecc, sz, sz, 1);
                    PrinterSdkNative.SetAlign(_printer, 0);
                    PrinterSdkNative.FeedLine(_printer, 4);
                    PrinterSdkNative.CutPaper(_printer, 1);
                    Log("PrintSymbol(49) -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Button btnRawQr = new Button();
            btnRawQr.Text = "Print QR Code (Raw ESC/POS GS ( k via WriteData)";
            btnRawQr.Location = new Point(16, 202);
            btnRawQr.Size = new Size(440, 40);
            btnRawQr.Click += delegate
            {
                RunPrinterAction("PrintRawQr", delegate
                {
                    int ecc = 48 + _cb2dEcc.SelectedIndex;
                    int sz = (int)_num2dSize.Value;
                    PrinterSdkNative.PrinterInitialize(_printer);
                    PrinterSdkNative.PrintText(_printer, "QR Code (Raw GS ( k)\r\n", 1, 0x00);
                    EscPosTestSuites.PrintRawQrCode(_printer, _tb2dData.Text, sz, ecc, 1, Log);
                    PrinterSdkNative.FeedLine(_printer, 4);
                    PrinterSdkNative.CutPaper(_printer, 1);
                });
            };

            Button btnPdf417 = new Button();
            btnPdf417.Text = "Print PDF417 (SDK PrintSymbol type=48)";
            btnPdf417.Location = new Point(16, 254);
            btnPdf417.Size = new Size(440, 40);
            btnPdf417.Click += delegate
            {
                RunPrinterAction("PrintPdf417", delegate
                {
                    int ecc = 48 + _cb2dEcc.SelectedIndex;
                    int sz = (int)_num2dSize.Value;
                    PrinterSdkNative.PrinterInitialize(_printer);
                    PrinterSdkNative.PrintText(_printer, "PDF417 (SDK PrintSymbol 48)\r\n", 1, 0x00);
                    int rc = PrinterSdkNative.PrintSymbol(_printer, 48, _tb2dData.Text, ecc, sz, 6, 1);
                    PrinterSdkNative.SetAlign(_printer, 0);
                    PrinterSdkNative.FeedLine(_printer, 4);
                    PrinterSdkNative.CutPaper(_printer, 1);
                    Log("PrintSymbol(48) -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            grp2d.Controls.AddRange(new Control[]
            {
                lbl2d, _tb2dData, lbl2dSize, _num2dSize, lblEcc, _cb2dEcc,
                btnSdkQr, btnRawQr, btnPdf417
            });

            _printerActionControls.Add(btnPrint1d);
            _printerActionControls.Add(btnPrintAll1d);
            _printerActionControls.Add(btnSdkQr);
            _printerActionControls.Add(btnRawQr);
            _printerActionControls.Add(btnPdf417);

            tp.Controls.Add(grp1d);
            tp.Controls.Add(grp2d);
            return tp;
        }

        private TabPage BuildImageHardwareTab()
        {
            TabPage tp = new TabPage("4. Image, Cutter & Raw HEX");

            GroupBox grpImg = new GroupBox();
            grpImg.Text = "Bitmap / Photo Printing (Auto-Scale <= 576px + Banded GS v 0)";
            grpImg.Location = new Point(14, 12);
            grpImg.Size = new Size(480, 325);

            _tbImagePath = new TextBox();
            _tbImagePath.Location = new Point(14, 26);
            _tbImagePath.Size = new Size(365, 23);

            Button btnBrowse = new Button();
            btnBrowse.Text = "Browse...";
            btnBrowse.Location = new Point(386, 25);
            btnBrowse.Size = new Size(78, 25);
            btnBrowse.Click += BtnBrowseImage_Click;

            Label lblScale = new Label();
            lblScale.Text = "Scale:";
            lblScale.Location = new Point(14, 62);
            lblScale.Size = new Size(44, 20);

            _cbImageScale = new ComboBox();
            _cbImageScale.Location = new Point(60, 59);
            _cbImageScale.Size = new Size(138, 23);
            _cbImageScale.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbImageScale.Items.AddRange(new object[]
            {
                "0 - Normal",
                "1 - Double Width",
                "2 - Double Height",
                "3 - Quadruple (2x2)"
            });
            _cbImageScale.SelectedIndex = 0;

            Label lblMaxW = new Label();
            lblMaxW.Text = "Max px:";
            lblMaxW.Location = new Point(204, 62);
            lblMaxW.Size = new Size(50, 20);

            _numMaxImgW = new NumericUpDown();
            _numMaxImgW.Location = new Point(256, 59);
            _numMaxImgW.Size = new Size(58, 23);
            _numMaxImgW.Minimum = 64;
            _numMaxImgW.Maximum = 576;
            _numMaxImgW.Increment = 8;
            _numMaxImgW.Value = 576;

            _chkDither = new CheckBox();
            _chkDither.Text = "Dithering";
            _chkDither.Location = new Point(322, 61);
            _chkDither.Size = new Size(140, 22);
            _chkDither.Checked = true;

            _picPreview = new PictureBox();
            _picPreview.Location = new Point(14, 94);
            _picPreview.Size = new Size(450, 125);
            _picPreview.BorderStyle = BorderStyle.FixedSingle;
            _picPreview.SizeMode = PictureBoxSizeMode.Zoom;

            Button btnPrintImg = new Button();
            btnPrintImg.Text = "Print Selected Image (Safe Banded)";
            btnPrintImg.Location = new Point(14, 230);
            btnPrintImg.Size = new Size(218, 40);
            btnPrintImg.Click += BtnPrintImage_Click;

            Button btnGenImg = new Button();
            btnGenImg.Text = "Generate & Print Test Logo (SDK)";
            btnGenImg.Location = new Point(246, 230);
            btnGenImg.Size = new Size(218, 40);
            btnGenImg.Click += BtnGenPrintLogo_Click;

            grpImg.Controls.AddRange(new Control[]
            {
                _tbImagePath, btnBrowse, lblScale, _cbImageScale, lblMaxW, _numMaxImgW, _chkDither,
                _picPreview, btnPrintImg, btnGenImg
            });

            GroupBox grpHw = new GroupBox();
            grpHw.Text = "Paper Feed, Cutter, Cash Drawer, Beep & Raw HEX";
            grpHw.Location = new Point(510, 12);
            grpHw.Size = new Size(480, 325);

            _numFeedLines = new NumericUpDown();
            _numFeedLines.Location = new Point(14, 28);
            _numFeedLines.Size = new Size(60, 23);
            _numFeedLines.Minimum = 1;
            _numFeedLines.Maximum = 50;
            _numFeedLines.Value = 4;

            Button btnFeed = new Button();
            btnFeed.Text = "Feed Lines";
            btnFeed.Location = new Point(82, 26);
            btnFeed.Size = new Size(105, 27);
            btnFeed.Click += delegate
            {
                RunPrinterAction("FeedLine", delegate
                {
                    int rc = PrinterSdkNative.FeedLine(_printer, (int)_numFeedLines.Value);
                    Log("FeedLine -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Button btnCutPartial = new Button();
            btnCutPartial.Text = "Partial Cut (1)";
            btnCutPartial.Location = new Point(198, 26);
            btnCutPartial.Size = new Size(125, 27);
            btnCutPartial.Click += delegate
            {
                RunPrinterAction("CutPaper(1)", delegate
                {
                    int rc = PrinterSdkNative.CutPaper(_printer, 1);
                    Log("CutPaper(1) -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Button btnCutFull = new Button();
            btnCutFull.Text = "Cut Mode (0)";
            btnCutFull.Location = new Point(332, 26);
            btnCutFull.Size = new Size(130, 27);
            btnCutFull.Click += delegate
            {
                RunPrinterAction("CutPaper(0)", delegate
                {
                    int rc = PrinterSdkNative.CutPaper(_printer, 0);
                    Log("CutPaper(0) -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            _numCutDist = new NumericUpDown();
            _numCutDist.Location = new Point(14, 65);
            _numCutDist.Size = new Size(60, 23);
            _numCutDist.Minimum = 0;
            _numCutDist.Maximum = 255;
            _numCutDist.Value = 10;

            Button btnCutDist = new Button();
            btnCutDist.Text = "CutWithDistance";
            btnCutDist.Location = new Point(82, 63);
            btnCutDist.Size = new Size(120, 27);
            btnCutDist.Click += delegate
            {
                RunPrinterAction("CutPaperWithDistance", delegate
                {
                    int rc = PrinterSdkNative.CutPaperWithDistance(_printer, (int)_numCutDist.Value);
                    Log("CutPaperWithDistance -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Button btnDrawer1 = new Button();
            btnDrawer1.Text = "Cash Drawer Pin 2";
            btnDrawer1.Location = new Point(210, 63);
            btnDrawer1.Size = new Size(125, 27);
            btnDrawer1.Click += delegate
            {
                RunPrinterAction("OpenCashDrawer(Pin2)", delegate
                {
                    int rc = PrinterSdkNative.OpenCashDrawer(_printer, 0, 25, 255);
                    Log("OpenCashDrawer(0) -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Button btnDrawer2 = new Button();
            btnDrawer2.Text = "Cash Drawer Pin 5";
            btnDrawer2.Location = new Point(342, 63);
            btnDrawer2.Size = new Size(120, 27);
            btnDrawer2.Click += delegate
            {
                RunPrinterAction("OpenCashDrawer(Pin5)", delegate
                {
                    int rc = PrinterSdkNative.OpenCashDrawer(_printer, 1, 25, 255);
                    Log("OpenCashDrawer(1) -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Button btnBeep = new Button();
            btnBeep.Text = "Beep (2x)";
            btnBeep.Location = new Point(14, 102);
            btnBeep.Size = new Size(120, 28);
            btnBeep.Click += delegate
            {
                RunPrinterAction("ESC_Beep", delegate
                {
                    int rc = PrinterSdkNative.ESC_Beep(_printer, 2, 2);
                    Log("ESC_Beep -> " + PrinterSdkNative.FormatErrorCode(rc));
                });
            };

            Button btnRtStatus = new Button();
            btnRtStatus.Text = "Query Real-Time Status (DLE EOT 1..4)";
            btnRtStatus.Location = new Point(144, 102);
            btnRtStatus.Size = new Size(318, 28);
            btnRtStatus.Click += delegate
            {
                RunPrinterAction("QueryRealtimeStatusRaw", delegate { EscPosTestSuites.QueryRealtimeStatusRaw(_printer, Log); });
            };

            Label lblHex = new Label();
            lblHex.Text = "Raw ESC/POS HEX Bytes (space-separated or continuous):";
            lblHex.Location = new Point(14, 146);
            lblHex.Size = new Size(440, 20);

            _tbRawHex = new TextBox();
            _tbRawHex.Location = new Point(14, 170);
            _tbRawHex.Size = new Size(448, 86);
            _tbRawHex.Multiline = true;
            _tbRawHex.Text = "1B 40 1B 61 01 53 55 4E 54 45 4B 20 48 45 58 20 54 45 53 54 0A 0A 0A 1D 56 01";

            Button btnSendHex = new Button();
            btnSendHex.Text = "Send Raw HEX (WriteData)";
            btnSendHex.Location = new Point(14, 266);
            btnSendHex.Size = new Size(448, 36);
            btnSendHex.Click += BtnSendRawHex_Click;

            grpHw.Controls.AddRange(new Control[]
            {
                _numFeedLines, btnFeed, btnCutPartial, btnCutFull,
                _numCutDist, btnCutDist, btnDrawer1, btnDrawer2,
                btnBeep, btnRtStatus, lblHex, _tbRawHex, btnSendHex
            });

            _printerActionControls.Add(btnPrintImg);
            _printerActionControls.Add(btnGenImg);
            _printerActionControls.Add(btnFeed);
            _printerActionControls.Add(btnCutPartial);
            _printerActionControls.Add(btnCutFull);
            _printerActionControls.Add(btnCutDist);
            _printerActionControls.Add(btnDrawer1);
            _printerActionControls.Add(btnDrawer2);
            _printerActionControls.Add(btnBeep);
            _printerActionControls.Add(btnRtStatus);
            _printerActionControls.Add(btnSendHex);

            tp.Controls.Add(grpImg);
            tp.Controls.Add(grpHw);
            return tp;
        }

        private TabPage BuildLedTab()
        {
            TabPage tp = new TabPage("5. WS2812B LED Strip");

            GroupBox grpPort = new GroupBox();
            grpPort.Text = "LED Controller Serial Port (115200 bps, 8N1)";
            grpPort.Location = new Point(14, 12);
            grpPort.Size = new Size(975, 68);

            Label lblCom = new Label();
            lblCom.Text = "COM Port:";
            lblCom.Location = new Point(16, 28);
            lblCom.Size = new Size(68, 20);

            _cbLedCom = new ComboBox();
            _cbLedCom.Location = new Point(88, 25);
            _cbLedCom.Size = new Size(120, 23);

            Button btnRefreshCom = new Button();
            btnRefreshCom.Text = "Refresh";
            btnRefreshCom.Location = new Point(216, 24);
            btnRefreshCom.Size = new Size(72, 25);
            btnRefreshCom.Click += delegate { RefreshComPorts(); };

            _btnLedOpen = new Button();
            _btnLedOpen.Text = "Open LED Port";
            _btnLedOpen.Location = new Point(304, 22);
            _btnLedOpen.Size = new Size(115, 29);
            _btnLedOpen.Click += BtnLedOpen_Click;

            _btnLedClose = new Button();
            _btnLedClose.Text = "Close LED Port";
            _btnLedClose.Location = new Point(428, 22);
            _btnLedClose.Size = new Size(115, 29);
            _btnLedClose.Click += BtnLedClose_Click;

            Button btnLedInfo = new Button();
            btnLedInfo.Text = "GET_INFO (09)";
            btnLedInfo.Location = new Point(570, 22);
            btnLedInfo.Size = new Size(115, 29);
            btnLedInfo.Click += delegate { RunLedCommand("GET_INFO", delegate { return _led.GetInfo(); }); };

            Button btnLedStatus = new Button();
            btnLedStatus.Text = "GET_STATUS (08)";
            btnLedStatus.Location = new Point(692, 22);
            btnLedStatus.Size = new Size(130, 29);
            btnLedStatus.Click += delegate { RunLedCommand("GET_STATUS", delegate { return _led.GetStatus(); }); };

            Button btnLedGetDef = new Button();
            btnLedGetDef.Text = "GET_DEFAULT (0B)";
            btnLedGetDef.Location = new Point(830, 22);
            btnLedGetDef.Size = new Size(130, 29);
            btnLedGetDef.Click += delegate { RunLedCommand("GET_DEFAULT", delegate { return _led.GetDefault(); }); };

            grpPort.Controls.AddRange(new Control[]
            {
                lblCom, _cbLedCom, btnRefreshCom, _btnLedOpen, _btnLedClose, btnLedInfo, btnLedStatus, btnLedGetDef
            });

            GroupBox grpStatic = new GroupBox();
            grpStatic.Text = "Static Color & Brightness (CMD 01 / 03)";
            grpStatic.Location = new Point(14, 90);
            grpStatic.Size = new Size(480, 245);

            string[] presetNames = new string[] { "Red", "Green", "Blue", "White", "Yellow", "Cyan", "Orange" };
            byte[][] presetRgb = new byte[][]
            {
                new byte[] { 255, 0, 0 },
                new byte[] { 0, 255, 0 },
                new byte[] { 0, 0, 255 },
                new byte[] { 255, 255, 255 },
                new byte[] { 255, 255, 0 },
                new byte[] { 0, 255, 255 },
                new byte[] { 255, 128, 0 }
            };

            for (int i = 0; i < presetNames.Length; i++)
            {
                Button bPreset = new Button();
                bPreset.Text = presetNames[i];
                bPreset.Location = new Point(14 + (i % 4) * 114, 28 + (i / 4) * 38);
                bPreset.Size = new Size(106, 30);
                byte r = presetRgb[i][0];
                byte g = presetRgb[i][1];
                byte b = presetRgb[i][2];
                string pname = presetNames[i];
                bPreset.Click += delegate
                {
                    _numLedR.Value = r;
                    _numLedG.Value = g;
                    _numLedB.Value = b;
                    byte br = (byte)_trkBrightness.Value;
                    RunLedCommand("SET_STATIC " + pname, delegate { return _led.SetStatic(r, g, b, br); });
                };
                _ledActionControls.Add(bPreset);
                grpStatic.Controls.Add(bPreset);
            }

            Label lblRgb = new Label();
            lblRgb.Text = "Custom RGB:";
            lblRgb.Location = new Point(14, 114);
            lblRgb.Size = new Size(84, 20);

            _numLedR = new NumericUpDown();
            _numLedR.Location = new Point(100, 111);
            _numLedR.Size = new Size(56, 23);
            _numLedR.Maximum = 255;
            _numLedR.Value = 255;

            _numLedG = new NumericUpDown();
            _numLedG.Location = new Point(164, 111);
            _numLedG.Size = new Size(56, 23);
            _numLedG.Maximum = 255;
            _numLedG.Value = 128;

            _numLedB = new NumericUpDown();
            _numLedB.Location = new Point(228, 111);
            _numLedB.Size = new Size(56, 23);
            _numLedB.Maximum = 255;
            _numLedB.Value = 0;

            Button btnSetCustom = new Button();
            btnSetCustom.Text = "Apply Static RGB";
            btnSetCustom.Location = new Point(298, 109);
            btnSetCustom.Size = new Size(160, 28);
            btnSetCustom.Click += delegate
            {
                RunLedCommand("SET_STATIC Custom", delegate
                {
                    return _led.SetStatic((byte)_numLedR.Value, (byte)_numLedG.Value, (byte)_numLedB.Value, (byte)_trkBrightness.Value);
                });
            };

            Label lblBr = new Label();
            lblBr.Text = "Brightness:";
            lblBr.Location = new Point(14, 155);
            lblBr.Size = new Size(76, 20);

            _trkBrightness = new TrackBar();
            _trkBrightness.Location = new Point(92, 148);
            _trkBrightness.Size = new Size(210, 45);
            _trkBrightness.Minimum = 0;
            _trkBrightness.Maximum = 255;
            _trkBrightness.TickFrequency = 32;
            _trkBrightness.Value = 200;
            _trkBrightness.ValueChanged += delegate { _lblBrightnessVal.Text = _trkBrightness.Value.ToString(); };

            _lblBrightnessVal = new Label();
            _lblBrightnessVal.Text = "200";
            _lblBrightnessVal.Location = new Point(308, 155);
            _lblBrightnessVal.Size = new Size(38, 20);

            Button btnApplyBr = new Button();
            btnApplyBr.Text = "Set Brightness";
            btnApplyBr.Location = new Point(350, 150);
            btnApplyBr.Size = new Size(110, 28);
            btnApplyBr.Click += delegate
            {
                RunLedCommand("SET_BRIGHTNESS", delegate { return _led.SetBrightness((byte)_trkBrightness.Value); });
            };

            Button btnLedOn = new Button();
            btnLedOn.Text = "Power ON (07 01)";
            btnLedOn.Location = new Point(14, 198);
            btnLedOn.Size = new Size(140, 32);
            btnLedOn.Click += delegate { RunLedCommand("POWER_ON", delegate { return _led.SetPower(true); }); };

            Button btnLedOff = new Button();
            btnLedOff.Text = "Power OFF (07 00)";
            btnLedOff.Location = new Point(164, 198);
            btnLedOff.Size = new Size(140, 32);
            btnLedOff.Click += delegate { RunLedCommand("POWER_OFF", delegate { return _led.SetPower(false); }); };

            Button btnSaveDef = new Button();
            btnSaveDef.Text = "Save Power-On Default";
            btnSaveDef.Location = new Point(314, 198);
            btnSaveDef.Size = new Size(148, 32);
            btnSaveDef.Click += delegate { RunLedCommand("SAVE_DEFAULT", delegate { return _led.SaveDefault(); }); };

            grpStatic.Controls.AddRange(new Control[]
            {
                lblRgb, _numLedR, _numLedG, _numLedB, btnSetCustom,
                lblBr, _trkBrightness, _lblBrightnessVal, btnApplyBr,
                btnLedOn, btnLedOff, btnSaveDef
            });

            GroupBox grpDyn = new GroupBox();
            grpDyn.Text = "Dynamic Effects & LED Count (CMD 02 / 04)";
            grpDyn.Location = new Point(510, 90);
            grpDyn.Size = new Size(480, 245);

            Label lblMode = new Label();
            lblMode.Text = "Effect Mode:";
            lblMode.Location = new Point(14, 32);
            lblMode.Size = new Size(85, 20);

            _cbLedMode = new ComboBox();
            _cbLedMode.Location = new Point(105, 29);
            _cbLedMode.Size = new Size(250, 23);
            _cbLedMode.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbLedMode.Items.AddRange(new object[]
            {
                "2 - Rainbow Flow",
                "3 - Single-Color Trail (uses RGB)",
                "4 - Rainbow Bounce (Dir=Bounce)"
            });
            _cbLedMode.SelectedIndex = 0;

            Label lblDir = new Label();
            lblDir.Text = "Direction:";
            lblDir.Location = new Point(14, 68);
            lblDir.Size = new Size(85, 20);

            _cbLedDir = new ComboBox();
            _cbLedDir.Location = new Point(105, 65);
            _cbLedDir.Size = new Size(160, 23);
            _cbLedDir.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbLedDir.Items.AddRange(new object[] { "0 - Forward", "1 - Reverse", "2 - Bounce" });
            _cbLedDir.SelectedIndex = 0;

            Label lblSpd = new Label();
            lblSpd.Text = "Speed:";
            lblSpd.Location = new Point(14, 108);
            lblSpd.Size = new Size(80, 20);

            _trkSpeed = new TrackBar();
            _trkSpeed.Location = new Point(100, 100);
            _trkSpeed.Size = new Size(210, 45);
            _trkSpeed.Minimum = 1;
            _trkSpeed.Maximum = 255;
            _trkSpeed.TickFrequency = 32;
            _trkSpeed.Value = 128;
            _trkSpeed.ValueChanged += delegate { _lblSpeedVal.Text = _trkSpeed.Value.ToString(); };

            _lblSpeedVal = new Label();
            _lblSpeedVal.Text = "128";
            _lblSpeedVal.Location = new Point(318, 108);
            _lblSpeedVal.Size = new Size(40, 20);

            Button btnRunEffect = new Button();
            btnRunEffect.Text = "Start Dynamic Effect (CMD 02)";
            btnRunEffect.Location = new Point(14, 148);
            btnRunEffect.Size = new Size(445, 36);
            btnRunEffect.Click += delegate
            {
                byte mode = (byte)(_cbLedMode.SelectedIndex + 2);
                byte dir = (mode == 4) ? (byte)2 : (byte)_cbLedDir.SelectedIndex;
                RunLedCommand("SET_EFFECT mode=" + mode, delegate
                {
                    return _led.SetEffect(mode, (byte)_numLedR.Value, (byte)_numLedG.Value, (byte)_numLedB.Value,
                        (byte)_trkBrightness.Value, (byte)_trkSpeed.Value, dir);
                });
            };

            Label lblCount = new Label();
            lblCount.Text = "LED Count (1..1024):";
            lblCount.Location = new Point(14, 202);
            lblCount.Size = new Size(135, 20);

            _numLedCount = new NumericUpDown();
            _numLedCount.Location = new Point(155, 199);
            _numLedCount.Size = new Size(80, 23);
            _numLedCount.Minimum = 1;
            _numLedCount.Maximum = 1024;
            _numLedCount.Value = 11;

            Button btnSetCount = new Button();
            btnSetCount.Text = "Set LED Count (CMD 04)";
            btnSetCount.Location = new Point(248, 196);
            btnSetCount.Size = new Size(211, 29);
            btnSetCount.Click += delegate
            {
                RunLedCommand("SET_LED_COUNT", delegate { return _led.SetLedCount((int)_numLedCount.Value); });
            };

            grpDyn.Controls.AddRange(new Control[]
            {
                lblMode, _cbLedMode, lblDir, _cbLedDir, lblSpd, _trkSpeed, _lblSpeedVal,
                btnRunEffect, lblCount, _numLedCount, btnSetCount
            });

            _ledActionControls.Add(btnLedInfo);
            _ledActionControls.Add(btnLedStatus);
            _ledActionControls.Add(btnLedGetDef);
            _ledActionControls.Add(btnSetCustom);
            _ledActionControls.Add(btnApplyBr);
            _ledActionControls.Add(btnLedOn);
            _ledActionControls.Add(btnLedOff);
            _ledActionControls.Add(btnSaveDef);
            _ledActionControls.Add(btnRunEffect);
            _ledActionControls.Add(btnSetCount);

            tp.Controls.Add(grpPort);
            tp.Controls.Add(grpStatic);
            tp.Controls.Add(grpDyn);
            return tp;
        }

        private GroupBox BuildLogGroup()
        {
            GroupBox grp = new GroupBox();
            grp.Text = "Execution Log";

            _tbLog = new TextBox();
            _tbLog.Location = new Point(10, 20);
            _tbLog.Size = new Size(920, 145);
            _tbLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _tbLog.Multiline = true;
            _tbLog.ReadOnly = true;
            _tbLog.ScrollBars = ScrollBars.Vertical;
            _tbLog.Font = new Font("Consolas", 9F, FontStyle.Regular);

            Button btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Location = new Point(940, 20);
            btnClear.Size = new Size(80, 28);
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Click += delegate { _tbLog.Clear(); };

            Button btnCopy = new Button();
            btnCopy.Text = "Copy";
            btnCopy.Location = new Point(940, 56);
            btnCopy.Size = new Size(80, 28);
            btnCopy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopy.Click += delegate
            {
                if (!string.IsNullOrEmpty(_tbLog.Text))
                {
                    Clipboard.SetText(_tbLog.Text);
                }
            };

            grp.Controls.Add(_tbLog);
            grp.Controls.Add(btnClear);
            grp.Controls.Add(btnCopy);
            return grp;
        }

        private void InitializePrinterSdk()
        {
            try
            {
                int rc = PrinterSdkNative.PrinterCreator(ref _printer, "");
                Log("PrinterCreator -> " + PrinterSdkNative.FormatErrorCode(rc));
            }
            catch (DllNotFoundException)
            {
                Log("[ERROR] printer.sdk.dll not found next to executable. Copy matching x64/x86 DLL from lib/.");
            }
            catch (BadImageFormatException)
            {
                Log("[ERROR] printer.sdk.dll architecture mismatch (x86 vs x64).");
            }
            catch (Exception ex)
            {
                Log("[ERROR] PrinterCreator exception: " + ex.Message);
            }
        }

        private void RefreshUsbPrinters()
        {
            _cbUsb.Items.Clear();
            try
            {
                List<PrinterInfo> printers = PrinterSdkNative.EnumerateUsbPrinters();
                for (int i = 0; i < printers.Count; i++)
                {
                    _cbUsb.Items.Add(printers[i].PortNumber);
                    Log(string.Format("Found USB printer [{0}]: Model='{1}', Port='{2}'",
                        i, printers[i].ModelName, printers[i].PortNumber));
                }
                if (_cbUsb.Items.Count > 0)
                {
                    _cbUsb.SelectedIndex = 0;
                }
                else
                {
                    _cbUsb.Text = "USB001";
                    Log("ListPrinters returned 0 USB printers (defaulted text to USB001).");
                }
            }
            catch (Exception ex)
            {
                _cbUsb.Text = "USB001";
                Log("[WARN] ListPrinters failed: " + ex.Message);
            }
        }

        private void RefreshComPorts()
        {
            string prevPrinter = _cbCom.Text;
            string prevLed = _cbLedCom.Text;
            _cbCom.Items.Clear();
            _cbLedCom.Items.Clear();
            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < ports.Length; i++)
            {
                _cbCom.Items.Add(ports[i]);
                _cbLedCom.Items.Add(ports[i]);
            }
            if (!string.IsNullOrEmpty(prevPrinter)) _cbCom.Text = prevPrinter;
            else if (_cbCom.Items.Count > 0) _cbCom.SelectedIndex = 0;

            if (!string.IsNullOrEmpty(prevLed)) _cbLedCom.Text = prevLed;
            else if (_cbLedCom.Items.Count > 0) _cbLedCom.SelectedIndex = 0;
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            if (_printer == IntPtr.Zero)
            {
                InitializePrinterSdk();
                if (_printer == IntPtr.Zero) return;
            }
            if (_portOpen)
            {
                PrinterSdkNative.ClosePort(_printer);
                _portOpen = false;
            }

            string setting;
            if (_rbUsb.Checked)
            {
                setting = "USB," + _cbUsb.Text.Trim();
            }
            else if (_rbCom.Checked)
            {
                setting = _cbCom.Text.Trim() + "," + _cbBaud.Text.Trim();
            }
            else if (_rbNet.Checked)
            {
                string portText = _tbNetPort.Text.Trim();
                setting = string.IsNullOrEmpty(portText)
                    ? ("NET," + _tbIp.Text.Trim())
                    : ("NET," + _tbIp.Text.Trim() + "," + portText);
            }
            else
            {
                setting = _cbLpt.Text.Trim();
            }

            int rc = PrinterSdkNative.OpenPort(_printer, setting);
            _portOpen = rc == PrinterSdkNative.ERROR_CM_SUCCESS;
            Log(string.Format("OpenPort(\"{0}\") -> {1}", setting, PrinterSdkNative.FormatErrorCode(rc)));
            UpdatePrinterUiState();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (_printer != IntPtr.Zero && _portOpen)
            {
                int rc = PrinterSdkNative.ClosePort(_printer);
                Log("ClosePort -> " + PrinterSdkNative.FormatErrorCode(rc));
            }
            _portOpen = false;
            UpdatePrinterUiState();
        }

        private void CheckStateAction()
        {
            int status = 0;
            int rc = PrinterSdkNative.GetPrinterState(_printer, ref status);
            if (rc == PrinterSdkNative.ERROR_CM_SUCCESS)
            {
                Log("GetPrinterState -> " + PrinterSdkNative.FormatPrinterStatus(status));
            }
            else
            {
                Log("GetPrinterState failed -> " + PrinterSdkNative.FormatErrorCode(rc));
            }
        }

        private void BtnPrintCustomText_Click(object sender, EventArgs e)
        {
            RunPrinterAction("PrintCustomText", delegate
            {
                int cp = ParseLeadingInt(_cbCodePage.Text, 0);
                int intl = ParseLeadingInt(_cbIntl.Text, 0);
                EscPosTestSuites.PrintCustomText(
                    _printer,
                    _tbCustomText.Text,
                    _cbAlign.SelectedIndex,
                    _cbFont.SelectedIndex,
                    _chkBold.Checked,
                    _cbUnderline.SelectedIndex,
                    _chkInverse.Checked,
                    (int)_numWScale.Value - 1,
                    (int)_numHScale.Value - 1,
                    (int)_numLineSpace.Value,
                    (int)_numCharPitch.Value,
                    cp,
                    intl,
                    _chkCutAfterText.Checked,
                    Log);
            });
        }

        private void CbBarcodeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int code = ParseLeadingInt(_cbBarcodeType.Text, 73);
            switch (code)
            {
                case 65: _tbBarcodeData.Text = "614141999996"; break;
                case 66: _tbBarcodeData.Text = "040100002931"; break;
                case 67: _tbBarcodeData.Text = "2112345678917"; break;
                case 68: _tbBarcodeData.Text = "21234569"; break;
                case 69: _tbBarcodeData.Text = "SUNTEK123"; break;
                case 70: _tbBarcodeData.Text = "10614141999993"; break;
                case 71: _tbBarcodeData.Text = "B1234567890B"; break;
                case 72: _tbBarcodeData.Text = "SK6W12345"; break;
                default: _tbBarcodeData.Text = "SK6W-20261204"; break;
            }
        }

        private void BtnPrintSingleBarcode_Click(object sender, EventArgs e)
        {
            RunPrinterAction("PrintBarCode", delegate
            {
                int bcType = ParseLeadingInt(_cbBarcodeType.Text, 73);
                PrinterSdkNative.PrinterInitialize(_printer);
                PrinterSdkNative.PrintText(_printer, _cbBarcodeType.Text + "\r\n", 1, 0x00);
                int rc = PrinterSdkNative.PrintBarCode(
                    _printer,
                    bcType,
                    _tbBarcodeData.Text,
                    (int)_numBarcodeW.Value,
                    (int)_numBarcodeH.Value,
                    1,
                    _cbBarcodeHri.SelectedIndex);
                PrinterSdkNative.SetAlign(_printer, 0);
                PrinterSdkNative.FeedLine(_printer, 4);
                PrinterSdkNative.CutPaper(_printer, 1);
                Log(string.Format("PrintBarCode(type={0}) -> {1}", bcType, PrinterSdkNative.FormatErrorCode(rc)));
            });
        }

        private void BtnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image Files|*.bmp;*.png;*.jpg;*.jpeg;*.gif|All Files|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _tbImagePath.Text = dlg.FileName;
                    LoadPreviewImage(dlg.FileName);
                }
            }
        }

        private void LoadPreviewImage(string path)
        {
            try
            {
                if (_picPreview.Image != null)
                {
                    Image old = _picPreview.Image;
                    _picPreview.Image = null;
                    old.Dispose();
                }
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    _picPreview.Image = Image.FromStream(fs);
                }
            }
            catch (Exception ex)
            {
                Log("[WARN] Could not preview image: " + ex.Message);
            }
        }

        private void BtnPrintImage_Click(object sender, EventArgs e)
        {
            string path = _tbImagePath.Text.Trim();
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("Select a valid image file first, or click Generate & Print Test Logo.", "Image Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RunPrinterAction("PrintImageBandedRaster", delegate
            {
                EscPosTestSuites.PrintImageBandedRaster(
                    _printer,
                    path,
                    _cbImageScale.SelectedIndex,
                    (int)_numMaxImgW.Value,
                    _chkDither.Checked,
                    Log);
                PrinterSdkNative.FeedLine(_printer, 4);
                PrinterSdkNative.CutPaper(_printer, 1);
            });
        }

        private void BtnGenPrintLogo_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Path.GetTempPath(), "suntek_sk6w_test_logo.bmp");
            EscPosTestSuites.GenerateTestLogoBitmap(path);
            _tbImagePath.Text = path;
            LoadPreviewImage(path);
            RunPrinterAction("PrintGeneratedLogo", delegate
            {
                PrinterSdkNative.PrinterInitialize(_printer);
                int rc = PrinterSdkNative.PrintImageW(_printer, path, _cbImageScale.SelectedIndex);
                PrinterSdkNative.FeedLine(_printer, 4);
                PrinterSdkNative.CutPaper(_printer, 1);
                Log("Generated BMP & PrintImageW -> " + PrinterSdkNative.FormatErrorCode(rc));
            });
        }

        private void BtnSendRawHex_Click(object sender, EventArgs e)
        {
            RunPrinterAction("WriteData(HEX)", delegate
            {
                byte[] bytes = PrinterSdkNative.ParseHexString(_tbRawHex.Text);
                int rc = PrinterSdkNative.WriteData(_printer, bytes, bytes.Length);
                Log(string.Format("WriteData({0} bytes) -> {1}", bytes.Length, PrinterSdkNative.FormatErrorCode(rc)));
            });
        }

        private void BtnLedOpen_Click(object sender, EventArgs e)
        {
            string portName = _cbLedCom.Text.Trim();
            if (string.IsNullOrEmpty(portName))
            {
                Log("[WARN] Select a COM port for the LED controller.");
                return;
            }
            try
            {
                _led.Open(portName);
                Log("LED port opened: " + portName + " (115200 8N1)");
            }
            catch (Exception ex)
            {
                Log("[ERROR] Failed to open LED port " + portName + ": " + ex.Message);
            }
            UpdateLedUiState();
        }

        private void BtnLedClose_Click(object sender, EventArgs e)
        {
            _led.Close();
            Log("LED port closed.");
            UpdateLedUiState();
        }

        private void RunPrinterAction(string name, Action action)
        {
            if (_printer == IntPtr.Zero || !_portOpen)
            {
                Log("[WARN] Open printer port before running " + name + ".");
                return;
            }
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Log(string.Format("[ERROR] {0}: {1}", name, ex.Message));
            }
        }

        private void RunLedCommand(string label, Func<LedFrameResult> action)
        {
            if (!_led.IsOpen)
            {
                Log("[WARN] Open LED COM port before running " + label + ".");
                return;
            }
            LedFrameResult r = action();
            Log(string.Format("LED {0}: TX={1} | RX={2} | {3}",
                label, r.TxHex, string.IsNullOrEmpty(r.RxHex) ? "<none>" : r.RxHex, r.Summary));
        }

        private void UpdatePrinterUiState()
        {
            _btnOpen.Enabled = !_portOpen;
            _btnClose.Enabled = _portOpen;
            for (int i = 0; i < _printerActionControls.Count; i++)
            {
                _printerActionControls[i].Enabled = _portOpen;
            }
        }

        private void UpdateLedUiState()
        {
            bool open = _led.IsOpen;
            _btnLedOpen.Enabled = !open;
            _btnLedClose.Enabled = open;
            for (int i = 0; i < _ledActionControls.Count; i++)
            {
                _ledActionControls[i].Enabled = open;
            }
        }

        private static int ParseLeadingInt(string text, int fallback)
        {
            if (string.IsNullOrEmpty(text)) return fallback;
            int idx = text.IndexOf(' ');
            string head = idx > 0 ? text.Substring(0, idx) : text;
            int val;
            return int.TryParse(head, out val) ? val : fallback;
        }

        private void Log(string msg)
        {
            if (_tbLog == null || _tbLog.IsDisposed) return;
            string line = string.Format("[{0:HH:mm:ss}] {1}\r\n", DateTime.Now, msg);
            if (_tbLog.InvokeRequired)
            {
                _tbLog.BeginInvoke(new Action<string>(AppendLogLine), line);
            }
            else
            {
                AppendLogLine(line);
            }
        }

        private void AppendLogLine(string line)
        {
            _tbLog.AppendText(line);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (_printer != IntPtr.Zero)
                {
                    if (_portOpen) PrinterSdkNative.ClosePort(_printer);
                    PrinterSdkNative.ReleasePrinter(_printer);
                    _printer = IntPtr.Zero;
                }
            }
            catch
            {
            }
            _led.Dispose();
        }
    }
}
