using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Helpers;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileImageController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public FileImageController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> UploadImage([FromForm] IFormFile file)
        {
            var (ok, error) = FileUploadValidator.Validate(file);
            if (!ok)
            {
                return BadRequest(error);
            }

            // Güvenli rastgele dosya adı (kullanıcının gönderdiği ad kullanılmaz)
            var fileName = FileUploadValidator.SafeFileName(file);
            var imagesDir = Path.Combine(_environment.WebRootPath, "images");
            Directory.CreateDirectory(imagesDir);
            var path = Path.Combine(imagesDir, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Created(string.Empty, new { FileName = fileName });
        }
    }
}
