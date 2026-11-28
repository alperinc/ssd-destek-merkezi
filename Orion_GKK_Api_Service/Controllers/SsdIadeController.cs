using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdIadeDtos;
using Orion_GKK_Api_Service.Repositories.SsdIadeRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdIadeController : ControllerBase
    {
        private readonly ISsdIadeRepository _ssdIadeRepository;

        public SsdIadeController(ISsdIadeRepository ssdIadeRepository)
        {
            _ssdIadeRepository = ssdIadeRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdIadeList()
        {
            var iadeler = await _ssdIadeRepository.GetAllSsdIadeAsync();
            return Ok(iadeler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdIade(int id)
        {
            var iade = await _ssdIadeRepository.GetSsdIade(id);
            if (iade == null)
            {
                return NotFound("İade bulunamadı.");
            }
            return Ok(iade);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdIade(CreateSsdIadeDto createSsdIadeDto)
        {
            await _ssdIadeRepository.CreateSsdIade(createSsdIadeDto);
            return Ok("İade Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdIade(UpdateSsdIadeDto updateSsdIadeDto)
        {
            var __updated = await _ssdIadeRepository.UpdateSsdIade(updateSsdIadeDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("İade Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdIade(int id)
        {
            var __deleted = await _ssdIadeRepository.DeleteSsdIade(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("İade Başarılı Bir Şekilde Silindi");
        }
    }
}
