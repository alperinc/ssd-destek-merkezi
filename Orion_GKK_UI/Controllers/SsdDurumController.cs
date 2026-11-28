// SSD_DURUM Controller and DTOs
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdDurumDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    // Sistem/kişi tanımları yalnızca yöneticiye açıktır (önceden yalnızca silme kısıtlıydı).
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdDurumController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdDurumController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdDurum");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdDurumDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdDurumDto>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateSsdDurumDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdDurumDto createSsdDurumDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdDurumDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdDurum", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Yeni Durum eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdDurumDto);
        }

        [HttpPost]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"/api/SsdDurum/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Durum silinemedi.";
            return RedirectToAction("Index");
        }
    }
}