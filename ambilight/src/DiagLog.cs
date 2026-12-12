using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace QuietAmbilight
{
    // Wohnzimmer: Diagnose-Log per UDP, weil dlog auf dem Seriengeraet gesperrt ist.
    // Aktiv nur, wenn res/udplog.conf im Paket liegt (Inhalt "IP:Port", z. B. 192.168.1.50:5598).
    internal static class DiagLog
    {
        static readonly object Gate = new object();
        static UdpClient _udp;
        static bool _tried;
        static string _resourceDirectory;

        public static void Init(string resourceDirectory) { lock (Gate) _resourceDirectory = resourceDirectory; }

        static string _target = "";

        // Wohnzimmer (12.12.2026): Ziel aus der Konfiguration ("IP:Port"), damit das Log ohne Neubau an/aus geht.
        public static void SetTarget(string target)
        {
            target = (target ?? "").Trim();
            lock (Gate)
            {
                if (target == _target) return;
                _target = target;
                try { _udp?.Dispose(); } catch { }
                _udp = null;
                _tried = target.Length == 0 ? false : true;
                if (target.Length == 0) return;
                try
                {
                    string[] parts = target.Split(':');
                    _udp = new UdpClient();
                    _udp.Connect(parts[0], int.Parse(parts[1]));
                }
                catch { _udp = null; }
            }
        }

        public static void Write(string line)
        {
            try
            {
                lock (Gate)
                {
                    if (!_tried)
                    {
                        if (_resourceDirectory == null) return;
                        _tried = true;
                        string conf = Path.Combine(_resourceDirectory, "udplog.conf");
                        if (!File.Exists(conf)) return;
                        string[] parts = File.ReadAllText(conf).Trim().Split(':');
                        _udp = new UdpClient();
                        _udp.Connect(parts[0], int.Parse(parts[1]));
                    }
                    if (_udp == null) return;
                    byte[] data = Encoding.UTF8.GetBytes(DateTime.Now.ToString("HH:mm:ss.fff") + " " + line);
                    _udp.Send(data, data.Length);
                }
            }
            catch { }
        }
    }
}
