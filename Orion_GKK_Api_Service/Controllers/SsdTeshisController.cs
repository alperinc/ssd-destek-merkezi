using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdTeshisDtos;
using Orion_GKK_Api_Service.Repositories.SsdTeshisRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdTeshisController : ControllerBase
    {
        private readonly ISsdTeshisRepository _ssdTeshisRepository;

        public SsdTeshisController(ISsdTeshisRepository ssdTeshisRepository)
        {
            _ssdTeshisRepository = ssdTeshisRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdTeshisList()
        {
            var teshisler = await _ssdTeshisRepository.GetAllSsdTeshisAsync();
            return Ok(teshisler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdTeshis(int id)
        {
            var teshis = await _ssdTeshisRepository.GetSsdTeshis(id);
            if (teshis == null)
            {
                return NotFound("Teşhis bulunamadı.");
            }
            return Ok(teshis);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdTeshis(CreateSsdTeshisDto createSsdTeshisDto)
        {
            await _ssdTeshisRepository.CreateSsdTeshis(createSsdTeshisDto);
            return Ok("Teşhis Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdTeshis(UpdateSsdTeshisDto updateSsdTeshisDto)
        {
            var __updated = await _ssdTeshisRepository.UpdateSsdTeshis(updateSsdTeshisDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Teşhis Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdTeshis(int id)
        {
            var __deleted = await _ssdTeshisRepository.DeleteSsdTeshis(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Teşhis Başarılı Bir Şekilde Silindi");
        }
    }
}
