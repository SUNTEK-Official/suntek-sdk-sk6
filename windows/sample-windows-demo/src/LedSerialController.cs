using System;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace SUNTEK.Sk6w.Demo
{
    public class LedFrameResult
    {
        public bool Success;
        public string TxHex;
        public string RxHex;
        public string Summary;
    }

    public sealed class LedSerialController : IDisposable
    {
        private readonly object _sync = new object();
        private SerialPort _port;

        public bool IsOpen
        {
            get { return _port != null && _port.IsOpen; }
        }

        public string PortName
        {
            get { return _port != null ? _port.PortName : string.Empty; }
        }

        public void Open(string portName)
        {
            lock (_sync)
            {
                CloseInternal();
                SerialPort sp = new SerialPort(portName, 115200, Parity.None, 8, StopBits.One);
                sp.Handshake = Handshake.None;
                sp.ReadTimeout = 800;
                sp.WriteTimeout = 800;
                sp.Open();
                sp.DiscardInBuffer();
                sp.DiscardOutBuffer();
                _port = sp;
            }
        }

        public void Close()
        {
            lock (_sync)
            {
                CloseInternal();
            }
        }

        private void CloseInternal()
        {
            if (_port != null)
            {
                try
                {
                    if (_port.IsOpen) _port.Close();
                }
                catch
                {
                }
                try
                {
                    _port.Dispose();
                }
                catch
                {
                }
                _port = null;
            }
        }

        public static ushort ComputeCrc16Modbus(byte[] data, int offset, int length)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < length; i++)
            {
                crc ^= data[offset + i];
                for (int bit = 0; bit < 8; bit++)
                {
                    if ((crc & 1) != 0)
                    {
                        crc = (ushort)((crc >> 1) ^ 0xA001);
                    }
                    else
                    {
                        crc = (ushort)(crc >> 1);
                    }
                }
            }
            return crc;
        }

        public static byte[] BuildFrame(byte cmd, byte[] payload)
        {
            int len = payload == null ? 0 : payload.Length;
            byte[] body = new byte[3 + len];
            body[0] = 0x01; // VER
            body[1] = cmd;
            body[2] = (byte)len;
            if (len > 0)
            {
                Array.Copy(payload, 0, body, 3, len);
            }
            ushort crc = ComputeCrc16Modbus(body, 0, body.Length);
            byte[] frame = new byte[2 + body.Length + 2];
            frame[0] = 0xAA;
            frame[1] = 0x55;
            Array.Copy(body, 0, frame, 2, body.Length);
            frame[frame.Length - 2] = (byte)(crc & 0xFF);
            frame[frame.Length - 1] = (byte)((crc >> 8) & 0xFF);
            return frame;
        }

        public static string ToHex(byte[] data, int length)
        {
            if (data == null || length <= 0) return string.Empty;
            StringBuilder sb = new StringBuilder(length * 2);
            for (int i = 0; i < length; i++)
            {
                sb.AppendFormat("{0:X2}", data[i]);
            }
            return sb.ToString();
        }

        public LedFrameResult SendAndReceive(byte cmd, byte[] payload)
        {
            LedFrameResult res = new LedFrameResult();
            byte[] tx = BuildFrame(cmd, payload);
            res.TxHex = ToHex(tx, tx.Length);

            lock (_sync)
            {
                if (_port == null || !_port.IsOpen)
                {
                    res.Success = false;
                    res.Summary = "LED serial port is not open.";
                    return res;
                }
                try
                {
                    _port.DiscardInBuffer();
                    _port.Write(tx, 0, tx.Length);
                    Thread.Sleep(60);

                    byte[] rx = new byte[64];
                    int total = 0;
                    int deadline = Environment.TickCount + 800;
                    while (Environment.TickCount < deadline && total < rx.Length)
                    {
                        int avail = _port.BytesToRead;
                        if (avail > 0)
                        {
                            int n = _port.Read(rx, total, Math.Min(avail, rx.Length - total));
                            total += n;
                            if (total >= 7)
                            {
                                int expectedTotal = 2 + 3 + rx[4] + 2;
                                if (total >= expectedTotal)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            Thread.Sleep(20);
                        }
                    }

                    res.RxHex = ToHex(rx, total);
                    if (total < 7)
                    {
                        res.Success = false;
                        res.Summary = total == 0 ? "No reply from LED board (timeout)." : "Incomplete frame (" + total + " bytes).";
                        return res;
                    }
                    if (rx[0] != 0xAA || rx[1] != 0x55)
                    {
                        res.Success = false;
                        res.Summary = "Invalid reply header.";
                        return res;
                    }
                    int payloadLen = rx[4];
                    int expectedLen = 2 + 3 + payloadLen + 2;
                    if (total < expectedLen)
                    {
                        res.Success = false;
                        res.Summary = "Truncated reply frame.";
                        return res;
                    }
                    ushort gotCrc = (ushort)(rx[expectedLen - 2] | (rx[expectedLen - 1] << 8));
                    ushort expCrc = ComputeCrc16Modbus(rx, 2, 3 + payloadLen);
                    if (gotCrc != expCrc)
                    {
                        res.Success = false;
                        res.Summary = string.Format("CRC mismatch (got 0x{0:X4}, expected 0x{1:X4}).", gotCrc, expCrc);
                        return res;
                    }
                    byte expectedReplyCmd = (byte)(cmd + 0x80);
                    if (rx[3] != expectedReplyCmd)
                    {
                        res.Success = false;
                        res.Summary = string.Format("Unexpected reply CMD 0x{0:X2}.", rx[3]);
                        return res;
                    }
                    byte status = payloadLen > 0 ? rx[5] : (byte)0xFF;
                    res.Success = status == 0x00;
                    res.Summary = ParsePayloadSummary(cmd, status, rx, 5, payloadLen);
                    return res;
                }
                catch (Exception ex)
                {
                    res.Success = false;
                    res.Summary = "Serial error: " + ex.Message;
                    return res;
                }
            }
        }

        private static string ParsePayloadSummary(byte cmd, byte status, byte[] rx, int offset, int len)
        {
            if (status != 0x00)
            {
                return string.Format("Device returned error status 0x{0:X2}.", status);
            }
            if (cmd == 0x08 && len >= 13)
            {
                int count = rx[offset + 6] | (rx[offset + 7] << 8);
                return string.Format(
                    "STATUS=OK MODE={0:X2} POWER={1} BRIGHT={2} SPEED={3} DIR={4} COUNT={5} RGB=#{6:X2}{7:X2}{8:X2}",
                    rx[offset + 1], rx[offset + 2], rx[offset + 3], rx[offset + 4], rx[offset + 5],
                    count, rx[offset + 8], rx[offset + 9], rx[offset + 10]);
            }
            if (cmd == 0x09 && len >= 5)
            {
                int maxCount = rx[offset + 2] | (rx[offset + 3] << 8);
                return string.Format("INFO OK VER=0x{0:X2} MAX_COUNT={1} CAP=0x{2:X2}", rx[offset + 1], maxCount, rx[offset + 4]);
            }
            if (cmd == 0x0B && len >= 9)
            {
                int count = rx[offset + 5] | (rx[offset + 6] << 8);
                return string.Format("DEFAULT OK MODE={0:X2} POWER={1} BRIGHT={2} COUNT={3}", rx[offset + 1], rx[offset + 2], rx[offset + 3], count);
            }
            return "ACK OK (0x00)";
        }

        public LedFrameResult SetStatic(byte r, byte g, byte b, byte brightness)
        {
            return SendAndReceive(0x01, new byte[] { r, g, b, brightness });
        }

        public LedFrameResult SetEffect(byte mode, byte r, byte g, byte b, byte brightness, byte speed, byte direction)
        {
            return SendAndReceive(0x02, new byte[] { mode, r, g, b, brightness, speed, direction });
        }

        public LedFrameResult SetBrightness(byte brightness)
        {
            return SendAndReceive(0x03, new byte[] { brightness });
        }

        public LedFrameResult SetLedCount(int count)
        {
            int clamped = Math.Max(1, Math.Min(1024, count));
            return SendAndReceive(0x04, new byte[] { (byte)(clamped & 0xFF), (byte)((clamped >> 8) & 0xFF) });
        }

        public LedFrameResult SetPower(bool on)
        {
            return SendAndReceive(0x07, new byte[] { (byte)(on ? 0x01 : 0x00) });
        }

        public LedFrameResult GetStatus()
        {
            return SendAndReceive(0x08, new byte[0]);
        }

        public LedFrameResult GetInfo()
        {
            return SendAndReceive(0x09, new byte[0]);
        }

        public LedFrameResult SaveDefault()
        {
            return SendAndReceive(0x0A, new byte[0]);
        }

        public LedFrameResult GetDefault()
        {
            return SendAndReceive(0x0B, new byte[0]);
        }

        public void Dispose()
        {
            Close();
        }
    }
}
