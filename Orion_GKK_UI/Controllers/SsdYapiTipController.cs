// SSD_YAPITIP Controller and DTOs
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdYapiTipDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdYapiTipController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdYapiTipController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdYapiTip");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdYapiTipDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdYapiTipDto>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateSsdYapiTipDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdYapiTipDto createSsdYapiTipDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdYapiTipDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdYapiTip", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Yeni Yapı Tipi eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdYapiTipDto);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"/api/SsdYapiTip/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Yapı Tipi silinemedi.";
            return RedirectToAction("Index");
        }
    }
}