using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdPersonelDtos;
using Orion_GKK_Api_Service.Repositories.SsdPersonelRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdPersonelController : ControllerBase
    {
        private readonly ISsdPersonelRepository _personelRepository;

        public SsdPersonelController(ISsdPersonelRepository personelRepository)
        {
            _personelRepository = personelRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPersonel()
        {
            var personelList = await _personelRepository.GetAllPersonelAsync();
            return Ok(personelList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPersonel(int id)
        {
            var personel = await _personelRepository.GetPersonel(id);
            if (personel == null)
            {
                return NotFound("Personel bulunamadı.");
            }
            return Ok(personel);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePersonel(CreateSsdPersonelDto personelDto)
        {
            await _personelRepository.CreatePersonel(personelDto);
            return Ok("Personel başarıyla eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePersonel(UpdateSsdPersonelDto personelDto)
        {
            var __updated = await _personelRepository.UpdatePersonel(personelDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Personel başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonel(int id)
        {
            var __deleted = await _personelRepository.DeletePersonel(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Personel başarıyla silindi.");
        }
    }
}
