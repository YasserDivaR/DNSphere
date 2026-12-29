using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace DNSphere;

public static class DnsProbe
{
    private static readonly string[] Domains =
    {
        "google.com", "cloudflare.com", "wikipedia.org", "microsoft.com", "github.com"
    };

    private static int _seq;

    public static string CustomDomain { get; set; } = "";

    public static async Task<long> AverageAsync(string server, int count = 3, int timeoutMs = 2000, string domainOverride = null)
    {
        if (!IPAddress.TryParse(server?.Trim(), out var ip) || ip.AddressFamily != AddressFamily.InterNetwork)
            return -1;

        long total = 0;
        int ok = 0;
        for (int i = 0; i < count; i++)
        {
            string domain = !string.IsNullOrWhiteSpace(domainOverride) ? domainOverride
                          : !string.IsNullOrWhiteSpace(CustomDomain) ? CustomDomain
                          : Domains[(Interlocked.Increment(ref _seq) & 0x7FFFFFFF) % Domains.Length];
            long ms = await QueryOnceAsync(ip, domain, timeoutMs);
            if (ms >= 0)
            {
                total += ms;
                ok++;
            }
        }

        return ok == 0 ? -1 : Math.Max(1, total / ok);
    }

    private static async Task<long> QueryOnceAsync(IPAddress server, string domain, int timeoutMs)
    {
        try
        {
            ushort id = (ushort)Random.Shared.Next(1, ushort.MaxValue);
            byte[] query = BuildQuery(id, domain);

            using var udp = new UdpClient(AddressFamily.InterNetwork);
            udp.Connect(server, 53);
            using var cts = new CancellationTokenSource(timeoutMs);

            var sw = Stopwatch.StartNew();
            await udp.SendAsync(query, cts.Token);

            while (true)
            {
                var result = await udp.ReceiveAsync(cts.Token);
                byte[] data = result.Buffer;
                if (data.Length < 12) continue;
                ushort rid = (ushort)((data[0] << 8) | data[1]);
                if (rid != id) continue;

                bool isResponse = (data[2] & 0x80) != 0;
                int rcode = data[3] & 0x0F;
                if (!isResponse || rcode != 0) return -1;

                sw.Stop();
                return sw.ElapsedMilliseconds;
            }
        }
        catch
        {
            return -1;
        }
    }

    private static byte[] BuildQuery(ushort id, string domain)
    {
        using var ms = new MemoryStream();
        ms.WriteByte((byte)(id >> 8));
        ms.WriteByte((byte)(id & 0xFF));
        ms.WriteByte(0x01);
        ms.WriteByte(0x00);
        ms.WriteByte(0x00);
        ms.WriteByte(0x01);
        for (int i = 0; i < 6; i++) ms.WriteByte(0x00);

        foreach (var label in domain.Split('.'))
        {
            var bytes = System.Text.Encoding.ASCII.GetBytes(label);
            ms.WriteByte((byte)bytes.Length);
            ms.Write(bytes, 0, bytes.Length);
        }
        ms.WriteByte(0x00);

        ms.WriteByte(0x00);
        ms.WriteByte(0x01);
        ms.WriteByte(0x00);
        ms.WriteByte(0x01);
        return ms.ToArray();
    }
}
