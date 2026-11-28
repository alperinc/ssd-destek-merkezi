using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdServisDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdServisController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdServisController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Index Action: List all SSD Servis
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdServis");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdServisDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdServisDto>());
        }

        // Create Action (GET): Display form for creating a new SSD Servis
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Create Action (POST): Handle form submission for creating a new SSD Servis
        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdServisDto createSsdServisDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdServisDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdServis", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Servis eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdServisDto);
        }

        // Update Action (GET): Display form for updating an existing SSD Servis
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/SsdServis/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateSsdServisDto = JsonConvert.DeserializeObject<UpdateSsdServisDto>(jsonData);
                if (updateSsdServisDto == null)
                {
                    ViewBag.ErrorMessage = "Servis kaydı bulunamadı.";
                    return View();
                }
                return View(updateSsdServisDto);
            }
            ViewBag.ErrorMessage = "API çağrısı başarısız oldu: " + responseMessage.ReasonPhrase;
            return View();
        }

        // Update Action (POST): Handle form submission for updating an existing SSD Servis
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSsdServisDto updateSsdServisDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateSsdServisDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/SsdServis", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Servis güncellenemedi. Hata: {responseContent}";
            }
            return View(updateSsdServisDto);
        }
    }
}
