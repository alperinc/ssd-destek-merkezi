using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdMusteriDtos;
using Orion_GKK_Api_Service.Repositories.SsdMusteriRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdMusteriController : ControllerBase
    {
        private readonly ISsdMusteriRepository _ssdMusteriRepository;

        public SsdMusteriController(ISsdMusteriRepository ssdMusteriRepository)
        {
            _ssdMusteriRepository = ssdMusteriRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdMusteriList()
        {
            var musteriler = await _ssdMusteriRepository.GetAllSsdMusteriAsync();
            return Ok(musteriler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdMusteri(int id)
        {
            var musteri = await _ssdMusteriRepository.GetSsdMusteri(id);
            if (musteri == null)
            {
                return NotFound("Müşteri bulunamadı.");
            }
            return Ok(musteri);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdMusteri(CreateSsdMusteriDto createSsdMusteriDto)
        {
            await _ssdMusteriRepository.CreateSsdMusteri(createSsdMusteriDto);
            return Ok("Müşteri Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdMusteri(UpdateSsdMusteriDto updateSsdMusteriDto)
        {
            var __updated = await _ssdMusteriRepository.UpdateSsdMusteri(updateSsdMusteriDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Müşteri Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdMusteri(int id)
        {
            var __deleted = await _ssdMusteriRepository.DeleteSsdMusteri(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Müşteri Başarılı Bir Şekilde Silindi");
        }
    }
}
