using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdSecimDtos;
using Orion_GKK_Api_Service.Repositories.SsdSecimRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdSecimController : ControllerBase
    {
        private readonly ISsdSecimRepository _secimRepository;

        public SsdSecimController(ISsdSecimRepository secimRepository)
        {
            _secimRepository = secimRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSecim()
        {
            var secimList = await _secimRepository.GetAllSecimAsync();
            return Ok(secimList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSecim(int id)
        {
            var secim = await _secimRepository.GetSecim(id);
            if (secim == null)
            {
                return NotFound("Seçim bulunamadı.");
            }
            return Ok(secim);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSecim(CreateSsdSecimDto secimDto)
        {
            await _secimRepository.CreateSecim(secimDto);
            return Ok("Seçim başarıyla eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSecim(UpdateSsdSecimDto secimDto)
        {
            var __updated = await _secimRepository.UpdateSecim(secimDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Seçim başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSecim(int id)
        {
            var __deleted = await _secimRepository.DeleteSecim(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Seçim başarıyla silindi.");
        }
    }
}
