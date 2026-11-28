using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.GkkKayitDtos;
using Orion_GKK_UI.Dtos.KontrolKayitDtos;
using Orion_GKK_UI.Dtos.KontrolTanimDtos;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Orion_GKK_UI.Dtos.StokHareketDtos;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class GkkKayitController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public GkkKayitController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/GkkKayit");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultGkkKayitDto>>(jsonData);
                return View(values);
            }
            return View(new List<ResultGkkKayitDto>());
        }

        public async Task<IActionResult> ananisikim()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/GkkKayit");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultGkkKayitDto>>(jsonData);
                return View(values);
            }
            return View(new List<ResultGkkKayitDto>());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient();
            var stokHareketResponse = await client.GetAsync("/api/StokHareket");
            if (stokHareketResponse.IsSuccessStatusCode)
            {
                var stokHareketJsonData = await stokHareketResponse.Content.ReadAsStringAsync();
                var stokHareketList = JsonConvert.DeserializeObject<List<StokHareketStokDto>>(stokHareketJsonData);
                ViewBag.StokHareketList = stokHareketList;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateGkkKayitDto createGkkKayitDto)
        {
            createGkkKayitDto.gkk_islemtarihi = DateTime.Now;
            createGkkKayitDto.gkk_kontroltarihi = DateTime.Now;
            createGkkKayitDto.gkk_statu = true;

            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createGkkKayitDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/GkkKayit", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Gkk Kaydı eklenemedi. Hata: {responseContent}";
            }
            return View(createGkkKayitDto);
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/GkkKayit/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateGkkKayitDto = JsonConvert.DeserializeObject<UpdateGkkKayitDto>(jsonData);
                if (updateGkkKayitDto == null)
                {
                    ViewBag.ErrorMessage = "Gkk Kaydı bulunamadı.";
                    return View();
                }
                return View(updateGkkKayitDto);
            }
            ViewBag.ErrorMessage = "API çağrısı başarısız oldu: " + responseMessage.ReasonPhrase;
            return View();
        }






        [HttpPost]
        public async Task<IActionResult> Update(UpdateGkkKayitDto updateGkkKayitDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateGkkKayitDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/GkkKayit", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Gkk Kaydı güncellenemedi. Hata: {responseContent}";
            }
            return View(updateGkkKayitDto);
        }

        public async Task<IActionResult> GorevlereGit(int id)
        {


            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/KontrolKayitlari/Gkk/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<KontrolKayitDto>>(jsonData);
                return View(values);
            }
            ViewBag.ErrorMessage = "Görevler yüklenemedi.";
            return View(new List<KontrolKayitDto>());

        }

        public async Task<IActionResult> SonGorev(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/KontrolKayitlari/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var kontrolKayit = JsonConvert.DeserializeObject<KontrolKayitDto>(jsonData);

                if (kontrolKayit != null)
                {
                    var kontrolTanimResponse = await client.GetAsync($"/api/KontrolTanim/{kontrolKayit.kk_ktid}");
                    if (kontrolTanimResponse.IsSuccessStatusCode)
                    {
                        var kontrolTanimJsonData = await kontrolTanimResponse.Content.ReadAsStringAsync();
                        var kontrolTanim = JsonConvert.DeserializeObject<KontrolTanimDto>(kontrolTanimJsonData);
                        ViewBag.KontrolTanim = kontrolTanim;
                        return View("SonGorev", kontrolKayit);
                    }
                }
            }
            ViewBag.ErrorMessage = "Kayıt yüklenemedi.";
            return RedirectToAction("GorevlereGit");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateKontrolKayit(KontrolKayitDto updateKontrolKayitDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateKontrolKayitDto);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("/api/KontrolKayitlari", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GorevlereGit", new { id = updateKontrolKayitDto.kk_gkkid });
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            ViewBag.ErrorMessage = $"Kayıt güncellenemedi. Hata: {responseContent}";
            return View("SonGorev", updateKontrolKayitDto);
        }
    }
}
