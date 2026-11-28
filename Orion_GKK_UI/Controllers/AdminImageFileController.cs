using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace Orion_GKK_UI.Controllers
{
    public class AdminImageFileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File not selected");
            }

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                var bytes = stream.ToArray();

                ByteArrayContent byteArrayContent = new ByteArrayContent(bytes);
                byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
                multipartFormDataContent.Add(byteArrayContent, "file", file.FileName);

                using (var httpClient = new HttpClient())
                {
                    var responseMessage = await httpClient.PostAsync("/api/FileImage", multipartFormDataContent);
                    if (!responseMessage.IsSuccessStatusCode)
                    {
                        return StatusCode((int)responseMessage.StatusCode, responseMessage.ReasonPhrase);
                    }
                }
            }

            return View();
        }
    }
}
