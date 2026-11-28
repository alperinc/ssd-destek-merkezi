using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.KontrolResimDtos;
using Orion_GKK_Api_Service.Helpers;
using Orion_GKK_Api_Service.Repositories.KontrolResimRepository;
using System.IO;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KontrolResimlerController : ControllerBase
    {
        private readonly IKontrolResimRepository _kontrolResimRepository;
        private readonly IWebHostEnvironment _environment;

        public KontrolResimlerController(IKontrolResimRepository kontrolResimRepository, IWebHostEnvironment environment)
        {
            _kontrolResimRepository = kontrolResimRepository;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetKontrolResimList()
        {
            var resimler = await _kontrolResimRepository.GetAllKontrolResimAsync();
            return Ok(resimler);
        }

        [HttpPost]
        public async Task<IActionResult> CreateKontrolResim([FromForm] IFormFile file, [FromForm] int resimKT)
        {
            var (ok, error) = FileUploadValidator.Validate(file);
            if (!ok)
            {
                return BadRequest(new { Message = error });
            }

            // Güvenli rastgele dosya adı (path traversal / üzerine yazma önlenir)
            var fileName = FileUploadValidator.SafeFileName(file);
            var imagesDir = Path.Combine(_environment.WebRootPath, "images");
            Directory.CreateDirectory(imagesDir);
            var filePath = Path.Combine(imagesDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var createKontrolResimDto = new CreateKontrolResimDto
            {
                ResimYolu = Path.Combine("images", fileName),
                ResimKT = resimKT
            };

            await _kontrolResimRepository.CreateKontrolResim(createKontrolResimDto);
            return Ok("Resim Başarılı Bir Şekilde Yüklendi ve Kaydedildi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetKontrolResim(int id)
        {
            var resim = await _kontrolResimRepository.GetKontrolResim(id);
            if (resim != null)
            {
                return Ok(resim);
            }
            return NotFound("Resim Bulunamadı");
        }
    }
}
