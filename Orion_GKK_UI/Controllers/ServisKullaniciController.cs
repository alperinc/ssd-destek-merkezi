using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.ServisPortalDtos;
using Orion_GKK_UI.Dtos.SsdServisDtos;
using System.Text;

namespace Orion_GKK_UI.Controllers
{
    /// <summary>
    /// Teknik servis portal kullanıcılarının yönetimi (ekle / şifre sıfırla / aktif-pasif).
    /// Yalnızca Admin rolü erişebilir.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class ServisKullaniciController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ServisKullaniciController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            var kullanicilar = new List<GetServisKullaniciYonetimDto>();
            var resp = await client.GetAsync("/api/ServisPortal/kullanicilar");
            if (resp.IsSuccessStatusCode)
            {
                kullanicilar = JsonConvert.DeserializeObject<List<GetServisKullaniciYonetimDto>>(
                    await resp.Content.ReadAsStringAsync()) ?? new();
            }
            else
            {
                ViewBag.ErrorMessage = "Kullanıcı listesi yüklenemedi.";
            }

            // Yeni kullanıcı formu için servis listesi
            var servisResp = await client.GetAsync("/api/SsdServis");
            if (servisResp.IsSuccessStatusCode)
            {
                var servisler = JsonConvert.DeserializeObject<List<GetSsdServisDto>>(
                    await servisResp.Content.ReadAsStringAsync()) ?? new();
                ViewBag.ServisListesi = servisler
                    .OrderBy(s => s.servis_adi)
                    .Select(s => new SelectListItem
                    {
                        Value = s.servis_id.ToString(),
                        Text = $"{s.servis_adi} ({s.servis_il})"
                    }).ToList();
            }
            else
            {
                ViewBag.ServisListesi = new List<SelectListItem>();
            }

            return View(kullanicilar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int sk_servis_id, string sk_ad, string sk_email, string sifre)
        {
            var client = _httpClientFactory.CreateClient();
            var dto = new { sk_servis_id, sk_ad, sk_email, sifre };
            var body = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync("/api/ServisPortal/kullanici", body);

            if (resp.IsSuccessStatusCode)
                TempData["SuccessMessage"] = $"Kullanıcı eklendi: {sk_email}";
            else
                TempData["ErrorMessage"] = "Kullanıcı eklenemedi: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SifreSifirla(int sk_id, string yeni_sifre)
        {
            var client = _httpClientFactory.CreateClient();
            var body = new StringContent(JsonConvert.SerializeObject(new { sk_id, yeni_sifre }), Encoding.UTF8, "application/json");
            var resp = await client.PutAsync("/api/ServisPortal/kullanici/sifre", body);

            if (resp.IsSuccessStatusCode)
                TempData["SuccessMessage"] = "Şifre güncellendi.";
            else
                TempData["ErrorMessage"] = "Şifre güncellenemedi: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AktifDegistir(int sk_id, bool sk_aktif)
        {
            var client = _httpClientFactory.CreateClient();
            var body = new StringContent(JsonConvert.SerializeObject(new { sk_id, sk_aktif }), Encoding.UTF8, "application/json");
            var resp = await client.PutAsync("/api/ServisPortal/kullanici/aktif", body);

            if (resp.IsSuccessStatusCode)
                TempData["SuccessMessage"] = sk_aktif ? "Kullanıcı aktifleştirildi." : "Kullanıcı pasifleştirildi.";
            else
                TempData["ErrorMessage"] = "İşlem başarısız: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Index");
        }
    }
}
