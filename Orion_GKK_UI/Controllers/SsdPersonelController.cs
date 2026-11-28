using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdPersonelDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    // Sistem/kişi tanımları yalnızca yöneticiye açıktır (önceden yalnızca silme kısıtlıydı).
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdPersonelController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdPersonelController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdPersonel");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdPersonelDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdPersonelDto>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateSsdPersonelDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdPersonelDto createSsdPersonelDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdPersonelDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdPersonel", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Yeni Personel eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdPersonelDto);
        }

        [HttpPost]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"/api/SsdPersonel/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Personel silinemedi.";
            return RedirectToAction("Index");
        }
    }
}
