using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Orion_GKK_UI.Dtos.OperatorKullaniciDtos;
using Orion_GKK_UI.Demo;

namespace Orion_GKK_UI.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Choose()
        {
            // Demo: işletme seçim ekranı yok, eski linkler doğrudan girişe gider.
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Login(bool cikis, [FromServices] Microsoft.Extensions.Options.IOptions<DemoAyarlari> demo)
        {
            // Zaten girişliyse doğrudan kendi paneline yönlendir
            if (User?.Identity?.IsAuthenticated == true)
            {
                return User.IsInRole(Roller.Servis)
                    ? RedirectToAction("Index", "Servis")
                    : RedirectToAction("Dashboard", "SsdBildirim");
            }

            // Demo: ziyaretçi giriş ekranıyla uğraşmadan yönetici olarak panele düşer.
            // Çıkış yapan kullanıcı (cikis=true) giriş ekranını görür ve başka bir demo rolü seçebilir.
            var d = demo.Value;
            if (d.Enabled && !cikis && !string.IsNullOrEmpty(d.OtomatikGirisRolu) &&
                d.Hesaplar.TryGetValue(d.OtomatikGirisRolu, out var hesap) &&
                !string.IsNullOrEmpty(hesap.Email) && !string.IsNullOrEmpty(hesap.Sifre))
            {
                var sonuc = await Login(hesap.Email, hesap.Sifre, rememberMe: false);
                if (sonuc is RedirectToActionResult) return RedirectToAction("Dashboard", "SsdBildirim");
                ViewBag.ErrorMessage = null; // otomatik giriş olmazsa normal giriş ekranı
            }
            return View("Login");
        }

        /// <summary>
        /// Demo modunda tek tıkla giriş. Şifre hiçbir zaman arayüze gelmez; sunucu ortam
        /// değişkenindeki şifreyle normal giriş akışını (API doğrulaması) kullanır.
        /// </summary>
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DemoGiris(string rol, [FromServices] Microsoft.Extensions.Options.IOptions<DemoAyarlari> demo)
        {
            if (!demo.Value.Enabled || string.IsNullOrWhiteSpace(rol) ||
                !demo.Value.Hesaplar.TryGetValue(rol, out var hesap) ||
                string.IsNullOrEmpty(hesap.Email) || string.IsNullOrEmpty(hesap.Sifre))
            {
                return NotFound();
            }
            return await Login(hesap.Email, hesap.Sifre, rememberMe: false);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe = false)
        {
            // Operatör kullanıcıları artık DB'de (SSD_OPERATOR_KULLANICI). Doğrulama API'de yapılır.
            var client = _httpClientFactory.CreateClient();
            var loginBody = new StringContent(
                JsonConvert.SerializeObject(new { email = email?.Trim(), sifre = password ?? string.Empty }),
                Encoding.UTF8, "application/json");
            var resp = await client.PostAsync("/api/OperatorKullanici/login", loginBody);

            if (resp.IsSuccessStatusCode)
            {
                var user = JsonConvert.DeserializeObject<GetOperatorKullaniciDto>(
                    await resp.Content.ReadAsStringAsync());

                if (user != null)
                {
                    var rol = string.IsNullOrWhiteSpace(user.ok_rol) ? "User" : user.ok_rol;
                    var dil = string.IsNullOrWhiteSpace(user.ok_dil) ? "tr" : user.ok_dil;

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.ok_email),
                        new Claim(ClaimTypes.Email, user.ok_email),
                        new Claim(ClaimTypes.Role, rol),
                        new Claim("Language", dil)
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    var authProps = new AuthenticationProperties
                    {
                        IsPersistent = rememberMe,
                        // "Beni Hatırla" işaretliyse tarayıcı kapansa bile 90 gün açık kalır;
                        // değilse oturum (tarayıcı kapanınca biter, 8 saat kayan süre).
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(rememberMe ? 90 : (8.0 / 24))
                    };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);

                    // Kullanıcının dili için kültür cookie'si
                    Response.Cookies.Append(
                        CookieRequestCultureProvider.DefaultCookieName,
                        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(dil)),
                        new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(7) }
                    );

                    return RedirectToAction("Index", "SsdBildirim");
                }
            }

            // Giriş başarısız olduğunda hata mesajı göster
            ViewBag.ErrorMessage = "Geçersiz giriş denemesi. Lütfen tekrar deneyin.";
            return View("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", new { cikis = true }); // demo otomatik girişine geri düşmesin
        }

        [HttpGet]
        public IActionResult Klavuz()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Klavuz2()
        {
            return View();
        }
    }
}
