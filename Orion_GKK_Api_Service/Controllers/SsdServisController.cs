using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdServisDtos;
using Orion_GKK_Api_Service.Repositories.SsdServisRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdServisController : ControllerBase
    {
        private readonly ISsdServisRepository _ssdServisRepository;

        public SsdServisController(ISsdServisRepository ssdServisRepository)
        {
            _ssdServisRepository = ssdServisRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdServisList()
        {
            var servisler = await _ssdServisRepository.GetAllSsdServisAsync();
            return Ok(servisler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdServis(int id)
        {
            var servis = await _ssdServisRepository.GetSsdServis(id);
            if (servis == null)
            {
                return NotFound("Servis bulunamadı.");
            }
            return Ok(servis);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdServis(CreateSsdServisDto createSsdServisDto)
        {
            await _ssdServisRepository.CreateSsdServis(createSsdServisDto);
            return Ok("Servis Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdServis(UpdateSsdServisDto updateSsdServisDto)
        {
            var __updated = await _ssdServisRepository.UpdateSsdServis(updateSsdServisDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Servis Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdServis(int id)
        {
            var __deleted = await _ssdServisRepository.DeleteSsdServis(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Servis Başarılı Bir Şekilde Silindi");
        }
    }
}
