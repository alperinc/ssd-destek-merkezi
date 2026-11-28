using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdMusteriDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    public class SsdMusteriController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdMusteriController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Index Action: List all SSD Musteris
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdMusteri");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdMusteriDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdMusteriDto>());
        }

        // Get Action for Create View
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Post Action for Create SSD Musteri
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSsdMusteriDto createSsdMusteriDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdMusteriDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdMusteri", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index", "SsdMusteri");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                return BadRequest(responseContent);
            }
            return BadRequest("Geçersiz veri.");
        }

        [HttpPost("SsdMusteri/CreateJson")]
        public async Task<IActionResult> CreateJson([FromBody] CreateSsdMusteriDto createSsdMusteriDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdMusteriDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdMusteri", content);
                if (response.IsSuccessStatusCode)
                {
                    return Ok();
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                return BadRequest(responseContent);
            }
            return BadRequest("Invalid data.");
        }



        // Get Action for Update View
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/SsdMusteri/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateSsdMusteriDto = JsonConvert.DeserializeObject<UpdateSsdMusteriDto>(jsonData);
                if (updateSsdMusteriDto == null)
                {
                    ViewBag.ErrorMessage = "Müşteri bulunamadı.";
                    return View();
                }
                return View(updateSsdMusteriDto);
            }
            ViewBag.ErrorMessage = "API çağrısı başarısız oldu: " + responseMessage.ReasonPhrase;
            return View();
        }

        // Post Action for Update SSD Musteri
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSsdMusteriDto updateSsdMusteriDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateSsdMusteriDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await client.PutAsync("/api/SsdMusteri", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }

                // Log the error message if the request failed
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Müşteri güncellenemedi. Hata: {responseContent}";
            }
            else
            {
                ViewBag.ErrorMessage = "Form doğrulama hatası var. Lütfen gerekli alanları doğru doldurun.";
            }

            return View(updateSsdMusteriDto);
        }


    }
}
