using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdSecimDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    // Sistem/kişi tanımları yalnızca yöneticiye açıktır (önceden yalnızca silme kısıtlıydı).
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdSecimController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdSecimController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdSecim");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdSecimDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdSecimDto>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateSsdSecimDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdSecimDto createSsdSecimDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdSecimDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdSecim", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Yeni Seçim eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdSecimDto);
        }

        [HttpPost]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"/api/SsdSecim/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Seçim silinemedi.";
            return RedirectToAction("Index");
        }
    }
}
