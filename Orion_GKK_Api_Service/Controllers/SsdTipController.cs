using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdTipDtos;
using Orion_GKK_Api_Service.Repositories.SsdTipRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdTipController : ControllerBase
    {
        private readonly ISsdTipRepository _ssdTipRepository;

        public SsdTipController(ISsdTipRepository ssdTipRepository)
        {
            _ssdTipRepository = ssdTipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdTipList()
        {
            var tipler = await _ssdTipRepository.GetAllSsdTipAsync();
            return Ok(tipler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdTip(int id)
        {
            var tip = await _ssdTipRepository.GetSsdTip(id);
            if (tip == null)
            {
                return NotFound("Tip bulunamadı.");
            }
            return Ok(tip);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdTip(CreateSsdTipDto createSsdTipDto)
        {
            await _ssdTipRepository.CreateSsdTip(createSsdTipDto);
            return Ok("Tip Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdTip(UpdateSsdTipDto updateSsdTipDto)
        {
            var __updated = await _ssdTipRepository.UpdateSsdTip(updateSsdTipDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Tip Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdTip(int id)
        {
            var __deleted = await _ssdTipRepository.DeleteSsdTip(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Tip Başarılı Bir Şekilde Silindi");
        }
    }
}

    

