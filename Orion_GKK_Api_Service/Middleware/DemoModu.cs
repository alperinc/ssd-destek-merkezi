using Microsoft.Data.SqlClient;

namespace Orion_GKK_Api_Service.Middleware
{
    /// <summary>
    /// "Demo" yapılandırma bölümü. Enabled=false iken uygulamanın davranışı hiç değişmez.
    /// HazirlikModu yalnızca demo verisi hazırlanırken açılır: veritabanı adı koruması sürer,
    /// ama engeller (silme, kullanıcı yönetimi vb.) kalkar.
    /// </summary>
    public class DemoAyarlari
    {
        public bool Enabled { get; set; }
        public bool HazirlikModu { get; set; }
        public string GerekliVeritabaniSoneki { get; set; } = "_Demo";
    }

    public static class DemoKorumasi
    {
        /// <summary>
        /// Demo modunda bağlantı dizesindeki veritabanı adı "_Demo" ile bitmiyorsa uygulamayı başlatmaz.
        /// Böylece demo örneği yanlışlıkla gerçek/eski veritabanına bağlanamaz.
        /// </summary>
        public static void VeritabaniniDogrula(DemoAyarlari ayar, string? baglantiDizesi)
        {
            if (!ayar.Enabled) return;

            string vt;
            try { vt = new SqlConnectionStringBuilder(baglantiDizesi ?? "").InitialCatalog; }
            catch (Exception ex) { throw new InvalidOperationException("Demo modu: bağlantı dizesi okunamadı.", ex); }

            if (string.IsNullOrWhiteSpace(vt) ||
                !vt.EndsWith(ayar.GerekliVeritabaniSoneki, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Demo modu açık ama veritabanı adı '{ayar.GerekliVeritabaniSoneki}' ile bitmiyor. " +
                    "Güvenlik nedeniyle uygulama başlatılmadı.");
            }
        }
    }

    /// <summary>
    /// Demo modunda API seviyesindeki ikinci savunma hattı. Asıl kullanıcı dostu engel arayüzdedir;
    /// bu katman, API'ye doğrudan gelen istekleri de aynı kurallarla durdurur.
    /// </summary>
    public class DemoEngelMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly DemoAyarlari _ayar;

        public DemoEngelMiddleware(RequestDelegate next, Microsoft.Extensions.Options.IOptions<DemoAyarlari> ayar)
        {
            _next = next;
            _ayar = ayar.Value;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!_ayar.Enabled || _ayar.HazirlikModu)
            {
                await _next(context);
                return;
            }

            var mesaj = EngelMesaji(context.Request.Method, context.Request.Path.Value ?? "");
            if (mesaj != null)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsync(Newtonsoft.Json.JsonConvert.SerializeObject(new { message = mesaj }));
                return;
            }

            await _next(context);
        }

        public static string? EngelMesaji(string metot, string yol)
        {
            var p = yol.TrimEnd('/').ToLowerInvariant();
            bool Bas(string onEk) => p.StartsWith(onEk, StringComparison.Ordinal);

            if (!p.StartsWith("/api/")) return null;
            if (HttpMethods.IsGet(metot) || HttpMethods.IsOptions(metot) || HttpMethods.IsHead(metot)) return null;

            if (p == "/api/operatorkullanici/login" || p == "/api/servisportal/login") return null;

            if (HttpMethods.IsDelete(metot))
                return "Demo ortamında kalıcı silme kapalıdır.";
            if (Bas("/api/operatorkullanici"))
                return "Demo ortamında kullanıcı, rol ve şifre yönetimi kapalıdır.";
            if (Bas("/api/servisportal/kullanici"))
                return "Demo ortamında servis kullanıcısı ekleme ve şifre değiştirme kapalıdır.";
            if (Bas("/api/servisportal/push"))
                return "Demo ortamında anlık bildirim aboneliği kapalıdır.";
            if (p.EndsWith("/resim") || Bas("/api/fileimage") || Bas("/api/kontrolresimler") || Bas("/api/kontroltanim"))
                return "Demo ortamında dosya yükleme kapalıdır.";
            if (Bas("/api/ssddurum") || Bas("/api/ssdsecim"))
                return "Demo ortamında sistem tanımları (durum ve aksiyon tipleri) değiştirilemez.";
            return null;
        }
    }
}
