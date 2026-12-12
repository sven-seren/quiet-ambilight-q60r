using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace QuietAmbilight
{
    // Wohnzimmer (12.12.2026): Im Standby liefert die Capture-Bibliothek Rauschen statt Schwarz.
    // Deshalb fragt der Dienst alle 2 s die TV-eigene Schnittstelle (127.0.0.1:8001/api/v2/) nach "PowerState".
    // Nur ein ausdrückliches "PowerState" ungleich "on" gilt als Standby; ist die Abfrage nicht möglich,
    // läuft das Ambilight wie bisher weiter.
    internal static class TvPower
    {
        static volatile bool _standby;
        static Thread _thread;
        static readonly object Gate = new object();

        public static bool Standby { get { return _standby; } }

        public static void Start()
        {
            lock (Gate)
            {
                if (_thread != null) return;
                _thread = new Thread(Loop) { IsBackground = true, Name = "ambilight-tv-power" };
                _thread.Start();
            }
        }

        static void Loop()
        {
            int failures = 0;
            while (true)
            {
                string state = Query();
                if (state == null)
                {
                    if (++failures == 3 && _standby) { _standby = false; DiagLog.Write("power: query failed, assuming on"); }
                }
                else
                {
                    failures = 0;
                    bool standby = !state.Equals("on", StringComparison.OrdinalIgnoreCase);
                    if (standby != _standby) DiagLog.Write("power: " + state);
                    _standby = standby;
                }
                Thread.Sleep(2000);
            }
        }

        internal static string Query()
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var connect = client.BeginConnect("127.0.0.1", 8001, null, null);
                    if (!connect.AsyncWaitHandle.WaitOne(1000)) return null;
                    client.EndConnect(connect);
                    client.ReceiveTimeout = 1500; client.SendTimeout = 1000;
                    var stream = client.GetStream();
                    byte[] req = Encoding.ASCII.GetBytes("GET /api/v2/ HTTP/1.1\r\nHost: 127.0.0.1:8001\r\nConnection: close\r\n\r\n");
                    stream.Write(req, 0, req.Length);
                    var buffer = new MemoryStream(); var chunk = new byte[4096]; int n;
                    while ((n = stream.Read(chunk, 0, chunk.Length)) > 0 && buffer.Length < 65536) buffer.Write(chunk, 0, n);
                    return ParsePowerState(Encoding.UTF8.GetString(buffer.ToArray()));
                }
            }
            catch (Exception) { return null; }
        }

        internal static string ParsePowerState(string response)
        {
            if (response == null) return null;
            int key = response.IndexOf("\"PowerState\"", StringComparison.Ordinal);
            if (key < 0) return null;
            int colon = response.IndexOf(':', key);
            int open = colon < 0 ? -1 : response.IndexOf('"', colon);
            int close = open < 0 ? -1 : response.IndexOf('"', open + 1);
            return close > open && open > 0 ? response.Substring(open + 1, close - open - 1) : null;
        }
    }
}
