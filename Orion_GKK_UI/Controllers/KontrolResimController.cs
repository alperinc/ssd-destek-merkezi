using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Orion_GKK_UI.Dtos.KontrolResimDtos;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers; // Gerekli using direktifi eklendi
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting; // IWebHostEnvironment için gerekli using direktifi eklendi

namespace Orion_GKK_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class KontrolResimController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public KontrolResimController(IHttpClientFactory httpClientFactory, IWebHostEnvironment hostingEnvironment)
        {
            _httpClientFactory = httpClientFactory;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("/api/KontrolResimler");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsondata = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultKontrolResimDto>>(jsondata);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateKontrolResim()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateKontrolResim(IFormFile file, int resimKT)
        {
            try
            {
                if (file != null && file.Length > 0)
                {
                    var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploads))
                        Directory.CreateDirectory(uploads);

                    var filePath = Path.Combine(uploads, file.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        var client = _httpClientFactory.CreateClient();
                        var content = new MultipartFormDataContent();
                        var fileStreamContent = new StreamContent(stream);
                        fileStreamContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                        {
                            Name = "file",
                            FileName = file.FileName
                        };
                        fileStreamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                        content.Add(fileStreamContent);
                        content.Add(new StringContent(resimKT.ToString()), "resimKT");

                        var responseMessage = await client.PostAsync("/api/KontrolResimler", content);
                        if (responseMessage.IsSuccessStatusCode)
                        {
                            return RedirectToAction("Index");
                        }
                        var responseContent = await responseMessage.Content.ReadAsStringAsync();
                        ViewBag.ErrorMessage = $"Resim eklenemedi. Hata: {responseContent}";
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = "Lütfen bir dosya seçin.";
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
