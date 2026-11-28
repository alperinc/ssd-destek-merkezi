// SSD_YONLENDIREN Controller and DTOs
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdYonlendirenDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdYonlendirenController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdYonlendirenController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdYonlendiren");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdYonlendirenDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdYonlendirenDto>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateSsdYonlendirenDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdYonlendirenDto createSsdYonlendirenDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdYonlendirenDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdYonlendiren", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Yeni Yönlendiren eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdYonlendirenDto);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"/api/SsdYonlendiren/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Yönlendiren silinemedi.";
            return RedirectToAction("Index");
        }
    }
}