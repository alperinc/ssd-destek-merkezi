using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdTeshisDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdTeshisController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdTeshisController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Index Action: List all SSD Teshis
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdTeshis");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdTeshisDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdTeshisDto>());
        }

        // Create Action (GET): Display form for creating a new SSD Teshis
        [HttpGet]
        public IActionResult Create()
        {
            var model = new CreateSsdTeshisDto();
            return View(model);
        }

        // Create Action (POST): Handle form submission for creating a new SSD Teshis
        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdTeshisDto createSsdTeshisDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdTeshisDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdTeshis", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Teşhis eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdTeshisDto);
        }

        // Update Action (GET): Display form for updating an existing SSD Teshis
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/SsdTeshis/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateSsdTeshisDto = JsonConvert.DeserializeObject<UpdateSsdTeshisDto>(jsonData);
                if (updateSsdTeshisDto == null)
                {
                    ViewBag.ErrorMessage = "Teşhis kaydı bulunamadı.";
                    return View();
                }
                return View(updateSsdTeshisDto);
            }
            ViewBag.ErrorMessage = "API çağrısı başarısız oldu: " + responseMessage.ReasonPhrase;
            return View();
        }

        // Update Action (POST): Handle form submission for updating an existing SSD Teshis
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSsdTeshisDto updateSsdTeshisDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateSsdTeshisDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/SsdTeshis", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    ViewBag.ErrorMessage = $"Teşhis güncellenemedi. Hata: {responseContent}";
                }
            }
            return View(updateSsdTeshisDto);
        }

        // Delete Action: Handle deletion of an SSD Teshis
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"/api/SsdTeshis/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Silme işlemi başarısız oldu.";
            return RedirectToAction("Index");
        }
    }
}
