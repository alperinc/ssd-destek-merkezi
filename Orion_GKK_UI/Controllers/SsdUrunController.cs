using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.StokDtos;
using Orion_GKK_UI.Dtos.SsdUrunDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class SsdUrunController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdUrunController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Index Action: List all SSD Uruns
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/SsdUrun");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetSsdUrunDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetSsdUrunDto>());
        }

        // GET: SsdUrun/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> CopyStokToUrun()
        {
            var client = _httpClientFactory.CreateClient();

            // Stok listesini al
            var responseMessage = await client.GetAsync("/api/Stok/GetStoklarByKod");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var stokList = JsonConvert.DeserializeObject<List<ResultStokDto>>(jsonData);
                ViewBag.StokList = stokList;
            }
            else
            {
                ViewBag.ErrorMessage = "Stoklar yüklenirken bir hata oluştu.";
                ViewBag.StokList = new List<ResultStokDto>();
            }

            // SSD Ürün listesini al
            var ssdResponse = await client.GetAsync("/api/SsdUrun");
            if (ssdResponse.IsSuccessStatusCode)
            {
                var ssdJsonData = await ssdResponse.Content.ReadAsStringAsync();
                var ssdUrunList = JsonConvert.DeserializeObject<List<GetSsdUrunDto>>(ssdJsonData);
                return View(ssdUrunList);
            }
            else
            {
                ViewBag.ErrorMessage = "SSD Ürün listesi yüklenirken bir hata oluştu.";
                return View(new List<GetSsdUrunDto>());
            }
        }



        [HttpPost]
        public async Task<IActionResult> CopyStokToUrun([FromBody] CopyStokRequest request)
        {
            if (request == null || request.stokId <= 0)
            {
                return Json(new { success = false, message = "Geçersiz stok ID" });
            }

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.PostAsync($"/api/SsdUrun/CopyStokToUrun?stokId={request.stokId}", null);

            var responseContent = await responseMessage.Content.ReadAsStringAsync();

            if (responseMessage.IsSuccessStatusCode)
            {
                var apiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
                return Json(apiResponse);
            }
            else
            {
                var apiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
                return Json(apiResponse);
            }
        }





        // POST: SsdUrun/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdUrunDto createSsdUrunDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSsdUrunDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdUrun", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Ürün eklenemedi. Hata: {responseContent}";
            }
            return View(createSsdUrunDto);
        }

        // GET: SsdUrun/Update/5
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/SsdUrun/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateSsdUrunDto = JsonConvert.DeserializeObject<UpdateSsdUrunDto>(jsonData);
                return View(updateSsdUrunDto);
            }
            return RedirectToAction("Index");
        }


        // POST: SsdUrun/Update
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSsdUrunDto updateSsdUrunDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateSsdUrunDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/SsdUrun", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Ürün güncellenemedi. Hata: {responseContent}";
            }
            return View(updateSsdUrunDto);
        }

        // POST: SsdUrun/Delete/5  (önceden GET ile siliyordu; tek bir bağlantıyla kayıt silinebiliyordu)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"/api/SsdUrun/{id}");
            return RedirectToAction("Index");
        }
    }
}
