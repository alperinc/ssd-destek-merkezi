using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdBildirimDtos;
using Orion_GKK_Api_Service.Repositories.SsdBildirimRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdBildirimController : ControllerBase
    {
        private readonly ISsdBildirimRepository _ssdBildirimRepository;

        public SsdBildirimController(ISsdBildirimRepository ssdBildirimRepository)
        {
            _ssdBildirimRepository = ssdBildirimRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdBildirimList()
        {
            var bildirimler = await _ssdBildirimRepository.GetAllSsdBildirimAsync();
            return Ok(bildirimler);
        }

        /// <summary>Belirli duruma ait tüm bildirimler (Yeni=2, İşlemde=4 gibi küçük kuyruklar)</summary>
        [HttpGet("durum/{durum}")]
        public async Task<IActionResult> GetByDurum(int durum)
        {
            var bildirimler = await _ssdBildirimRepository.GetBildirimByDurum(durum);
            return Ok(bildirimler);
        }

        /// <summary>Duruma göre sayfalı + aramalı bildirimler (Çözülenler=5 gibi büyüyen listeler)</summary>
        [HttpGet("durum/{durum}/sayfa")]
        public async Task<IActionResult> GetByDurumPaged(int durum, int page = 1, int pageSize = 50, string? arama = null)
        {
            var (items, total) = await _ssdBildirimRepository.GetBildirimByDurumPaged(durum, page, pageSize, arama);
            return Ok(new { items, total, page, pageSize });
        }
        [HttpGet("GetLastBilIsim")]
        public async Task<IActionResult> GetLastBilIsim()
        {
            var lastBilIsim = await _ssdBildirimRepository.GetLastBilIsim();
            if (string.IsNullOrEmpty(lastBilIsim))
            {
                lastBilIsim = $"SSD-{DateTime.Now.Year}-000";
            }
            return Ok(lastBilIsim);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdBildirim(int id)
        {
            var bildirim = await _ssdBildirimRepository.GetSsdBildirim(id);
            if (bildirim == null)
            {
                return NotFound("Bildirim bulunamadı.");
            }
            return Ok(bildirim);
        }
        // Orion_GKK_Api_Service\Controllers\SsdBildirimController.cs

        [HttpGet("GetByBilIsim")]
        public async Task<IActionResult> GetByBilIsim(string bil_isim)
        {
            var bildirim = await _ssdBildirimRepository.GetByBilIsim(bil_isim);
            if (bildirim != null)
            {
                return Ok(bildirim);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdBildirim(CreateSsdBildirimDto createSsdBildirimDto)
        {
            await _ssdBildirimRepository.CreateSsdBildirim(createSsdBildirimDto);
            return Ok("Bildirim Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdBildirim(UpdateSsdBildirimDto updateSsdBildirimDto)
        {
            var __updated = await _ssdBildirimRepository.UpdateSsdBildirim(updateSsdBildirimDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Bildirim Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdBildirim(int id)
        {
            var __deleted = await _ssdBildirimRepository.DeleteSsdBildirim(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Bildirim Başarılı Bir Şekilde Silindi");
        }
        [HttpGet("GetAllRapor")]
        public async Task<IActionResult> GetAllRapor()
        {
            var raporList = await _ssdBildirimRepository.GetAllRaporAsync();
            return Ok(raporList);
        }

        [HttpGet("GetByMusteri/{musteriId}")]
        public async Task<IActionResult> GetByMusteri(int musteriId)
        {
            var bildirimler = await _ssdBildirimRepository.GetByMusteriIdAsync(musteriId);
            return Ok(bildirimler);
        }


    }
}
