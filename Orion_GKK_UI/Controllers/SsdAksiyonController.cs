// SSD_AKSIYON Controller and DTOs
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdAksiyonDtos;
using Orion_GKK_UI.Dtos.SsdUrunDtos;
using Orion_GKK_UI.Dtos.SsdServisDtos;
using System.Net.Http;
using Orion_GKK_UI.Dtos.SsdBildirimDtos;

using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Orion_GKK_UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Orion_GKK_UI.Dtos.SsdPersonelDtos;
using Orion_GKK_UI.Dtos.SsdSecimDtos;

namespace Orion_GKK_UI.Controllers
{
    public class SsdAksiyonController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SsdAksiyonController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            // Aksiyon verilerini al
            var aksiyonResponse = await client.GetAsync("/api/SsdAksiyon");
            if (!aksiyonResponse.IsSuccessStatusCode)
            {
                return View(new List<AksiyonWithBildirimViewModel>());
            }

            var aksiyonJsonData = await aksiyonResponse.Content.ReadAsStringAsync();
            var aksiyonList = JsonConvert.DeserializeObject<List<GetSsdAksiyonDto>>(aksiyonJsonData);

            // Bildirim verilerini toplu al
            var bildirimResponse = await client.GetAsync("/api/SsdBildirim");
            var bildirimList = bildirimResponse.IsSuccessStatusCode
                ? JsonConvert.DeserializeObject<List<GetSsdBildirimDto>>(await bildirimResponse.Content.ReadAsStringAsync())
                : new List<GetSsdBildirimDto>();
            var bildirimDict = bildirimList.ToDictionary(b => b.bil_id, b => b);

            var viewModelList = new List<AksiyonWithBildirimViewModel>();

            foreach (var aksiyon in aksiyonList)
            {
                if (!bildirimDict.TryGetValue(aksiyon.bil_id, out var bildirim))
                    continue;

                string kargoIsim = aksiyon.urun_ad ?? "Yok";

                viewModelList.Add(new AksiyonWithBildirimViewModel
                {
                    Aksiyon = aksiyon,
                    BilId = bildirim.bil_id,
                    BilIsim = bildirim.bil_isim,
                    BilDurum = bildirim.bil_durum,
                    BilAksTarih = bildirim.bil_akstarih,
                    KargoIsim = kargoIsim,
                    aks_tarih = aksiyon.aks_tarih,
                    personel_ad = aksiyon.personel_ad,
                    aks_secim = aksiyon.aks_secim,
                    AksiyonServisAd = aksiyon.servis_ad
                });
            }

            return View(viewModelList);
        }




        //public async Task<IActionResult> Index()
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var responseMessage = await client.GetAsync("/api/SsdAksiyon");
        //    if (responseMessage.IsSuccessStatusCode)
        //    {
        //        var jsonData = await responseMessage.Content.ReadAsStringAsync();
        //        var values = JsonConvert.DeserializeObject<List<GetSsdAksiyonDto>>(jsonData);
        //        return View(values);
        //    }
        //    return View(new List<GetSsdAksiyonDto>());
        //}

        // SsdAksiyonController.cs


        // GET: Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateSsdAksiyonViewModel
            {
                Aksiyon = new CreateSsdAksiyonDto()
            };

            var client = _httpClientFactory.CreateClient();

            var servisResponse = await client.GetAsync("/api/SsdServis");
            if (servisResponse.IsSuccessStatusCode)
            {
                var servisJsonData = await servisResponse.Content.ReadAsStringAsync();
                var servisList = JsonConvert.DeserializeObject<List<GetSsdServisDto>>(servisJsonData);

                model.ServisListesi = servisList.Select(s => new SelectListItem
                {
                    Text = s.servis_adi,
                    //Value = s.servis_adi.ToString()
                    Value = s.servis_id.ToString()
                });
            }

            var urunResponse = await client.GetAsync("/api/SsdUrun");
            if (urunResponse.IsSuccessStatusCode)
            {
                var urunJsonData = await urunResponse.Content.ReadAsStringAsync();
                var urunList = JsonConvert.DeserializeObject<List<GetSsdUrunDto>>(urunJsonData);

                model.KargoListesi = urunList.Select(u => new SelectListItem
                {
                    Text = u.urun_ad,
                    Value = u.urun_id.ToString()
                });
            }

            var bildirimResponse = await client.GetAsync("/api/SsdBildirim");
            if (bildirimResponse.IsSuccessStatusCode)
            {
                var bildirimJsonData = await bildirimResponse.Content.ReadAsStringAsync();
                var bildirimList = JsonConvert.DeserializeObject<List<GetSsdBildirimDto>>(bildirimJsonData);

                model.BildirimListesi = bildirimList.Select(b => new SelectListItem
                {
                    Text = b.bil_isim,
                    Value = b.bil_id.ToString()
                });
            }

            var personelResponse = await client.GetAsync("/api/SsdPersonel");
            if (personelResponse.IsSuccessStatusCode)
            {
                var personelJsonData = await personelResponse.Content.ReadAsStringAsync();
                var personelList = JsonConvert.DeserializeObject<List<GetSsdPersonelDto>>(personelJsonData);

                model.PersonelListesi = personelList.Select(p => new SelectListItem
                {
                    Text = p.personel_ad,
                    Value = p.personel_id.ToString()
                });
            }

            var secimResponse = await client.GetAsync("/api/SsdSecim");
            if (secimResponse.IsSuccessStatusCode)
            {
                var secimJsonData = await secimResponse.Content.ReadAsStringAsync();
                var secimList = JsonConvert.DeserializeObject<List<GetSsdSecimDto>>(secimJsonData);

                // Seçim listesi
                model.SecimListesi = new List<SelectListItem>
{
    new SelectListItem { Text = "Servis", Value = "1" },
    new SelectListItem { Text = "Kargo", Value = "2" }
};

            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "Aksiyon")] CreateSsdAksiyonDto aksiyonDto)
        {
            // Koşullu doğrulama
            if (aksiyonDto.aks_secim == "1") // Servis seçildiğinde
            {
                if (aksiyonDto.aks_servis_id == null)
                {
                    ModelState.AddModelError("Aksiyon.aks_servis_id", "Servis alanı gereklidir.");
                }

                aksiyonDto.aks_urun_id = null;
                aksiyonDto.aks_adet = 1;
            }
            else if (aksiyonDto.aks_secim == "2") // Kargo seçildiğinde
            {
                if (aksiyonDto.aks_urun_id == null)
                {
                    ModelState.AddModelError("Aksiyon.aks_urun_id", "Kargo/Ürün alanı gereklidir.");
                }
                if (!aksiyonDto.aks_adet.HasValue)
                {
                    ModelState.AddModelError("Aksiyon.aks_adet", "Adet alanı gereklidir.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();

                    // bil_id'ye göre bil_isim'i çekip aks_durum'a set et
                    var bildirimResponse = await client.GetAsync($"/api/SsdBildirim/{aksiyonDto.bil_id}");
                    if (bildirimResponse.IsSuccessStatusCode)
                    {
                        var bildirimJson = await bildirimResponse.Content.ReadAsStringAsync();
                        var bildirim = JsonConvert.DeserializeObject<GetSsdBildirimDto>(bildirimJson);
                        aksiyonDto.aks_durum = bildirim?.bil_isim;
                    }

                    var content = new StringContent(JsonConvert.SerializeObject(aksiyonDto), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("/api/SsdAksiyon", content);

                    if (response.IsSuccessStatusCode)
                    {
                        // İnceleme ekranıyla aynı iş kuralı: bildirim "Aksiyonda" olur ve geçmişe log düşer.
                        // (Önceden bu sayfa yalnızca aksiyonu kaydediyor, bildirim "Yeni" listesinde kalıyordu.)
                        await BildirimiAksiyondaYap(client, aksiyonDto.bil_id);
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        ViewBag.ErrorMessage = $"Aksiyon eklenirken bir hata oluştu: {errorContent}";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Bir hata meydana geldi: {ex.Message}";
                }
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                ViewBag.ModelErrors = errors;
            }

            // Dropdown listelerini yeniden yükleyin
            var model = new CreateSsdAksiyonViewModel { Aksiyon = aksiyonDto };
            await LoadDropdownLists(model);

            return View(model);
        }





        private async Task LoadDropdownLists(CreateSsdAksiyonViewModel model)
        {
            var client = _httpClientFactory.CreateClient();

            // Servis listesi
            // Servis listesi
            var servisResponse = await client.GetAsync("/api/SsdServis");
            if (servisResponse.IsSuccessStatusCode)
            {
                var servisJsonData = await servisResponse.Content.ReadAsStringAsync();
                var servisList = JsonConvert.DeserializeObject<List<GetSsdServisDto>>(servisJsonData);

                model.ServisListesi = servisList.Select(s => new SelectListItem
                {
                    Text = s.servis_adi,
                    Value = s.servis_id.ToString()
                });
            }


            // Kargo listesi
            // Kargo listesi
            var urunResponse = await client.GetAsync("/api/SsdUrun");
            if (urunResponse.IsSuccessStatusCode)
            {
                var urunJsonData = await urunResponse.Content.ReadAsStringAsync();
                var urunList = JsonConvert.DeserializeObject<List<GetSsdUrunDto>>(urunJsonData);

                model.KargoListesi = urunList.Select(u => new SelectListItem
                {
                    Text = u.urun_ad,
                    //Value = u.urun_ad // Value olarak urun_ad kullanıyoruz
                    Value=u.urun_id.ToString()
                });
            }


            // Bildirim listesi
            var bildirimResponse = await client.GetAsync("/api/SsdBildirim");
            if (bildirimResponse.IsSuccessStatusCode)
            {
                var bildirimJsonData = await bildirimResponse.Content.ReadAsStringAsync();
                var bildirimList = JsonConvert.DeserializeObject<List<GetSsdBildirimDto>>(bildirimJsonData);

                model.BildirimListesi = bildirimList.Select(b => new SelectListItem
                {
                    Text = b.bil_isim,
                    Value = b.bil_id.ToString()
                });
            }

            // Personel listesi
            var personelResponse = await client.GetAsync("/api/SsdPersonel");
            if (personelResponse.IsSuccessStatusCode)
            {
                var personelJsonData = await personelResponse.Content.ReadAsStringAsync();
                var personelList = JsonConvert.DeserializeObject<List<GetSsdPersonelDto>>(personelJsonData);

                model.PersonelListesi = personelList.Select(p => new SelectListItem
                {
                    Text = p.personel_ad,
                    Value = p.personel_id.ToString()
                });
            }

            // Seçim listesi
            var secimResponse = await client.GetAsync("/api/SsdSecim");
            if (secimResponse.IsSuccessStatusCode)
            {
                var secimJsonData = await secimResponse.Content.ReadAsStringAsync();
                var secimList = JsonConvert.DeserializeObject<List<GetSsdSecimDto>>(secimJsonData);

                model.SecimListesi = secimList.Select(s => new SelectListItem
                {
                    Text = s.secim_ad,
                    Value = s.secim_ad
                });
            }
        }


        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/SsdAksiyon/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var updateSsdAksiyonDto = JsonConvert.DeserializeObject<UpdateSsdAksiyonDto>(jsonData);
                if (updateSsdAksiyonDto == null)
                {
                    ViewBag.ErrorMessage = "Aksiyon bulunamadı.";
                    return View();
                }
                return View(updateSsdAksiyonDto);
            }
            ViewBag.ErrorMessage = "API çağrısı başarısız oldu: " + responseMessage.ReasonPhrase;
            return View();
        }
        // SSD_AKSIYON API Controller

     
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSsdAksiyonDto updateSsdAksiyonDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(updateSsdAksiyonDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("/api/SsdAksiyon", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Aksiyon güncellenemedi. Hata: {responseContent}";
            }
            return View(updateSsdAksiyonDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"/api/SsdAksiyon/{id}");
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Aksiyon başarıyla silindi.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = $"Aksiyon silinemedi: {response.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Bir hata meydana geldi: {ex.Message}";
            }
            return RedirectToAction("Index");
        }

        /// <summary>Bildirimi "Aksiyonda" (4) yapar, ilk aksiyon tarihini korur ve durum geçişini loglar.</summary>
        private static async Task BildirimiAksiyondaYap(HttpClient client, int bilId)
        {
            try
            {
                var resp = await client.GetAsync($"/api/SsdBildirim/{bilId}");
                if (!resp.IsSuccessStatusCode) return;
                var bildirim = JsonConvert.DeserializeObject<UpdateSsdBildirimDto>(await resp.Content.ReadAsStringAsync());
                if (bildirim == null || bildirim.bil_durum == 5) return; // kapalı bildirim yeniden açılmaz

                int eskiDurum = bildirim.bil_durum;
                bildirim.bil_durum = 4;
                bildirim.bil_akstarih ??= DateTime.Now;
                var put = await client.PutAsync("/api/SsdBildirim",
                    new StringContent(JsonConvert.SerializeObject(bildirim), Encoding.UTF8, "application/json"));
                if (!put.IsSuccessStatusCode) return;

                var log = new { bil_id = bilId, log_eski_durum = (int?)eskiDurum, log_yeni_durum = 4,
                                log_aciklama = eskiDurum == 4 ? "Ek aksiyon alındı." : "Aksiyon alındı." };
                await client.PostAsync("/api/SsdBildirimLog",
                    new StringContent(JsonConvert.SerializeObject(log), Encoding.UTF8, "application/json"));
            }
            catch
            {
                // Durum/log güncellemesi ana akışı engellemez (İncele ekranındaki davranışla aynı)
            }
        }
    }
}
