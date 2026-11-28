using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdIadeDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    public class SsdIadeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdIadeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Index Action: List all SSD Iades
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdIade");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdIadeDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdIadeDto>());
        }

        // GET: SsdIade/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: SsdIade/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdIadeDto createSsdIadeDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdIadeDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdIade", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"İade eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdIadeDto);
        }

        // GET: SsdIade/Update/5
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/SsdIade/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateSsdIadeDto = JsonConvert.DeserializeObject<UpdateSsdIadeDto>(jsonData);
                return View(updateSsdIadeDto);
            }
            return RedirectToAction("Index");
        }

        // POST: SsdIade/Update
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSsdIadeDto updateSsdIadeDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateSsdIadeDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/SsdIade", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"İade güncellenemedi. Hata: {responseContent}";
            }
            return View(updateSsdIadeDto);
        }

        // POST: SsdIade/Delete/5  (önceden GET ile siliyordu; bağlantı önizleme/ön yükleme bile kayıt silebilirdi)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"/api/SsdIade/{id}");
            return RedirectToAction("Index");
        }
    }
}
