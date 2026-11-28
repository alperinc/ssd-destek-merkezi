using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdUrunDtos;
using Orion_GKK_Api_Service.Repositories.SsdUrunRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdUrunController : ControllerBase
    {
        private readonly ISsdUrunRepository _ssdUrunRepository;

        public SsdUrunController(ISsdUrunRepository ssdUrunRepository)
        {
            _ssdUrunRepository = ssdUrunRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdUrunList()
        {
            var urunler = await _ssdUrunRepository.GetAllSsdUrunAsync();
            return Ok(urunler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdUrun(int id)
        {
            var urun = await _ssdUrunRepository.GetSsdUrun(id);
            if (urun == null)
            {
                return NotFound("Ürün bulunamadı.");
            }
            return Ok(urun);
        }
        [HttpPost("CopyStokToUrun")]
        public async Task<IActionResult> CopyStokToUrun(int stokId)
        {
            try
            {
                await _ssdUrunRepository.CopyStokToUrunAsync(stokId);
                return Ok(new { success = true, message = "Stok başarıyla SSD Ürün tablosuna kopyalandı." });
            }
            catch (Exception ex)
            {
                // Hata mesajını loglayın
                Console.WriteLine($"Hata oluştu: {ex.Message}");
                return BadRequest(new { success = false, message = $"Kopyalama sırasında hata oluştu: {ex.Message}" });
            }
        }





        [HttpPost]
        public async Task<IActionResult> CreateSsdUrun(CreateSsdUrunDto createSsdUrunDto)
        {
            await _ssdUrunRepository.CreateSsdUrun(createSsdUrunDto);
            return Ok("Ürün Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdUrun(UpdateSsdUrunDto updateSsdUrunDto)
        {
            var __updated = await _ssdUrunRepository.UpdateSsdUrun(updateSsdUrunDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Ürün Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdUrun(int id)
        {
            var __deleted = await _ssdUrunRepository.DeleteSsdUrun(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Ürün Başarılı Bir Şekilde Silindi");
        }
    }
}
