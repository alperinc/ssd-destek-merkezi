using Newtonsoft.Json;
using Orion_GKK_Api_Service.Repositories.ServisPortalRepository;
using WebPush;

namespace Orion_GKK_Api_Service.Helpers
{
    public interface IPushService
    {
        /// <summary>Bir servisin tüm aktif kullanıcılarına push bildirimi gönderir (best-effort).</summary>
        Task NotifyServisAsync(int servisId, string baslik, string govde, string url);
    }

    public class PushService : IPushService
    {
        private readonly IServisPortalRepository _repo;
        private readonly WebPushClient _client;
        private readonly VapidDetails? _vapid;
        private readonly ILogger<PushService> _logger;

        public PushService(IServisPortalRepository repo, WebPushClient client, IConfiguration cfg, ILogger<PushService> logger)
        {
            _repo = repo;
            _client = client;
            _logger = logger;

            var subject = cfg["Vapid:Subject"];
            var publicKey = cfg["Vapid:PublicKey"];
            var privateKey = cfg["Vapid:PrivateKey"];
            if (!string.IsNullOrEmpty(subject) && !string.IsNullOrEmpty(publicKey) && !string.IsNullOrEmpty(privateKey))
                _vapid = new VapidDetails(subject, publicKey, privateKey);

            // Demo modunda dış servislere (push sağlayıcıları) hiç çağrı yapılmaz.
            _demo = cfg.GetValue<bool>("Demo:Enabled");
        }

        private readonly bool _demo;

        public async Task NotifyServisAsync(int servisId, string baslik, string govde, string url)
        {
            if (_demo)
            {
                _logger.LogInformation("Demo modu: push bildirimi gönderilmedi.");
                return;
            }
            if (_vapid == null)
            {
                _logger.LogWarning("VAPID yapılandırılmamış; push gönderilmedi.");
                return;
            }

            var abonelikler = (await _repo.GetAboneliklerByServis(servisId)).ToList();
            if (abonelikler.Count == 0)
                return;

            var payload = JsonConvert.SerializeObject(new { title = baslik, body = govde, url });

            foreach (var a in abonelikler)
            {
                try
                {
                    var sub = new PushSubscription(a.pa_endpoint, a.pa_p256dh, a.pa_auth);
                    await _client.SendNotificationAsync(sub, payload, _vapid);
                }
                catch (WebPushException ex)
                {
                    // 404/410 = abonelik artık geçersiz -> temizle
                    if (ex.StatusCode == System.Net.HttpStatusCode.NotFound ||
                        ex.StatusCode == System.Net.HttpStatusCode.Gone)
                    {
                        await _repo.DeleteAbonelik(a.pa_id);
                    }
                    else
                    {
                        _logger.LogWarning(ex, "Push gönderilemedi (endpoint sorunu).");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Push gönderiminde beklenmeyen hata.");
                }
            }
        }
    }
}
