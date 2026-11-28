using System.IO.Compression;

namespace Orion.DemoSeed;

/// <summary>
/// Servis formundaki imza alanları için sentetik, okunamaz bir "karalama" PNG'si üretir.
/// Gerçek bir imza görüntüsü kullanılmaz; her kişi için tohumdan türeyen farklı bir eğri çizilir.
/// </summary>
public static class Imza
{
    public static string DataUrl(string tohum)
    {
        const int w = 320, h = 110;
        var px = new byte[w * h * 4]; // RGBA, saydam zemin
        var rnd = new Random(tohum.Aggregate(17, (a, c) => a * 31 + c));
        double a1 = 0.02 + rnd.NextDouble() * 0.03, a2 = 0.05 + rnd.NextDouble() * 0.06, faz = rnd.NextDouble() * 6;
        int bas = 20 + rnd.Next(20), son = w - 20 - rnd.Next(30);
        (int x, int y)? onceki = null;
        for (int x = bas; x <= son; x++)
        {
            double t = (x - bas) / (double)(son - bas);
            int y = (int)(h / 2 + Math.Sin(x * a1 + faz) * 22 * (1 - t * 0.4) + Math.Sin(x * a2) * 12);
            if (onceki is { } o) Cizgi(px, w, h, o.x, o.y, x, y);
            onceki = (x, y);
        }
        // altı çizgi
        int cy = h - 22 + rnd.Next(6);
        Cizgi(px, w, h, bas + 10, cy, son - 30, cy - 4);
        return "data:image/png;base64," + Convert.ToBase64String(Png(px, w, h));
    }

    private static void Cizgi(byte[] px, int w, int h, int x0, int y0, int x1, int y1)
    {
        int dx = Math.Abs(x1 - x0), dy = -Math.Abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, err = dx + dy;
        while (true)
        {
            for (int ox = -1; ox <= 1; ox++)
                for (int oy = -1; oy <= 1; oy++)
                {
                    int x = x0 + ox, y = y0 + oy;
                    if (x < 0 || y < 0 || x >= w || y >= h) continue;
                    int i = (y * w + x) * 4;
                    px[i] = 20; px[i + 1] = 40; px[i + 2] = 90; px[i + 3] = 255;
                }
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
    }

    private static byte[] Png(byte[] rgba, int w, int h)
    {
        using var ms = new MemoryStream();
        ms.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        var ihdr = new byte[13];
        BE(ihdr, 0, w); BE(ihdr, 4, h); ihdr[8] = 8; ihdr[9] = 6; // 8 bit, RGBA
        Parca(ms, "IHDR", ihdr);
        using (var ham = new MemoryStream())
        {
            using (var z = new ZLibStream(ham, CompressionLevel.Optimal, leaveOpen: true))
                for (int y = 0; y < h; y++) { z.WriteByte(0); z.Write(rgba, y * w * 4, w * 4); }
            Parca(ms, "IDAT", ham.ToArray());
        }
        Parca(ms, "IEND", Array.Empty<byte>());
        return ms.ToArray();
    }

    private static void Parca(Stream s, string tip, byte[] veri)
    {
        var uz = new byte[4]; BE(uz, 0, veri.Length); s.Write(uz);
        var t = System.Text.Encoding.ASCII.GetBytes(tip); s.Write(t); s.Write(veri);
        var crc = new byte[4]; BE(crc, 0, (int)Crc(t.Concat(veri).ToArray())); s.Write(crc);
    }

    private static void BE(byte[] b, int o, int v) { b[o] = (byte)(v >> 24); b[o + 1] = (byte)(v >> 16); b[o + 2] = (byte)(v >> 8); b[o + 3] = (byte)v; }

    private static uint Crc(byte[] veri)
    {
        uint c = 0xFFFFFFFF;
        foreach (var b in veri)
        {
            c ^= b;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
        }
        return c ^ 0xFFFFFFFF;
    }
}
