using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.KontrolTanimDtos;
using Orion_GKK_Api_Service.Helpers;
using Orion_GKK_Api_Service.Repositories.KontrolTanimRepository;


using System.IO;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KontrolTanimController : ControllerBase
    {
        private readonly IKontrolTanimRepository _kontrolTanimRepository;
        private readonly IWebHostEnvironment _environment;

        public KontrolTanimController(IKontrolTanimRepository kontrolTanimRepository, IWebHostEnvironment environment)
        {
            _kontrolTanimRepository = kontrolTanimRepository;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetKontrolTanimList()
        {
            var tanimlar = await _kontrolTanimRepository.GetAllKontrolTanimAsync();
            return Ok(tanimlar);
        }
        [HttpGet("{ktid}")]
        public async Task<IActionResult> GetKontrolTanim(int ktid)
        {
            var kontrolTanim = await _kontrolTanimRepository.GetKontrolTanim(ktid);
            return Ok(kontrolTanim);
        }

        [HttpPost]
        public async Task<IActionResult> CreateKontrolTanim(
           [FromForm] IFormFile? file,  // IFormFile türünü nullable yaparak dosya seçimini isteğe bağlı hale getiriyoruz
           [FromForm] int kt_stokid,
           [FromForm] string kt_tanim,
           [FromForm] string kt_kabulkriteri,
           [FromForm] string kt_sartliesik,
           [FromForm] string kt_redesik,
           [FromForm] string kt_aciklama
       )
        {
            try
            {
                var createKontrolTanimDto = new CreateKontrolTanimDto
                {
                    kt_stokid = kt_stokid,
                    kt_tanim = kt_tanim,
                    kt_kabulkriteri = kt_kabulkriteri,
                    kt_sartliesik = kt_sartliesik,
                    kt_redesik = kt_redesik,
                    kt_tarih = DateTime.Now, // Tarihi otomatik olarak atıyoruz
                    kt_statu = "True", // Statüyü otomatik olarak True yapıyoruz
                    kt_aciklama = kt_aciklama // Yeni kolon
                };

                if (file != null && file.Length > 0)
                {
                    // Dosya türü, boyut ve içerik (magic-byte) doğrulaması
                    var (ok, error) = FileUploadValidator.Validate(file);
                    if (!ok)
                    {
                        return BadRequest(error);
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
                    createKontrolTanimDto.kt_foto1 = Path.Combine("images", fileName);
                }
                else
                {
                    createKontrolTanimDto.kt_foto1 = string.Empty; // Dosya yoksa boş bırak
                }

                await _kontrolTanimRepository.CreateKontrolTanim(createKontrolTanimDto);
                return Ok("Kontrol Tanımı Başarılı Bir Şekilde Eklendi");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"İç sunucu hatası: {ex.Message}");
            }
        }





        [HttpPost("ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                var kontrolTanim = await _kontrolTanimRepository.GetKontrolTanim(id);
                if (kontrolTanim == null)
                {
                    return NotFound();
                }

                kontrolTanim.kt_statu = !kontrolTanim.kt_statu;
                await _kontrolTanimRepository.UpdateKontrolTanim(new UpdateKontrolTanimDto
                {
                    kt_id = kontrolTanim.kt_id,
                    kt_stokid = kontrolTanim.kt_stokid,
                    kt_tanim = kontrolTanim.kt_tanim,
                    kt_kabulkriteri = kontrolTanim.kt_kabulkriteri,
                    kt_sartliesik = kontrolTanim.kt_sartliesik,
                    kt_redesik = kontrolTanim.kt_redesik,
                    kt_tarih = kontrolTanim.kt_tarih,
                    kt_statu = kontrolTanim.kt_statu,
                    kt_foto1 = kontrolTanim.kt_foto1,
                    kt_aciklama = kontrolTanim.kt_aciklama
                });

                return Ok(new { status = kontrolTanim.kt_statu });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
                return StatusCode(500, "Statü değiştirilemedi");
            }
        }

        [HttpGet("GetTasksByStock/{stockId}")]
        public async Task<IActionResult> GetTasksByStock(int stockId)
        {
            var tasks = await _kontrolTanimRepository.GetTasksByStockIdAsync(stockId);
            return Ok(tasks);
        }

        // Bir görevi başka bir stoğa kopyalama
        [HttpPost("CopyTask")]
        public async Task<IActionResult> CopyTask([FromBody] CopyTaskRequest request)
        {
            try
            {
                await _kontrolTanimRepository.CopyTaskAsync(request.TaskId, request.TargetStockId);
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

    }
}




