// SSD_Tip UI Controller
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdTipDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdTipController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdTipController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Index Action: List all SSD Tip
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdTip");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdTipDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdTipDto>());
        }

        // Create Action (GET): Display form for creating a new SSD Tip
        [HttpGet]
        public IActionResult Create()
        {
            var model = new CreateSsdTipDto(); // Boş bir model oluşturun
            return View(model);
        }


        // Create Action (POST): Handle form submission for creating a new SSD Tip
        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdTipDto createSsdTipDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdTipDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdTip", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Tip eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdTipDto);
        }

        // Update Action (GET): Display form for updating an existing SSD Tip
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/SsdTip/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateSsdTipDto = JsonConvert.DeserializeObject<UpdateSsdTipDto>(jsonData);
                if (updateSsdTipDto == null)
                {
                    ViewBag.ErrorMessage = "Tip kaydı bulunamadı.";
                    return View();
                }
                return View(updateSsdTipDto);
            }
            ViewBag.ErrorMessage = "API çağrısı başarısız oldu: " + responseMessage.ReasonPhrase;
            return View();
        }

        // Update Action (POST): Handle form submission for updating an existing SSD Tip
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSsdTipDto updateSsdTipDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateSsdTipDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/SsdTip", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    ViewBag.ErrorMessage = $"Tip güncellenemedi. Hata: {responseContent}";
                }
            }
            return View(updateSsdTipDto);
        }


        // Delete Action: Handle deletion of an SSD Tip
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"/api/SsdTip/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Silme işlemi başarısız oldu.";
            return RedirectToAction("Index");
        }
    }
}
