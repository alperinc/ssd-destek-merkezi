using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.OperatorKullaniciDtos;
using System.Text;

namespace Orion_GKK_UI.Controllers
{
    /// <summary>
    /// Operatör (Admin/User) kullanıcılarının yönetimi: ekle / şifre sıfırla /
    /// rol değiştir (Admin↔User) / aktif-pasif. Yalnızca Admin rolü erişebilir.
    /// Kendini kilitlemeyi önlemek için Admin kendi rolünü düşüremez / kendini pasifleştiremez.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class OperatorKullaniciController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OperatorKullaniciController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var kullanicilar = new List<GetOperatorKullaniciYonetimDto>();

            var resp = await client.GetAsync("/api/OperatorKullanici");
            if (resp.IsSuccessStatusCode)
            {
                kullanicilar = JsonConvert.DeserializeObject<List<GetOperatorKullaniciYonetimDto>>(
                    await resp.Content.ReadAsStringAsync()) ?? new();
            }
            else
            {
                ViewBag.ErrorMessage = "Kullanıcı listesi yüklenemedi.";
            }

            return View(kullanicilar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(string ok_email, string sifre, string ok_rol, string ok_dil)
        {
            var client = _httpClientFactory.CreateClient();
            var dto = new { ok_email, sifre, ok_rol, ok_dil };
            var body = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync("/api/OperatorKullanici", body);

            if (resp.IsSuccessStatusCode)
                TempData["SuccessMessage"] = $"Kullanıcı eklendi: {ok_email}";
            else
                TempData["ErrorMessage"] = "Kullanıcı eklenemedi: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SifreSifirla(int ok_id, string yeni_sifre)
        {
            var client = _httpClientFactory.CreateClient();
            var body = new StringContent(JsonConvert.SerializeObject(new { ok_id, yeni_sifre }), Encoding.UTF8, "application/json");
            var resp = await client.PutAsync("/api/OperatorKullanici/sifre", body);

            if (resp.IsSuccessStatusCode)
                TempData["SuccessMessage"] = "Şifre güncellendi.";
            else
                TempData["ErrorMessage"] = "Şifre güncellenemedi: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(int ok_id, string ok_email, string ok_rol)
        {
            // Kendini kilitleme koruması: son adminin kendini User yapması engellenir.
            if (ok_rol == "User" && string.Equals(ok_email, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "Kendi rolünüzü User'a düşüremezsiniz (kilitlenme riski).";
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();
            var body = new StringContent(JsonConvert.SerializeObject(new { ok_id, ok_rol }), Encoding.UTF8, "application/json");
            var resp = await client.PutAsync("/api/OperatorKullanici/rol", body);

            if (resp.IsSuccessStatusCode)
                TempData["SuccessMessage"] = $"{ok_email} → {ok_rol}";
            else
                TempData["ErrorMessage"] = "Rol değiştirilemedi: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AktifDegistir(int ok_id, string ok_email, bool ok_aktif)
        {
            // Kendini kilitleme koruması: kullanıcı kendini pasifleştiremez.
            if (!ok_aktif && string.Equals(ok_email, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "Kendi hesabınızı pasifleştiremezsiniz.";
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();
            var body = new StringContent(JsonConvert.SerializeObject(new { ok_id, ok_aktif }), Encoding.UTF8, "application/json");
            var resp = await client.PutAsync("/api/OperatorKullanici/aktif", body);

            if (resp.IsSuccessStatusCode)
                TempData["SuccessMessage"] = ok_aktif ? "Kullanıcı aktifleştirildi." : "Kullanıcı pasifleştirildi.";
            else
                TempData["ErrorMessage"] = "İşlem başarısız: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Index");
        }
    }
}
