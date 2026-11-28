using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.ServisPortalDtos;
using System.Text;

namespace Orion_GKK_UI.Controllers
{
    /// <summary>
    /// Operatör dashboard'u: teknik servislerden gelen hizmet formlarının takibi.
    /// (FallbackPolicy gereği yalnızca Admin/User rolü erişir.)
    /// </summary>
    public class ServisTakipController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;

        public ServisTakipController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _apiBaseUrl = (configuration["ApiSettings:BaseUrl"] ?? "").TrimEnd('/');
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("/api/ServisPortal/takip");
            var liste = new List<GetFormTakipDto>();
            if (response.IsSuccessStatusCode)
            {
                liste = JsonConvert.DeserializeObject<List<GetFormTakipDto>>(
                    await response.Content.ReadAsStringAsync()) ?? new();
            }
            else
            {
                ViewBag.ErrorMessage = "Form listesi yüklenemedi.";
            }
            return View(liste);
        }

        [HttpGet]
        public async Task<IActionResult> Detay(int sfId)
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
            ViewBag.ApiBaseUrl = _apiBaseUrl;
            return View(model);
        }

        /// <summary>"Üretici firma tarafından doldurulacaktır" anket bölümü</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anket(int sf_id, bool? sf_ucret_alindi, bool? sf_servis_memnun, bool? sf_urun_memnun, bool? sf_tavsiye_eder)
        {
            var client = _httpClientFactory.CreateClient();
            var dto = new { sf_id, sf_ucret_alindi, sf_servis_memnun, sf_urun_memnun, sf_tavsiye_eder };
            var body = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var response = await client.PutAsync("/api/ServisPortal/form/anket", body);

            TempData[response.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccessStatusCode ? "Anket kaydedildi." : "Anket kaydedilemedi.";
            return RedirectToAction("Detay", new { sfId = sf_id });
        }
    }
}
