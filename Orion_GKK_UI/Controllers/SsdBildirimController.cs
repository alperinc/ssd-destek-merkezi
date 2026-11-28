using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.SsdBildirimDtos;
using Orion_GKK_UI.Dtos.SsdAksiyonDtos;
using Orion_GKK_UI.Dtos.SsdDurumDtos;
using Orion_GKK_UI.Dtos.SsdMusteriDtos;
using Orion_GKK_UI.Dtos.SsdServisDtos;
using Orion_GKK_UI.Dtos.SsdTipDtos;
using Orion_GKK_UI.Dtos.SsdUrunDtos;
using Orion_GKK_UI.Dtos.SsdYapiTipDtos;
using Orion_GKK_UI.Dtos.SsdYonlendirenDtos;
using Orion_GKK_UI.Dtos.SsdTeshisDtos;
using Orion_GKK_UI.Dtos.SsdBildirimLogDtos;
using System.Net.Http;
using Orion_GKK_UI.ViewModels;
using ClosedXML.Excel;  // Excel için ClosedXML kütüphanesini kullanıyoruz
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Orion_GKK_UI.Dtos.SsdPersonelDtos;

//post hatası giderildi
namespace Orion_GKK_UI.Controllers
{
    public class SsdBildirimController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;


        public SsdBildirimController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index(int sayfa = 1, string? arama = null)
        {
            const int sayfaBoyutu = 50;
            var client = _httpClientFactory.CreateClient();
            var vm = new Orion_GKK_UI.ViewModels.SsdBildirimIndexViewModel
            {
                Sayfa = sayfa < 1 ? 1 : sayfa,
                SayfaBoyutu = sayfaBoyutu,
                Arama = arama
            };

            try
            {
                // Aktif kuyruklar (küçük) — tam yüklenir
                var yeniResp = await client.GetAsync("/api/SsdBildirim/durum/2");
                if (yeniResp.IsSuccessStatusCode)
                    vm.Yeni = JsonConvert.DeserializeObject<List<GetSsdBildirimDto>>(await yeniResp.Content.ReadAsStringAsync()) ?? new();

                var islemResp = await client.GetAsync("/api/SsdBildirim/durum/4");
                if (islemResp.IsSuccessStatusCode)
                    vm.Islemde = JsonConvert.DeserializeObject<List<GetSsdBildirimDto>>(await islemResp.Content.ReadAsStringAsync()) ?? new();

                // Çözülenler (büyüyen) — sayfalı + aramalı
                var url = $"/api/SsdBildirim/durum/5/sayfa?page={vm.Sayfa}&pageSize={sayfaBoyutu}";
                if (!string.IsNullOrWhiteSpace(arama))
                    url += "&arama=" + Uri.EscapeDataString(arama);
                var cozResp = await client.GetAsync(url);
                if (cozResp.IsSuccessStatusCode)
                {
                    var paged = JsonConvert.DeserializeObject<Orion_GKK_UI.ViewModels.PagedBildirimResult>(await cozResp.Content.ReadAsStringAsync());
                    if (paged != null)
                    {
                        vm.Cozulenler = paged.items;
                        vm.CozulenToplam = paged.total;
                    }
                }
            }
            catch
            {
                ViewBag.ErrorMessage = "Bildirimler yüklenirken bir hata oluştu.";
            }

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            // API endpoint URL'si: id parametresiyle çağrılıyor
            var response = await client.DeleteAsync($"/api/SsdBildirim/{id}");

            if (response.IsSuccessStatusCode)
            {
                // Silme işlemi başarılıysa listeyi yenilemek için Index'e yönlendiriyoruz.
                return RedirectToAction("Index");
            }
            else
            {
                // Hata durumunda kullanıcıya mesaj iletmek için TempData kullanabilirsiniz.
                TempData["ErrorMessage"] = "Silme işlemi sırasında hata oluştu.";
                return RedirectToAction("Index");
            }
        }
        public async Task<IActionResult> GetBildirimlerByMusteri(int musteriId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"/api/SsdBildirim/GetByMusteri/{musteriId}");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                return Content(jsonData, "application/json");
            }
            return Json(new List<object>());
        }

        // Müşteri listesini JSON olarak döndüren action
        public async Task<IActionResult> GetMusteriList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("/api/ssdMusteri");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var musteriData = JsonConvert.DeserializeObject<List<GetSsdMusteriDto>>(jsonData);

                var musteriList = musteriData.Select(m => new SelectListItem
                {
                    Value = m.mus_id.ToString(),
                    Text = m.mus_isim
                }).ToList();

                return Json(musteriList);
            }
            else
            {
                return Json(new List<SelectListItem>());
            }
        }

        // GET: SsdBildirim/Create
        [HttpGet]
        //public async Task<IActionResult> Create()
        //{
        //    await PopulateDropdownLists();
        //    return View();
        //}
        // GET: SsdBildirim/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownLists();

            // Son bil_isim değerini API'den alıyoruz
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync("/api/SsdBildirim/GetLastBilIsim");

            string lastBilIsim;
            if (response.IsSuccessStatusCode)
            {
                lastBilIsim = await response.Content.ReadAsStringAsync();
                lastBilIsim = lastBilIsim.Trim('"'); // Eğer çift tırnak içinde geliyorsa
            }
            else
            {
                // Hata durumunda varsayılan değer
                lastBilIsim = "SSD-2024-000";
            }

            // Yeni bil_isim değerini oluşturuyoruz
            string newBilIsim = GenerateNewBilIsim(lastBilIsim);

            // ViewBag ile değeri View'a gönderiyoruz
            ViewBag.LastBilIsim = lastBilIsim;
            ViewBag.NewBilIsim = newBilIsim;

            return View();
        }


        // Yeni bil_isim değerini oluşturmak için yardımcı metot
        private string GenerateNewBilIsim(string lastBilIsim)
        {
            string currentYear = DateTime.Now.Year.ToString();
            int newSequence = 1;

            if (!string.IsNullOrEmpty(lastBilIsim))
            {
                var parts = lastBilIsim.Split('-');
                if (parts.Length == 3 && parts[0] == "SSD" && parts[1] == currentYear)
                {
                    if (int.TryParse(parts[2], out int lastSequence))
                    {
                        newSequence = lastSequence + 1;
                    }
                }
            }

            return $"SSD-{currentYear}-{newSequence:D3}";
        }
        // GET: SsdBildirim/Update/5
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            // API'den mevcut bildirimi alıyoruz
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"/api/SsdBildirim/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.ErrorMessage = "Bildirim yüklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var bildirimDto = JsonConvert.DeserializeObject<UpdateSsdBildirimDto>(jsonData);

            // Dropdown listelerini dolduruyoruz
            await PopulateDropdownLists();

            return View(bildirimDto);
        }
        // POST: SsdBildirim/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateSsdBildirimDto updateSsdBildirimDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();
                    var jsonData = JsonConvert.SerializeObject(updateSsdBildirimDto);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                    var response = await client.PutAsync("/api/SsdBildirim", content);

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        ViewBag.ErrorMessage = $"Bildirim güncellenemedi. Hata: {responseContent}";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Bir hata oluştu: {ex.Message}";
                }
            }
            else
            {
                // Form doğrulama hataları varsa, bu hataları topluyoruz
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                var combinedErrors = string.Join("<br/>", errors);

                // Hata mesajlarını ViewBag'e ekliyoruz
                ViewBag.ErrorMessage = $"Form doğrulama hatası var. Lütfen gerekli alanları doğru doldurun.<br/>{combinedErrors}";
            }


            // Hata durumunda dropdown listelerini tekrar yükleyin
            await PopulateDropdownLists();

            return View(updateSsdBildirimDto);
        }
        // GET: SsdBildirim/Incele/5
        [HttpGet]
        public async Task<IActionResult> Incele(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // Bildirim verisini alıyoruz
            var bildirimResponse = await client.GetAsync($"/api/SsdBildirim/{id}");
            if (!bildirimResponse.IsSuccessStatusCode)
            {
                ViewBag.ErrorMessage = "Bildirim yüklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }

            var bildirimJsonData = await bildirimResponse.Content.ReadAsStringAsync();
            var bildirimDto = JsonConvert.DeserializeObject<GetSsdBildirimDto>(bildirimJsonData);

            // Aksiyonları doldur
            var aksiyonResponse = await client.GetAsync($"/api/SsdAksiyon/GetByBilId/{bildirimDto.bil_id}");
            List<UpdateSsdAksiyonDto> aksiyonList = new List<UpdateSsdAksiyonDto>();

            if (aksiyonResponse.IsSuccessStatusCode)
            {
                var aksiyonJsonData = await aksiyonResponse.Content.ReadAsStringAsync();
                aksiyonList = JsonConvert.DeserializeObject<List<UpdateSsdAksiyonDto>>(aksiyonJsonData);
            }

            // Dropdown listelerini yükleyelim
            await LoadDropdownLists();

            // Yeni bir CreateSsdAksiyonDto oluşturuyoruz
            var yeniAksiyonDto = new CreateSsdAksiyonDto
            {
                bil_id = bildirimDto.bil_id,
                aks_durum = bildirimDto.bil_isim,
                aks_secim = "",
            };

            // ViewModel oluşturma ve View'a gönderme
            var viewModel = new InceleSsdBildirimViewModel
            {
                Bildirim = bildirimDto,
                Aksiyon = yeniAksiyonDto,
                AksiyonList = aksiyonList
            };

            return View(viewModel);
        }


        private async Task LoadDropdownLists()
        {
            var client = _httpClientFactory.CreateClient();

            // Servis listesi
            var servisResponse = await client.GetAsync("/api/SsdServis");
            if (servisResponse.IsSuccessStatusCode)
            {
                var servisJsonData = await servisResponse.Content.ReadAsStringAsync();
                var servisList = JsonConvert.DeserializeObject<List<GetSsdServisDto>>(servisJsonData);

                ViewBag.ServisList = servisList.Select(s => new SelectListItem
                {
                    Text = s.servis_adi,
                    Value = s.servis_id.ToString()
                }).ToList();
            }
            else
            {
                ViewBag.ServisList = null;
            }

            // Ürün (Kargo) listesi
            var urunResponse = await client.GetAsync("/api/SsdUrun");
            if (urunResponse.IsSuccessStatusCode)
            {
                var urunJsonData = await urunResponse.Content.ReadAsStringAsync();
                var urunList = JsonConvert.DeserializeObject<List<GetSsdUrunDto>>(urunJsonData);

                ViewBag.UrunList = urunList.Select(u => new SelectListItem
                {
                    Text = u.urun_ad,
                    Value = u.urun_id.ToString()
                }).ToList();
            }
            else
            {
                ViewBag.UrunList = null;
            }

            // Personel (İlgili Kişi) listesi
            var personelResponse = await client.GetAsync("/api/SsdPersonel");
            if (personelResponse.IsSuccessStatusCode)
            {
                var personelJsonData = await personelResponse.Content.ReadAsStringAsync();
                var personelList = JsonConvert.DeserializeObject<List<GetSsdPersonelDto>>(personelJsonData);

                ViewBag.PersonelListesi = personelList.Select(p => new SelectListItem
                {
                    Text = p.personel_ad,
                    Value = p.personel_id.ToString()
                }).ToList();
            }
            else
            {
                ViewBag.PersonelListesi = null;
            }

            // Seçim listesi
            ViewBag.SecimListesi = new List<SelectListItem>
    {
        new SelectListItem { Text = "Servis", Value = "1" },
        new SelectListItem { Text = "Kargo", Value = "2" }
    };
        }
        // POST: SsdBildirim/Incele/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Incele(int id, [Bind(Prefix = "Aksiyon")] CreateSsdAksiyonDto aksiyonDto)
        {
            var client = _httpClientFactory.CreateClient();

            if (ModelState.IsValid)
            {
                try
                {
                    // Aksiyon verisini API'ye gönder
                    var aksiyonJsonData = JsonConvert.SerializeObject(aksiyonDto);
                    var aksiyonContent = new StringContent(aksiyonJsonData, Encoding.UTF8, "application/json");
                    var aksiyonResponse = await client.PostAsync("/api/SsdAksiyon", aksiyonContent);

                    if (aksiyonResponse.IsSuccessStatusCode)
                    {
                        // Bildirimin durumunu güncelle
                        var bildirimResponse = await client.GetAsync($"/api/SsdBildirim/{id}");
                        if (bildirimResponse.IsSuccessStatusCode)
                        {
                            var bildirimJsonData = await bildirimResponse.Content.ReadAsStringAsync();
                            var bildirimDto = JsonConvert.DeserializeObject<UpdateSsdBildirimDto>(bildirimJsonData);

                            // 'bil_durum' ve 'bil_akstarih' alanlarını güncelle.
                            // İlk aksiyon tarihi korunur; ikinci aksiyon onu ezmez.
                            int eskiDurum = bildirimDto.bil_durum;
                            bildirimDto.bil_durum = 4;
                            bildirimDto.bil_akstarih ??= DateTime.Now;

                            // Güncellenmiş bildirimi API'ye gönder
                            var bildirimJsonToUpdate = JsonConvert.SerializeObject(bildirimDto);
                            var bildirimContent = new StringContent(bildirimJsonToUpdate, Encoding.UTF8, "application/json");
                            var bildirimUpdateResponse = await client.PutAsync("/api/SsdBildirim", bildirimContent);

                            if (bildirimUpdateResponse.IsSuccessStatusCode)
                            {
                                // Log: gerçek önceki durum → 4 (önceden her seferinde 2 → 4 yazılıyordu)
                                await PostBildirimLog(bildirimDto.bil_id, eskiDurum, 4,
                                    eskiDurum == 4 ? "Ek aksiyon alındı." : "Aksiyon alındı.");
                                return RedirectToAction("Index");
                            }
                            else
                            {
                                var responseContent = await bildirimUpdateResponse.Content.ReadAsStringAsync();
                                ViewBag.ErrorMessage = $"Bildirim güncellenemedi. Hata: {responseContent}";
                            }
                        }
                        else
                        {
                            var responseContent = await bildirimResponse.Content.ReadAsStringAsync();
                            ViewBag.ErrorMessage = $"Bildirim verisi alınamadı. Hata: {responseContent}";
                        }
                    }
                    else
                    {
                        var responseContent = await aksiyonResponse.Content.ReadAsStringAsync();
                        ViewBag.ErrorMessage = $"Aksiyon eklenemedi. Hata: {responseContent}";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Bir hata oluştu: {ex.Message}";
                    Console.WriteLine("İstisna: " + ex.Message);
                }
            }
            else
            {
                // ModelState geçersizse, hataları göster
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                ViewBag.ModelErrors = errors;
            }

            // Hata durumunda dropdown listelerini tekrar yükleyin
            await LoadDropdownLists();

            // ViewModel'i yeniden oluşturup View'a gönderin
            var bildirimResponseRetry = await client.GetAsync($"/api/SsdBildirim/{id}");
            if (bildirimResponseRetry.IsSuccessStatusCode)
            {
                var bildirimJsonData = await bildirimResponseRetry.Content.ReadAsStringAsync();
                var bildirimDto = JsonConvert.DeserializeObject<GetSsdBildirimDto>(bildirimJsonData);

                var viewModel = new InceleSsdBildirimViewModel
                {
                    Bildirim = bildirimDto,
                    Aksiyon = aksiyonDto
                };

                return View(viewModel);
            }
            else
            {
                ViewBag.ErrorMessage = "Bildirim verisi alınamadı.";
                return RedirectToAction("Index");
            }
        }



        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // Bildirim verisini alıyoruz
            var bildirimResponse = await client.GetAsync($"/api/SsdBildirim/{id}");
            if (!bildirimResponse.IsSuccessStatusCode)
            {
                ViewBag.ErrorMessage = "Bildirim yüklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }

            var bildirimJsonData = await bildirimResponse.Content.ReadAsStringAsync();
            var bildirimDto = JsonConvert.DeserializeObject<GetSsdBildirimDto>(bildirimJsonData);

            // İlgili aksiyonları alıyoruz (aks_durum = bil_isim)
            var aksiyonResponse = await client.GetAsync($"/api/SsdAksiyon/GetByBilIsim?bil_isim={bildirimDto.bil_isim}");
            List<AksiyonViewModel> aksiyonList = new List<AksiyonViewModel>();

            if (aksiyonResponse.IsSuccessStatusCode)
            {
                var aksiyonJsonData = await aksiyonResponse.Content.ReadAsStringAsync();
                var aksiyonDtos = JsonConvert.DeserializeObject<List<GetSsdAksiyonDto>>(aksiyonJsonData);

                foreach (var aksiyonDto in aksiyonDtos)
                {
                    aksiyonList.Add(new AksiyonViewModel
                    {
                        aks_id = aksiyonDto.aks_id,
                        servis_ad = aksiyonDto.servis_ad,
                        urun_ad = aksiyonDto.urun_ad,
                        aks_adet = aksiyonDto.aks_adet,
                        aks_bilgi = aksiyonDto.aks_bilgi,
                        aks_durum = aksiyonDto.aks_durum,
                        aks_tarih = aksiyonDto.aks_tarih ?? aksiyonDto.bil_akstarih, // her aksiyonun kendi tarihi
                        personel_ad = aksiyonDto.personel_ad,
                        aks_secim = aksiyonDto.aks_secim
                    });
                }
            }

            // Teşhis yalnızca kapamada girilir. Açık bildirimde bil_teshis_id boştur; önceden istek
            // "/api/SsdTeshis/" adresine gidip liste döndürüyor ve sayfa 500 hatası veriyordu.
            GetSsdTeshisDto teshisDto = null;
            var teshisResponse = bildirimDto.bil_teshis_id.HasValue
                ? await client.GetAsync($"/api/SsdTeshis/{bildirimDto.bil_teshis_id.Value}")
                : null;

            if (teshisResponse == null)
            {
                teshisDto = new GetSsdTeshisDto { teshis_id = 0, teshis_ad = "Henüz teşhis girilmedi (bildirim kapatılınca girilir)" };
            }
            else if (teshisResponse.IsSuccessStatusCode)
            {
                var teshisJsonData = await teshisResponse.Content.ReadAsStringAsync();
                teshisDto = JsonConvert.DeserializeObject<GetSsdTeshisDto>(teshisJsonData);
            }
            else
            {
                teshisDto = new GetSsdTeshisDto
                {
                    teshis_id = 0,
                    teshis_ad = "Teşhis bilgisi alınamadı"
                };
            }

            // Log verilerini çek
            List<GetSsdBildirimLogDto> logList = new List<GetSsdBildirimLogDto>();
            var logResponse = await client.GetAsync($"/api/SsdBildirimLog/{bildirimDto.bil_id}");
            if (logResponse.IsSuccessStatusCode)
            {
                var logJson = await logResponse.Content.ReadAsStringAsync();
                logList = JsonConvert.DeserializeObject<List<GetSsdBildirimLogDto>>(logJson) ?? new();
            }

            // ViewModel oluşturma ve View'a gönderme
            var viewModel = new DetaySsdBildirimViewModel
            {
                Bildirim = bildirimDto,
                AksiyonList = aksiyonList,
                Teshis = teshisDto,
                LogList = logList
            };

            return View(viewModel);
        }









        [HttpGet]
        public async Task<IActionResult> Kapama(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // SSD_BILDIRIM verisini al
            var bildirimResponse = await client.GetAsync($"/api/SsdBildirim/{id}");
            if (!bildirimResponse.IsSuccessStatusCode)
            {
                ViewBag.ErrorMessage = "Bildirim yüklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }

            var bildirimJsonData = await bildirimResponse.Content.ReadAsStringAsync();
            var bildirimDto = JsonConvert.DeserializeObject<GetSsdBildirimDto>(bildirimJsonData);

            // Teşhis listesini doldur
            var teshisResponse = await client.GetAsync("/api/SsdTeshis");
            if (teshisResponse.IsSuccessStatusCode)
            {
                var teshisList = JsonConvert.DeserializeObject<List<GetSsdTeshisDto>>(await teshisResponse.Content.ReadAsStringAsync());
                ViewBag.TeshisList = teshisList.Select(t => new SelectListItem
                {
                    Value = t.teshis_id.ToString(),
                    Text = t.teshis_ad
                }).ToList();
            }
            else
            {
                ViewBag.TeshisList = null;
            }

            // Aksiyonları doldur
            var aksiyonResponse = await client.GetAsync($"/api/SsdAksiyon/GetByBilId/{bildirimDto.bil_id}");
            List<UpdateSsdAksiyonDto> aksiyonList = new List<UpdateSsdAksiyonDto>();

            if (aksiyonResponse.IsSuccessStatusCode)
            {
                var aksiyonJsonData = await aksiyonResponse.Content.ReadAsStringAsync();
                aksiyonList = JsonConvert.DeserializeObject<List<UpdateSsdAksiyonDto>>(aksiyonJsonData);
            }

            // ViewModel oluştur ve View'a gönder
            var viewModel = new KapamaSsdBildirimViewModel
            {
                Bildirim = bildirimDto,
                AksiyonList = aksiyonList
            };

            return View(viewModel);
        }








        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kapama(int id, string bil_kapamanotu, int teshis_id)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();

                    // SSD_BILDIRIM verisini al
                    var bildirimResponse = await client.GetAsync($"/api/SsdBildirim/{id}");
                    if (bildirimResponse.IsSuccessStatusCode)
                    {
                        var bildirimJsonData = await bildirimResponse.Content.ReadAsStringAsync();
                        var bildirimDto = JsonConvert.DeserializeObject<UpdateSsdBildirimDto>(bildirimJsonData);

                        // Alanları güncelle
                        int eskiDurum = bildirimDto.bil_durum;
                        bildirimDto.bil_durum = 5;
                        bildirimDto.bildirim_kaptarih = DateTime.Now;
                        bildirimDto.bil_kapamanotu = bil_kapamanotu;
                        bildirimDto.bil_teshis_id = teshis_id;

                        // Güncellenmiş bildirimi API'ye gönder
                        var bildirimJsonToUpdate = JsonConvert.SerializeObject(bildirimDto);
                        var bildirimContent = new StringContent(bildirimJsonToUpdate, Encoding.UTF8, "application/json");
                        var bildirimUpdateResponse = await client.PutAsync("/api/SsdBildirim", bildirimContent);

                        if (bildirimUpdateResponse.IsSuccessStatusCode)
                        {
                            // Log: eskiDurum → 5
                            await PostBildirimLog(bildirimDto.bil_id, eskiDurum, 5, "Bildirim kapatıldı.");
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            var responseContent = await bildirimUpdateResponse.Content.ReadAsStringAsync();
                            ViewBag.ErrorMessage = $"Bildirim güncellenemedi. Hata: {responseContent}";
                        }
                    }
                    else
                    {
                        var responseContent = await bildirimResponse.Content.ReadAsStringAsync();
                        ViewBag.ErrorMessage = $"Bildirim verisi alınamadı. Hata: {responseContent}";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Bir hata oluştu: {ex.Message}";
                }
            }

            return await Kapama(id);
        }





        [HttpPost]
        public async Task<IActionResult> Create(CreateSsdBildirimDto createSsdBildirimDto)
        {
            if (ModelState.IsValid)
            {
                // API'den son kullanılan bil_isim değerini al
                var client = _httpClientFactory.CreateClient();
                var responseLastBilIsim = await client.GetAsync("/api/SsdBildirim/GetLastBilIsim");

                string lastBilIsim;
                if (responseLastBilIsim.IsSuccessStatusCode)
                {
                    lastBilIsim = await responseLastBilIsim.Content.ReadAsStringAsync();
                    lastBilIsim = lastBilIsim.Trim('"'); // Gelen veriyi düzenle
                }
                else
                {
                    lastBilIsim = "SSD-2024-000"; // API başarısızsa varsayılan bir değer kullan
                }

                // Yeni bir bil_isim değeri oluştur
                string newBilIsim = GenerateNewBilIsim(lastBilIsim);
                createSsdBildirimDto.bil_isim = newBilIsim;

                // API'ye veri gönder
                var jsonData = JsonConvert.SerializeObject(createSsdBildirimDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("/api/SsdBildirim", content);

                if (response.IsSuccessStatusCode)
                {
                    // Log: yeni bildirim oluşturuldu (NULL → 2)
                    var newBildirimResponse = await client.GetAsync(
                        $"/api/SsdBildirim/GetByBilIsim?bil_isim={Uri.EscapeDataString(newBilIsim)}");
                    if (newBildirimResponse.IsSuccessStatusCode)
                    {
                        var newBildirimJson = await newBildirimResponse.Content.ReadAsStringAsync();
                        var newBildirim = JsonConvert.DeserializeObject<GetSsdBildirimDto>(newBildirimJson);
                        if (newBildirim != null)
                            await PostBildirimLog(newBildirim.bil_id, null, 2, "Bildirim oluşturuldu.");
                    }
                    return RedirectToAction("Index");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Bildirim eklenemedi. Hata: {responseContent}";
            }
            else
            {
                // ModelState hatalarını kontrol et
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                ViewBag.ErrorMessage = string.Join(" ", errors);
            }

            await PopulateDropdownLists();
            return View(createSsdBildirimDto);
        }



        [HttpGet]
        public async Task<IActionResult> Dashboard(int? year)
        {
            var client = _httpClientFactory.CreateClient();

            int selectedYear = year ?? DateTime.Now.Year;
            bool tumYillar = selectedYear == 0;

            // Tüm bildirimleri çek
            var bilResponse = await client.GetAsync("/api/SsdBildirim");
            List<GetSsdBildirimDto> allBildirimler = new();
            if (bilResponse.IsSuccessStatusCode)
            {
                var json = await bilResponse.Content.ReadAsStringAsync();
                allBildirimler = JsonConvert.DeserializeObject<List<GetSsdBildirimDto>>(json) ?? new();
            }

            // Yıla göre filtrele (bil_isim = "SSD-2026-001" gibi)
            var filtered = tumYillar
                ? allBildirimler
                : allBildirimler
                    .Where(b => b.bil_isim != null && b.bil_isim.StartsWith($"SSD-{selectedYear}-"))
                    .ToList();

            // Tüm aksiyonları çek → bil_id ile filtrele
            var aksResponse = await client.GetAsync("/api/SsdAksiyon");
            List<GetSsdAksiyonDto> filteredAksiyonlar = new();
            if (aksResponse.IsSuccessStatusCode)
            {
                var json = await aksResponse.Content.ReadAsStringAsync();
                var allAksiyonlar = JsonConvert.DeserializeObject<List<GetSsdAksiyonDto>>(json) ?? new();
                var filteredBilIds = filtered.Select(b => b.bil_id).ToHashSet();
                filteredAksiyonlar = allAksiyonlar.Where(a => filteredBilIds.Contains(a.bil_id)).ToList();
            }

            // Son logları çek
            var logResponse = await client.GetAsync("/api/SsdBildirimLog");
            List<GetSsdBildirimLogDto> allLogs = new();
            if (logResponse.IsSuccessStatusCode)
            {
                var json = await logResponse.Content.ReadAsStringAsync();
                allLogs = JsonConvert.DeserializeObject<List<GetSsdBildirimLogDto>>(json) ?? new();
            }

            // Durum dağılımı — "Açık" yerine "Yeni Bildirim" etiketi
            var durumMap = new Dictionary<int, string>
            {
                [2] = "Yeni Bildirim", [3] = "İnceleniyor", [4] = "Aksiyonda",
                [5] = "Kapatıldı", [6] = "İade Sürecinde"
            };
            var durumGruplari = filtered
                .GroupBy(b => b.bil_durum)
                .Where(g => durumMap.ContainsKey(g.Key))
                .OrderBy(g => g.Key)
                .ToList();

            // Top 5 ürün (bildirim bazlı)
            var topUrunler = filtered
                .Where(b => !string.IsNullOrEmpty(b.urun_ad))
                .GroupBy(b => b.urun_ad)
                .Select(g => new { Ad = g.Key, Adet = g.Count() })
                .OrderByDescending(x => x.Adet)
                .Take(5)
                .ToList();

            // Sebep dağılımı (top 7)
            var sebepDagilimi = filtered
                .Where(b => !string.IsNullOrEmpty(b.sebep_ad))
                .GroupBy(b => b.sebep_ad)
                .Select(g => new { Ad = g.Key, Adet = g.Count() })
                .OrderByDescending(x => x.Adet)
                .Take(7)
                .ToList();

            // Aksiyon KPI hesaplamaları
            var kargoAksiyonlar  = filteredAksiyonlar.Where(a => a.aks_secim == "2").ToList();
            var servisAksiyonlar = filteredAksiyonlar.Where(a => a.aks_secim == "1").ToList();

            var enCokKargoUrun = kargoAksiyonlar
                .Where(a => !string.IsNullOrEmpty(a.urun_ad))
                .GroupBy(a => new { a.urun_ad, a.urun_kod })
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key.urun_kod != null
                    ? $"{g.Key.urun_ad} - {g.Key.urun_kod}"
                    : g.Key.urun_ad)
                .FirstOrDefault() ?? "—";

            var enCokServis = servisAksiyonlar
                .Where(a => !string.IsNullOrEmpty(a.servis_ad))
                .GroupBy(a => a.servis_ad)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "—";

            // Aylık ortalama bildirim
            double aylikOrt;
            if (filtered.Count == 0)
            {
                aylikOrt = 0;
            }
            else if (tumYillar)
            {
                int aktifAy = filtered
                    .Select(b => new { b.bil_tarih.Year, b.bil_tarih.Month })
                    .Distinct().Count();
                aylikOrt = filtered.Count / (double)Math.Max(1, aktifAy);
            }
            else
            {
                aylikOrt = filtered.Count / 12.0;
            }

            var vm = new DashboardViewModel
            {
                SelectedYear    = selectedYear,
                TumYillar       = tumYillar,
                ToplamBildirim  = filtered.Count,
                AcikBildirim    = filtered.Count(b => b.bil_durum == 2),
                AksiyondaBildirim = filtered.Count(b => b.bil_durum == 4),
                KapatildiBildirim = filtered.Count(b => b.bil_durum == 5),
                AylikOrtBildirim  = aylikOrt,

                ToplamServis    = servisAksiyonlar.Count,
                ToplamKargo     = kargoAksiyonlar.Count,
                EnCokKargoUrun  = enCokKargoUrun,
                EnCokServis     = enCokServis,
                EnSikSebep      = sebepDagilimi.FirstOrDefault()?.Ad ?? "—",

                AylikAdet = Enumerable.Range(1, 12)
                    .Select(m => filtered.Count(b => b.bil_tarih.Month == m))
                    .ToArray(),

                DurumLabels = durumGruplari.Select(g => durumMap[g.Key]).ToList(),
                DurumData   = durumGruplari.Select(g => g.Count()).ToList(),

                UrunLabels  = topUrunler.Select(x => x.Ad).ToList(),
                UrunData    = topUrunler.Select(x => x.Adet).ToList(),

                SebepLabels = sebepDagilimi.Select(x => x.Ad).ToList(),
                SebepData   = sebepDagilimi.Select(x => x.Adet).ToList(),

                SonBildirimler = filtered.OrderByDescending(b => b.bil_tarih).Take(8).ToList(),
                SonLoglar      = allLogs.OrderByDescending(l => l.log_tarih).Take(8).ToList()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Rapor(DateTime? startDate, DateTime? endDate)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("/api/SsdBildirim/GetAllRapor");
            List<GetSsdBildirimRaporDto> reportList = new List<GetSsdBildirimRaporDto>();

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                reportList = JsonConvert.DeserializeObject<List<GetSsdBildirimRaporDto>>(jsonData);
            }
            else
            {
                ViewBag.ErrorMessage = "Rapor verileri alınamadı.";
            }

            // Tarih filtreleri
            if (startDate.HasValue)
                reportList = reportList.Where(r => r.bildirim_tarihi.Date >= startDate.Value.Date).ToList();

            if (endDate.HasValue)
                reportList = reportList.Where(r => r.bildirim_tarihi.Date <= endDate.Value.Date).ToList();

            // ViewBag’lere tekrar yazarak filtre input’larında değerin korunmasını sağlıyoruz
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View("Rapor", reportList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Raporla(DateTime? startDate, DateTime? endDate, string selectedCols)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("/api/SsdBildirim/GetAllRapor");
            List<GetSsdBildirimRaporDto> reportList = new List<GetSsdBildirimRaporDto>();

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                reportList = JsonConvert.DeserializeObject<List<GetSsdBildirimRaporDto>>(jsonData);
            }

            // Tarih filtreleri
            if (startDate.HasValue)
                reportList = reportList.Where(r => r.bildirim_tarihi.Date >= startDate.Value.Date).ToList();

            if (endDate.HasValue)
                reportList = reportList.Where(r => r.bildirim_tarihi.Date <= endDate.Value.Date).ToList();

            // selectedCols = "1,2,4,23" vb. (virgülle ayrılmış indeksler)
            var selectedIndices = new List<int>();
            if (!string.IsNullOrEmpty(selectedCols))
            {
                selectedIndices = selectedCols
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.Parse(s))
                    .ToList();
            }

            // Kolonların sırayla tanımlanması (tamamen Rapor.cshtml’deki index sıralamasıyla örtüşmeli)
            var allColumns = new List<(int index, string header, Func<GetSsdBildirimRaporDto, string> getValue)>
            {
                (0 , "Bildirim ID"       , x => x.bildirim_id.ToString()),
                (1 , "Bildirim Adı"      , x => x.bildirim_adi),
                (2 , "Bildirim Tarihi"   , x => x.bildirim_tarihi.ToString("dd.MM.yyyy")),
                (3 , "Aşama"             , x => x.asama),
                (4 , "Ürün Adı"          , x => x.urun_adi),
                (5 , "Ürün Adı TR"       , x => x.urun_adi_tr),
                (6 , "Sebep"             , x => x.sebep),
                (7 , "Sebep TR"          , x => x.sebep_tr),
                (8 , "Müşteri Bildirimi" , x => x.musteri_bildirimi),
                (9 , "Müşteri"           , x => x.musteri),
                (10, "Aksiyon Planı"     , x => x.aksiyon_plani),
                (11, "Ürün Adet"         , x => x.urun_adet.ToString()),
                (12, "Bölge"             , x => x.bolge),
                (13, "SSD Açıklaması"    , x => x.ssd_aciklamasi),
                (14, "Aksiyon Tarihi"    , x => x.aksiyon_tarihi),
                (15, "Servis"            , x => x.servis),
                (16, "Kargo"             , x => x.kargo),
                (17, "Adet"              , x => x.adet.ToString()),
                (18, "Yapı Tipi"         , x => x.yapi_tipi),
                (19, "Yapı Tipi TR"      , x => x.yapi_tipi_tr),
                (20, "Kayıt İlgilisi"    , x => x.kayit_ilgilisi),
                (21, "Garanti"           , x => x.garanti),
                (22, "Kapama Notu"       , x => x.kapama_notu),
                (23, "Kapama Tarihi"     , x => x.kapama_tarihi?.ToString("dd.MM.yyyy") ?? ""),
                (24, "Teşhis"            , x => x.teshis),
                (25, "Teşhis TR"         , x => x.teshis_tr),
                (26, "İlk Aksiyon Tarihi", x => x.uretim_tarihi?.ToString("dd.MM.yyyy") ?? "")
            };

            // Sadece seçili kolonlar (selectedIndices) gelsin, index sırasına göre de sıralıyoruz
            var finalColumns = allColumns
                .Where(col => selectedIndices.Contains(col.index))
                .OrderBy(col => col.index)
                .ToList();

            // ClosedXML ile Excel dosyası oluştur
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Rapor");

                // Başlıklar
                for (int i = 0; i < finalColumns.Count; i++)
                {
                    worksheet.Cell(1, i + 1).Value = finalColumns[i].header;
                }

                int row = 2;
                foreach (var item in reportList)
                {
                    for (int c = 0; c < finalColumns.Count; c++)
                    {
                        worksheet.Cell(row, c + 1).Value = finalColumns[c].getValue(item) ?? "";
                    }
                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content,
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "Rapor.xlsx");
                }
            }
        }









        // SsdBildirimController.cs

        private async Task<List<GetSsdYapiTipDto>> GetYapiTipList()
        {
            var client = _httpClientFactory.CreateClient();
            var yapitipResponse = await client.GetAsync("/api/SsdYapiTip");

            if (yapitipResponse.IsSuccessStatusCode)
            {
                var yapitipList = JsonConvert.DeserializeObject<List<GetSsdYapiTipDto>>(await yapitipResponse.Content.ReadAsStringAsync());
                ViewBag.YapiTipList = yapitipList.Select(y => new SelectListItem
                {
                    Value = y.yapi_id.ToString(),
                    Text = y.yapi_ad
                }).ToList();
                return yapitipList;
            }

            ViewBag.YapiTipList = null;
            return new List<GetSsdYapiTipDto>();
        }


        // Dropdown listelerini doldurmak için yardımcı metot
        private async Task PopulateDropdownLists()
        {
            var client = _httpClientFactory.CreateClient();

            // API çağrıları
            var sebepResponse = await client.GetAsync("/api/SsdTip");
            var urunResponse = await client.GetAsync("/api/SsdUrun");
            var musteriResponse = await client.GetAsync("/api/SsdMusteri");
            var durumResponse = await client.GetAsync("/api/SsdDurum");
            var yapitipResponse = await client.GetAsync("/api/SsdYapiTip");
            var aksiyonResponse = await client.GetAsync("/api/SsdAksiyon");
            var yonlendirenResponse = await client.GetAsync("/api/SsdYonlendiren");

            // Başarılı API çağrıları kontrolü
            if (sebepResponse.IsSuccessStatusCode && urunResponse.IsSuccessStatusCode && musteriResponse.IsSuccessStatusCode &&
                durumResponse.IsSuccessStatusCode && yapitipResponse.IsSuccessStatusCode && aksiyonResponse.IsSuccessStatusCode)
            {
                // Verileri DTO'lara deserialize etme
                var sebepList = JsonConvert.DeserializeObject<List<GetSsdTipDto>>(await sebepResponse.Content.ReadAsStringAsync());
                var urunList = JsonConvert.DeserializeObject<List<GetSsdUrunDto>>(await urunResponse.Content.ReadAsStringAsync());
                var musteriList = JsonConvert.DeserializeObject<List<GetSsdMusteriDto>>(await musteriResponse.Content.ReadAsStringAsync());
                var durumList = JsonConvert.DeserializeObject<List<GetSsdDurumDto>>(await durumResponse.Content.ReadAsStringAsync());
                var yapitipList = JsonConvert.DeserializeObject<List<GetSsdYapiTipDto>>(await yapitipResponse.Content.ReadAsStringAsync());
                var aksiyonList = JsonConvert.DeserializeObject<List<GetSsdAksiyonDto>>(await aksiyonResponse.Content.ReadAsStringAsync());
                //var yonlendirenList = JsonConvert.DeserializeObject<List<GetSsdYonlendirenDto>>(await yonlendirenResponse.Content.ReadAsStringAsync());

                // DTO listelerini SelectListItem listelerine dönüştürme ve ViewBag'e atama
                ViewBag.SebepList = sebepList.Select(s => new SelectListItem
                {
                    Value = s.tip_id.ToString(),
                    Text = s.tip_ad
                }).ToList();

                ViewBag.UrunList = urunList.Select(u => new SelectListItem
                {
                    Value = u.urun_id.ToString(),
                    Text = u.urun_ad
                }).ToList();

                ViewBag.MusteriList = musteriList.Select(m => new SelectListItem
                {
                    Value = m.mus_id.ToString(),
                    Text = m.mus_isim
                }).ToList();

                ViewBag.DurumList = durumList.Select(d => new SelectListItem
                {
                    Value = d.durum_id.ToString(),
                    Text = d.durum_ad
                }).ToList();


                ViewBag.YapiTipList = yapitipList.Select(y => new SelectListItem
                {
                    Value = y.yapi_id.ToString(), // ID değerinin doğru atandığını kontrol edin.
                    Text = y.yapi_ad
                }).ToList();


                ViewBag.AksiyonList = aksiyonList.Select(a => new SelectListItem
                {
                    Value = a.aks_id.ToString(),
                    Text = a.aks_durum // Gösterilecek alanı belirleyin
                }).ToList();

                // Yönlendiren (kayıt ilgilisi) listesi. Önceden formlar bu alanı gizli olarak 5'e sabitliyordu.
                if (yonlendirenResponse.IsSuccessStatusCode)
                {
                    var yonlendirenList = JsonConvert.DeserializeObject<List<GetSsdYonlendirenDto>>(
                        await yonlendirenResponse.Content.ReadAsStringAsync()) ?? new();
                    ViewBag.YonlendirenList = yonlendirenList.Select(y => new SelectListItem
                    {
                        Value = y.yon_id.ToString(),
                        Text = y.yon_cari
                    }).ToList();
                }
            }
            else
            {
                // Hata durumunda
                ViewBag.ErrorMessage = "Dropdown verileri yüklenirken bir hata oluştu.";
            }
        }

        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Log()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("/api/SsdBildirimLog");
            var logList = new List<GetSsdBildirimLogDto>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                logList = JsonConvert.DeserializeObject<List<GetSsdBildirimLogDto>>(json) ?? new();
            }

            return View(logList);
        }

        // Bildirim log yardımcı metodu
        private async Task PostBildirimLog(int bil_id, int? eskiDurum, int yeniDurum, string? aciklama = null)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var logDto = new CreateSsdBildirimLogDto
                {
                    bil_id = bil_id,
                    log_eski_durum = eskiDurum,
                    log_yeni_durum = yeniDurum,
                    log_aciklama = aciklama
                };
                var content = new StringContent(
                    JsonConvert.SerializeObject(logDto),
                    Encoding.UTF8,
                    "application/json");
                await client.PostAsync("/api/SsdBildirimLog", content);
            }
            catch
            {
                // Log hatası ana akışı engellemez
            }
        }

        // Diğer action'larınızı buraya ekleyebilirsiniz...
    }
}
