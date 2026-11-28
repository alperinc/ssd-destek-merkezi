using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace Orion_GKK_UI.Demo
{
    /// <summary>
    /// İzleyici rolünü her zaman (demo olsun olmasın) salt-okunur tutar.
    /// </summary>
    public class IzleyiciMiddleware
    {
        private static readonly string[] IzinliPostlar =
        {
            "/admin/login", "/admin/logout", "/admin/demogiris", "/servis/login", "/servis/demogiris",
            "/ssdbildirim/raporla" // rapor üretmek veri değiştirmez
        };

        private readonly RequestDelegate _next;
        public IzleyiciMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext ctx)
        {
            if (ctx.User?.Identity?.IsAuthenticated == true &&
                ctx.User.IsInRole(Roller.Izleyici) &&
                !HttpMethods.IsGet(ctx.Request.Method) && !HttpMethods.IsHead(ctx.Request.Method))
            {
                var yol = (ctx.Request.Path.Value ?? "").TrimEnd('/').ToLowerInvariant();
                if (!IzinliPostlar.Contains(yol))
                {
                    await DurumSayfasi.YazAsync(ctx, StatusCodes.Status403Forbidden,
                        "Yalnızca görüntüleme yetkisi",
                        "İzleyici hesabı kayıtları görüntüleyebilir; kayıt ekleme, değiştirme veya silme yapamaz.");
                    return;
                }
            }
            await _next(ctx);
        }
    }

    /// <summary>
    /// Demo modu: (1) arayüzün demo modundaki bir API'ye bağlı olduğunu doğrular,
    /// (2) kapsam dışı modülleri ve riskli işlemleri Türkçe açıklamayla engeller.
    /// Demo kapalıyken hiçbir şey yapmaz.
    /// </summary>
    public class DemoMiddleware
    {
        private static readonly string[] KapsamDisiModuller =
        {
            "/gkkkayit", "/kontrolformu", "/kontrolformukayitlari", "/kontrolkayit",
            "/kontrolresim", "/kontroltanim", "/stokhareket", "/adminimagefile", "/ssdurun/copystoktourun"
        };

        private readonly RequestDelegate _next;
        private readonly DemoAyarlari _ayar;
        private static volatile bool _apiDogrulandi;
        private static DateTime _sonDeneme = DateTime.MinValue;

        public DemoMiddleware(RequestDelegate next, IOptions<DemoAyarlari> ayar)
        {
            _next = next;
            _ayar = ayar.Value;
        }

        public async Task InvokeAsync(HttpContext ctx, IHttpClientFactory httpClientFactory)
        {
            if (!_ayar.Enabled)
            {
                await _next(ctx);
                return;
            }

            var yol = (ctx.Request.Path.Value ?? "").TrimEnd('/').ToLowerInvariant();
            bool statik = Path.HasExtension(yol);

            // 1) API demo modunda mı? (statik dosyalar hariç)
            if (!statik && !await ApiDemoMu(httpClientFactory))
            {
                await DurumSayfasi.YazAsync(ctx, StatusCodes.Status503ServiceUnavailable,
                    "Demo ortamı kullanılamıyor",
                    "Demo arayüzü, demo modunda çalışan bir API'ye bağlı değil. Güvenlik nedeniyle istek durduruldu.");
                return;
            }

            if (_ayar.HazirlikModu)
            {
                await _next(ctx);
                return;
            }

            // 2) Kapsam dışı modüller
            if (KapsamDisiModuller.Any(m => yol == m || yol.StartsWith(m + "/")))
            {
                await DurumSayfasi.YazAsync(ctx, StatusCodes.Status403Forbidden,
                    "Bu modül demoda kapalı",
                    "Giriş kalite kontrol (GKK) ve stok aktarım ekranları ERP bağlantısı gerektirdiği için demo kapsamında değildir.");
                return;
            }

            // 3) Riskli işlemler (silme yolları yöntemden bağımsız; geri kalanlar yalnızca veri gönderen isteklerde)
            if (SilmeYolu(yol))
            {
                await DurumSayfasi.YazAsync(ctx, StatusCodes.Status403Forbidden, "Demo ortamında kapalı",
                    "Demo ortamında kalıcı silme kapalıdır. Kayıtlar silinemez.");
                return;
            }
            if (!HttpMethods.IsGet(ctx.Request.Method) && !HttpMethods.IsHead(ctx.Request.Method))
            {
                var mesaj = await EngelMesaji(ctx, yol);
                if (mesaj != null)
                {
                    await DurumSayfasi.YazAsync(ctx, StatusCodes.Status403Forbidden, "Demo ortamında kapalı", mesaj);
                    return;
                }
            }

            await _next(ctx);
        }

        /// <summary>Yolun herhangi bir parçası "delete" ise (ör. /SsdBildirim/Delete/5).</summary>
        public static bool SilmeYolu(string yol) => yol.Split('/').Contains("delete");

        private static async Task<string?> EngelMesaji(HttpContext ctx, string yol)
        {
            if (SilmeYolu(yol))
                return "Demo ortamında kalıcı silme kapalıdır. Kayıtlar silinemez.";
            if (yol.StartsWith("/operatorkullanici/"))
                return "Demo ortamında kullanıcı ekleme, rol ve şifre değişikliği kapalıdır; demo hesapları düzenlenemez.";
            if (yol.StartsWith("/serviskullanici/"))
                return "Demo ortamında servis kullanıcısı ekleme ve şifre değiştirme kapalıdır.";
            if (yol == "/ssddurum/create" || yol == "/ssdsecim/create")
                return "Demo ortamında sistem tanımları (durumlar ve aksiyon tipleri) değiştirilemez.";
            if (yol.StartsWith("/servis/pushabone"))
                return "Demo ortamında anlık bildirim aboneliği kapalıdır.";

            if (ctx.Request.HasFormContentType)
            {
                var form = await ctx.Request.ReadFormAsync();
                if (form.Files.Any(f => f.Length > 0))
                    return "Demo ortamında dosya ve fotoğraf yükleme kapalıdır. Formu dosya eklemeden kaydedebilirsiniz.";
            }
            return null;
        }

        private static async Task<bool> ApiDemoMu(IHttpClientFactory f)
        {
            if (_apiDogrulandi) return true;
            if (DateTime.UtcNow - _sonDeneme < TimeSpan.FromSeconds(5)) return false;
            _sonDeneme = DateTime.UtcNow;
            try
            {
                var client = f.CreateClient();
                var resp = await client.GetAsync("/api/Demo/durum");
                if (!resp.IsSuccessStatusCode) return false;
                var j = JObject.Parse(await resp.Content.ReadAsStringAsync());
                _apiDogrulandi = j.Value<bool?>("demo") == true;
                return _apiDogrulandi;
            }
            catch
            {
                return false;
            }
        }
    }
}
