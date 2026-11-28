using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdYapiTipDtos;
using Orion_GKK_Api_Service.Repositories.SsdYapiTipRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdYapiTipController : ControllerBase
    {
        private readonly ISsdYapiTipRepository _ssdYapiTipRepository;

        public SsdYapiTipController(ISsdYapiTipRepository ssdYapiTipRepository)
        {
            _ssdYapiTipRepository = ssdYapiTipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdYapiTipList()
        {
            var yapitipler = await _ssdYapiTipRepository.GetAllSsdYapiTipAsync();
            return Ok(yapitipler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdYapiTip(int id)
        {
            var yapitip = await _ssdYapiTipRepository.GetSsdYapiTip(id);
            if (yapitip == null)
            {
                return NotFound("Yapı tipi bulunamadı.");
            }
            return Ok(yapitip);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdYapiTip(CreateSsdYapiTipDto createSsdYapiTipDto)
        {
            await _ssdYapiTipRepository.CreateSsdYapiTip(createSsdYapiTipDto);
            return Ok("Yapı Tipi Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdYapiTip(UpdateSsdYapiTipDto updateSsdYapiTipDto)
        {
            var __updated = await _ssdYapiTipRepository.UpdateSsdYapiTip(updateSsdYapiTipDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Yapı Tipi Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdYapiTip(int id)
        {
            var __deleted = await _ssdYapiTipRepository.DeleteSsdYapiTip(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Yapı Tipi Başarılı Bir Şekilde Silindi");
        }
    }
}
