using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdDurumDtos;
using Orion_GKK_Api_Service.Repositories.SsdDurumRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdDurumController : ControllerBase
    {
        private readonly ISsdDurumRepository _ssdDurumRepository;

        public SsdDurumController(ISsdDurumRepository ssdDurumRepository)
        {
            _ssdDurumRepository = ssdDurumRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetSsdDurumList()
        {
            var durumlar = await
                _ssdDurumRepository.GetAllSsdDurumAsync();
            return Ok(durumlar);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdDurum(int id)
        {
            var durum = await _ssdDurumRepository.GetSsdDurum(id);
            if (durum == null)
            {
                return NotFound("Durum büyük olasılıkla bulunamadı");
            }
            return Ok(durum);
        }
        [HttpPost]
        public async Task<IActionResult>
            CreateSsdDurum(CreateSsdDurumDto createSsdDurumDto)
        {
            await
                _ssdDurumRepository.CreateSsdDurum(createSsdDurumDto);
            return Ok("Durum Başarılı şekilde eklendi");
        }
        [HttpPut]
        public async Task<IActionResult>
            UpdateSsdDurum(UpdateSsdDurumDto updateSsdDurumDto)
        {
            var updated = await _ssdDurumRepository.UpdateSsdDurum(updateSsdDurumDto);
            if (!updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Durum güncellendi");

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdDurum(int id)
        {
            var __deleted = await _ssdDurumRepository.DeleteSsdDurum(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Durum başarılı şekilde silindi");
        }

       
    }
}
