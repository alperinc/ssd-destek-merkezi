using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.ServisPortalDtos;

namespace Orion_GKK_UI.Controllers
{
    /// <summary>
    /// Teknik servis mobil portalı: giriş, işlerim, hizmet formu doldurma.
    /// </summary>
    [Authorize(Roles = "Servis")]
    public class ServisController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;

        public ServisController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _apiBaseUrl = (configuration["ApiSettings:BaseUrl"] ?? "").TrimEnd('/');
        }

        private int ServisId => int.Parse(User.FindFirstValue("ServisId") ?? "0");
        private int KullaniciId => int.Parse(User.FindFirstValue("ServisKullaniciId") ?? "0");

        // ---------- GİRİŞ / ÇIKIŞ ----------

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User?.Identity?.IsAuthenticated == true && User.IsInRole("Servis"))
                return RedirectToAction("Index");
            return View();
        }

        /// <summary>Demo modunda teknisyen hesabıyla tek tıkla giriş (şifre arayüze gelmez).</summary>
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DemoGiris([FromServices] Microsoft.Extensions.Options.IOptions<Orion_GKK_UI.Demo.DemoAyarlari> demo)
        {
            if (!demo.Value.Enabled || !demo.Value.Hesaplar.TryGetValue("Teknisyen", out var hesap) ||
                string.IsNullOrEmpty(hesap.Email) || string.IsNullOrEmpty(hesap.Sifre))
                return NotFound();
            return await Login(hesap.Email, hesap.Sifre);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            var client = _httpClientFactory.CreateClient();
            var body = new StringContent(
                JsonConvert.SerializeObject(new { email, sifre }),
                Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/api/ServisPortal/login", body);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.ErrorMessage = "E-posta veya şifre hatalı.";
                return View("Login");
            }

            var kullanici = JsonConvert.DeserializeObject<GetServisKullaniciDto>(
                await response.Content.ReadAsStringAsync())!;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, kullanici.sk_ad),
                new Claim(ClaimTypes.Email, kullanici.sk_email),
                new Claim(ClaimTypes.Role, "Servis"),
                new Claim("ServisId", kullanici.sk_servis_id.ToString()),
                new Claim("ServisKullaniciId", kullanici.sk_id.ToString()),
                new Claim("ServisAdi", kullanici.servis_adi)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(90) // telefonda oturum uzun kalsın (yaşlı kullanıcı dostu)
                });

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // ---------- İŞLERİM ----------

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"/api/ServisPortal/isler/{ServisId}");
            var isler = new List<GetServisIsDto>();
            if (response.IsSuccessStatusCode)
            {
                isler = JsonConvert.DeserializeObject<List<GetServisIsDto>>(
                    await response.Content.ReadAsStringAsync()) ?? new();
            }
            else
            {
                ViewBag.ErrorMessage = "İşler yüklenemedi. Lütfen tekrar deneyin.";
            }
            return View(isler);
        }

        // ---------- HİZMET FORMU ----------

        [HttpGet]
        public async Task<IActionResult> Form(int aksId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"/api/ServisPortal/is/{aksId}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "İş bulunamadı.";
                return RedirectToAction("Index");
            }

            var detay = JsonConvert.DeserializeObject<GetServisIsDto>(
                await response.Content.ReadAsStringAsync())!;

            // Başkasının işini açamasın
            var isler = await GetIslerim(client);
            if (!isler.Any(i => i.aks_id == aksId))
            {
                TempData["ErrorMessage"] = "Bu iş size atanmamış.";
                return RedirectToAction("Index");
            }

            // Form zaten doldurulduysa görüntülemeye yönlendir
            if (detay.sf_id != null)
                return RedirectToAction("FormDetay", new { sfId = detay.sf_id });

            return View(detay);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Form(CreateServisFormDto dto, List<IFormFile> fotograflar)
        {
            var client = _httpClientFactory.CreateClient();

            // Sunucu tarafında kimlikle doldur (formdan gelen değere güvenme)
            dto.sf_servis_id = ServisId;
            dto.sf_kullanici_id = KullaniciId;

            var body = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/api/ServisPortal/form", body);

            if (!response.IsSuccessStatusCode)
            {
                var hata = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = "Form kaydedilemedi: " + hata;
                return RedirectToAction("Form", new { aksId = dto.sf_aksiyon_id });
            }

            var sonuc = JsonConvert.DeserializeAnonymousType(
                await response.Content.ReadAsStringAsync(), new { sf_id = 0, sf_no = "" })!;

            // Fotoğrafları tek tek yükle
            int yuklenen = 0, hatali = 0;
            foreach (var foto in fotograflar ?? new List<IFormFile>())
            {
                if (foto.Length == 0) continue;
                using var mp = new MultipartFormDataContent();
                var sc = new StreamContent(foto.OpenReadStream());
                sc.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                    string.IsNullOrEmpty(foto.ContentType) ? "application/octet-stream" : foto.ContentType);
                mp.Add(sc, "file", foto.FileName);
                var fresp = await client.PostAsync($"/api/ServisPortal/form/{sonuc.sf_id}/resim", mp);
                if (fresp.IsSuccessStatusCode) yuklenen++; else hatali++;
            }

            TempData["SuccessMessage"] = $"Form kaydedildi ({sonuc.sf_no})." +
                (yuklenen > 0 ? $" {yuklenen} fotoğraf yüklendi." : "") +
                (hatali > 0 ? $" {hatali} fotoğraf yüklenemedi!" : "");
            return RedirectToAction("FormDetay", new { sfId = sonuc.sf_id });
        }

        [HttpGet]
        public async Task<IActionResult> FormDetay(int sfId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"/api/ServisPortal/form/{sfId}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Form bulunamadı.";
                return RedirectToAction("Index");
            }

            var model = JsonConvert.DeserializeObject<FormDetayViewModel>(
                await response.Content.ReadAsStringAsync())!;

            // Servis yalnızca kendi formunu görebilsin
            if (model.form.sf_servis_id != ServisId)
            {
                TempData["ErrorMessage"] = "Bu form size ait değil.";
                return RedirectToAction("Index");
            }

            ViewBag.ApiBaseUrl = _apiBaseUrl;
            return View(model);
        }

        private async Task<List<GetServisIsDto>> GetIslerim(HttpClient client)
        {
            var resp = await client.GetAsync($"/api/ServisPortal/isler/{ServisId}");
            if (!resp.IsSuccessStatusCode) return new();
            return JsonConvert.DeserializeObject<List<GetServisIsDto>>(
                await resp.Content.ReadAsStringAsync()) ?? new();
        }

        // ---------- WEB PUSH ----------

        /// <summary>Tarayıcıdan gelen push aboneliğini API'ye iletir</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PushAbone(string endpoint, string p256dh, string auth)
        {
            var client = _httpClientFactory.CreateClient();
            var dto = new { sk_id = KullaniciId, endpoint, p256dh, auth };
            var body = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync("/api/ServisPortal/push/abone", body);
            return resp.IsSuccessStatusCode ? Ok() : StatusCode(500);
        }

        /// <summary>Push aboneliğini sildirir</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PushAboneSil(string endpoint)
        {
            var client = _httpClientFactory.CreateClient();
            var body = new StringContent(JsonConvert.SerializeObject(new { endpoint }), Encoding.UTF8, "application/json");
            await client.PostAsync("/api/ServisPortal/push/abone-sil", body);
            return Ok();
        }
    }
}
