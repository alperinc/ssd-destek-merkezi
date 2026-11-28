using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdYonlendirenDtos;
using Orion_GKK_Api_Service.Repositories.SsdYonlendirenRepository;
using Dapper;
using System.Data;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdYonlendirenController : ControllerBase
    {
        private readonly ISsdYonlendirenRepository _ssdYonlendirenRepository;

        public SsdYonlendirenController(ISsdYonlendirenRepository ssdYonlendirenRepository)
        {
            _ssdYonlendirenRepository = ssdYonlendirenRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetTopSsdYonlendirenList()
        {
            var yonlendirenler = await _ssdYonlendirenRepository.GetTopSsdYonlendirenAsync();
            return Ok(yonlendirenler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdYonlendiren(int id)
        {
            var yonlendiren = await _ssdYonlendirenRepository.GetSsdYonlendiren(id);
            if (yonlendiren == null)
            {
                return NotFound("Yönlendiren bulunamadı.");
            }
            return Ok(yonlendiren);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdYonlendiren(CreateSsdYonlendirenDto createSsdYonlendirenDto)
        {
            await _ssdYonlendirenRepository.CreateSsdYonlendiren(createSsdYonlendirenDto);
            return Ok("Yönlendiren Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdYonlendiren(UpdateSsdYonlendirenDto updateSsdYonlendirenDto)
        {
            var __updated = await _ssdYonlendirenRepository.UpdateSsdYonlendiren(updateSsdYonlendirenDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Yönlendiren Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdYonlendiren(int id)
        {
            var __deleted = await _ssdYonlendirenRepository.DeleteSsdYonlendiren(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Yönlendiren Başarılı Bir Şekilde Silindi");
        }
    }
}
