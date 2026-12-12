using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;

namespace QuietAmbilight
{
    internal static class WledHealth
    {
        static readonly HttpClient Client = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false
        }) { MaxResponseContentBufferSize = 32768 };

        public static string Check(AmbilightConfig config)
        {
            if (!config.HasWledTarget || !IPAddress.TryParse(config.WledIp, out IPAddress target) ||
                target.AddressFamily != AddressFamily.InterNetwork)
                return Report("unconfigured", config.LedCount);

            try
            {
                // Resolve the TV's outbound interface without sending a test color or changing WLED.
                IPAddress local;
                using (var route = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
                {
                    route.Connect(new IPEndPoint(target, config.WledPort));
                    local = ((IPEndPoint)route.LocalEndPoint).Address;
                }

                using (var deadline = new CancellationTokenSource(1300))
                using (var response = Client.GetAsync(new Uri("http://" + target + "/json/info"),
                    HttpCompletionOption.ResponseContentRead, deadline.Token).GetAwaiter().GetResult())
                {
                    if (!response.IsSuccessStatusCode) return Report("unexpected", config.LedCount);
                    string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    return Describe(body, local, config.LedCount);
                }
            }
            catch (SocketException) { return Report("unreachable", config.LedCount); }
            catch (HttpRequestException) { return Report("unreachable", config.LedCount); }
            catch (OperationCanceledException) { return Report("unreachable", config.LedCount); }
        }

        internal static string Describe(string body, IPAddress local, int expected)
        {
            // Wohnzimmer: DataContractJsonSerializer statt System.Text.Json, das es unter Tizen 5.0 (.NET Core 2.x) nicht gibt.
            Info info;
            try
            {
                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(body ?? "")))
                    info = (Info)InfoSerializer.ReadObject(stream);
            }
            catch (SerializationException) { return Report("unexpected", expected); }
            catch (InvalidCastException) { return Report("unexpected", expected); }
            if (info == null || info.Leds == null || info.Leds.Count == null || info.Leds.Count < 1 || info.Live == null)
                return Report("unexpected", expected);
            int actual = info.Leds.Count.Value;
            if (!info.Live.Value) return Report("inactive", expected, actual);
            if (!IPAddress.TryParse(info.Lip ?? "", out IPAddress source) || source.Equals(IPAddress.Any))
                return Report("unidentified", expected, actual);
            return Report(local.Equals(source) ? "thisTv" : "otherSender", expected, actual);
        }

        static readonly DataContractJsonSerializer InfoSerializer = new DataContractJsonSerializer(typeof(Info));

        [DataContract] sealed class Info
        {
            [DataMember(Name = "leds")] public LedInfo Leds { get; set; }
            [DataMember(Name = "live")] public bool? Live { get; set; }
            [DataMember(Name = "lip")] public string Lip { get; set; }
        }

        [DataContract] sealed class LedInfo
        {
            [DataMember(Name = "count")] public int? Count { get; set; }
        }

        static string Report(string state, int expected, int actual = 0)
            => "{\"state\":\"" + state + "\",\"configuredLeds\":" + expected + ",\"controllerLeds\":" + actual + "}";
    }
}
