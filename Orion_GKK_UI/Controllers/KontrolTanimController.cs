using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.KontrolTanimDtos;
using Orion_GKK_UI.Dtos.StokDtos;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class KontrolTanimController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public KontrolTanimController(IHttpClientFactory httpClientFactory, IWebHostEnvironment hostingEnvironment)
        {
            _httpClientFactory = httpClientFactory;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/KontrolTanim");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsondata = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultKontrolTanimDto>>(jsondata);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CreateKontrolTanim()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync("/api/Stok");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsondata = await responseMessage.Content.ReadAsStringAsync();
                    var stokList = JsonConvert.DeserializeObject<List<ResultStokDto>>(jsondata);
                    ViewBag.StokList = stokList;
                }
                else
                {
                    ViewBag.ErrorMessage = "Stok listesi yüklenemedi.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Hata: {ex.Message}";
            }

            return View();
        }



        [HttpPost]
        public async Task<IActionResult> CreateKontrolTanim(IFormFile? file, [FromForm] int kt_stokid, [FromForm] string kt_tanim, [FromForm] string kt_kabulkriteri, [FromForm] string kt_sartliesik, [FromForm] string kt_redesik, [FromForm] string kt_aciklama)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var content = new MultipartFormDataContent();

                if (file != null && file.Length > 0)
                {
                    // Dosya türü ve boyut kontrolü
                    var allowedExtensions = new[] { ".jpeg", ".jpg", ".png", ".pdf" };
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ViewBag.ErrorMessage = "Sadece .jpeg, .jpg, .png ve .pdf formatındaki dosyalar yüklenebilir.";
                        return View();
                    }

                    if (file.Length > 5 * 1024 * 1024) // 5 MB
                    {
                        ViewBag.ErrorMessage = "Dosya boyutu 5 MB'den büyük olamaz.";
                        return View();
                    }

                    var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploads))
                        Directory.CreateDirectory(uploads);

                    var filePath = Path.Combine(uploads, file.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var fileStreamContent = new StreamContent(new FileStream(filePath, FileMode.Open, FileAccess.Read));
                    fileStreamContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "file",
                        FileName = file.FileName
                    };
                    fileStreamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                    content.Add(fileStreamContent);
                }

                content.Add(new StringContent(kt_stokid.ToString()), "kt_stokid");
                content.Add(new StringContent(kt_tanim), "kt_tanim");
                content.Add(new StringContent(kt_aciklama), "kt_aciklama");
                content.Add(new StringContent(kt_kabulkriteri), "kt_kabulkriteri");
                content.Add(new StringContent(kt_sartliesik), "kt_sartliesik");
                content.Add(new StringContent(kt_redesik), "kt_redesik");
                content.Add(new StringContent(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "kt_tarih");
                content.Add(new StringContent("True"), "kt_statu");

                var responseMessage = await client.PostAsync("/api/KontrolTanim", content);
                if (responseMessage.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                var responseContent = await responseMessage.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Kontrol Tanımı eklenemedi. Hata: {responseContent}";
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Hata: {ex.Message}";
            }

            // Stok listesi tekrar yükleniyor
            var stokClient = _httpClientFactory.CreateClient();
            var stokResponse = await stokClient.GetAsync("/api/Stok");
            if (stokResponse.IsSuccessStatusCode)
            {
                var jsondata = await stokResponse.Content.ReadAsStringAsync();
                var stokList = JsonConvert.DeserializeObject<List<ResultStokDto>>(jsondata);
                ViewBag.StokList = stokList;
            }
            else
            {
                ViewBag.ErrorMessage = "Stok listesi yüklenemedi.";
            }

            return View();
        }




        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.PostAsync($"/api/KontrolTanim/ToggleStatus/{id}", null);
                if (responseMessage.IsSuccessStatusCode)
                {
                    return Ok();
                }
                else
                {
                    var responseContent = await responseMessage.Content.ReadAsStringAsync();
                    return StatusCode((int)responseMessage.StatusCode, $"Statü değiştirilemedi: {responseContent}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"İç sunucu hatası: {ex.Message}");
            }
        }
        [HttpGet]
        public async Task<IActionResult> CopyTasks()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync("/api/Stok");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsondata = await responseMessage.Content.ReadAsStringAsync();
                    var stokList = JsonConvert.DeserializeObject<List<ResultStokDto>>(jsondata);
                    ViewBag.StokList = stokList;
                }
                else
                {
                    ViewBag.ErrorMessage = "Stok listesi yüklenemedi.";
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Hata: {ex.Message}";
                return View();
            }
        }


        [HttpPost]
        public async Task<IActionResult> CopyTasks(int sourceStockId, int targetStockId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var content = new StringContent(JsonConvert.SerializeObject(new { sourceStockId, targetStockId }), Encoding.UTF8, "application/json");

                var responseMessage = await client.PostAsync("/api/KontrolTanim/CopyTask", content);
                if (responseMessage.IsSuccessStatusCode)
                {
                    ViewBag.SuccessMessage = "Görevler başarıyla kopyalandı.";
                    return RedirectToAction("CopyTasks");
                }
                else
                {
                    var responseContent = await responseMessage.Content.ReadAsStringAsync();
                    ViewBag.ErrorMessage = $"Görevler kopyalanamadı. Hata: {responseContent}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Hata: {ex.Message}";
            }

            return View();
        }



    }
}
