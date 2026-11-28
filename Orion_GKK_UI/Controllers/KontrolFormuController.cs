using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.KontrolFormuDtos;
using Orion_GKK_UI.Dtos.KontrolFormuKayitDtos;
using Orion_GKK_UI.Dtos.KontrolTanimDtos;
using Orion_GKK_UI.Dtos.IsemriDtos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class KontrolFormuController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public KontrolFormuController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/KontrolFormu");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetKontrolFormuDto>>(jsonData);
                return View(values);
            }
            return View(new List<GetKontrolFormuDto>());
        }

        [HttpGet]
        public async Task<IActionResult> GetIsemriDetails(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/Isemri/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var isemriDetails = JsonConvert.DeserializeObject<IsemriDto>(jsonData);
                return Json(new
                {
                    isemri_adi = isemriDetails.isemri_adi,
                    isemri_kodu = isemriDetails.isemri_kodu,
                    isemri_mamul = isemriDetails.isemri_mamul
                });
            }
            return NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient();
            var isemriResponse = await client.GetAsync("/api/Isemri");
            if (isemriResponse.IsSuccessStatusCode)
            {
                var isemriJsonData = await isemriResponse.Content.ReadAsStringAsync();
                var isemriList = JsonConvert.DeserializeObject<List<IsemriDto>>(isemriJsonData);
                ViewBag.IsemriList = new SelectList(isemriList, "isemri_id", "DropdownText");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateKontrolFormuDto createKontrolFormuDto)
        {
            createKontrolFormuDto.kf_islemtarihi = DateTime.Now;
            createKontrolFormuDto.kf_tarih = DateTime.Now;

            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createKontrolFormuDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/KontrolFormu", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Kontrol Formu eklenemedi. Hata: {responseContent}";

                // İstemciyi yeniden tanımla ve isemri listesini yeniden yükle
                client = _httpClientFactory.CreateClient();
                var isemriResponse = await client.GetAsync("/api/Isemri");
                if (isemriResponse.IsSuccessStatusCode)
                {
                    var isemriJsonData = await isemriResponse.Content.ReadAsStringAsync();
                    var isemriList = JsonConvert.DeserializeObject<List<IsemriDto>>(isemriJsonData);
                    ViewBag.IsemriList = new SelectList(isemriList, "isemri_id", "DropdownText");
                }
            }
            return View(createKontrolFormuDto);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/KontrolFormu/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateKontrolFormuDto = JsonConvert.DeserializeObject<UpdateKontrolFormuDto>(jsonData);
                if (updateKontrolFormuDto == null)
                {
                    ViewBag.ErrorMessage = "Kontrol Formu bulunamadı.";
                    return View();
                }
                return View(updateKontrolFormuDto);
            }
            ViewBag.ErrorMessage = "API çağrısı başarısız oldu: " + responseMessage.ReasonPhrase;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateKontrolFormuDto updateKontrolFormuDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateKontrolFormuDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/KontrolFormu", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Kontrol Formu güncellenemedi. Hata: {responseContent}";
            }
            return View(updateKontrolFormuDto);
        }

        public async Task<IActionResult> GorevlereGit(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/KontrolFormuKayitlari/KontrolFormu/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<KontrolFormuKayitDto>>(jsonData);
                return View(values);
            }
            ViewBag.ErrorMessage = "Görevler yüklenemedi.";
            return View(new List<KontrolFormuKayitDto>());
        }

        public async Task<IActionResult> SonGorev(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/KontrolFormuKayitlari/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var kontrolFormuKayit = JsonConvert.DeserializeObject<KontrolFormuKayitDto>(jsonData);

                if (kontrolFormuKayit != null)
                {
                    var kontrolTanimResponse = await client.GetAsync($"/api/KontrolTanim/{kontrolFormuKayit.kfk_ktid}");
                    if (kontrolTanimResponse.IsSuccessStatusCode)
                    {
                        var kontrolTanimJsonData = await kontrolTanimResponse.Content.ReadAsStringAsync();
                        var kontrolTanim = JsonConvert.DeserializeObject<KontrolTanimDto>(kontrolTanimJsonData);
                        ViewBag.KontrolTanim = kontrolTanim;
                        return View("SonGorev", kontrolFormuKayit);
                    }
                }
            }
            ViewBag.ErrorMessage = "Kayıt yüklenemedi.";
            return RedirectToAction("GorevlereGit");
        }

        //[HttpPost]
        //public async Task<IActionResult> UpdateKontrolFormuKayit(KontrolFormuKayitDto updateKontrolFormuKayitDto)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var jsonData = JsonConvert.SerializeObject(updateKontrolFormuKayitDto);
        //    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
        //    var response = await client.PutAsync("/api/KontrolFormuKayitlari", content);
        //    if (response.IsSuccessStatusCode)
        //    {
        //        return RedirectToAction("GorevlereGit", new { id = updateKontrolFormuKayitDto.kfk_kfid });
        //    }
        //    var responseContent = await response.Content.ReadAsStringAsync();
        //    ViewBag.ErrorMessage = $"Kayıt güncellenemedi. Hata: {responseContent}";
        //    return View("SonGorev", updateKontrolFormuKayitDto);
        //}
        [HttpPost]
        public async Task<IActionResult> UpdateKontrolFormuKayit(UpdateKontrolFormuKayitDto updateKontrolFormuKayitDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateKontrolFormuKayitDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/KontrolFormuKayitlari", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("GorevlereGit", new { id = updateKontrolFormuKayitDto.kfk_kfid });
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Kayıt güncellenemedi. Hata: {responseContent}";
            }
            return View("SonGorev", updateKontrolFormuKayitDto);
        }

    }
}
