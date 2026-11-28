using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.GkkKayitDtos;
using Orion_GKK_Api_Service.Repositories.GkkKayitRepository;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GkkKayitController : ControllerBase
    {
        private readonly IGkkKayitRepository _gkkKayitRepository;

        public GkkKayitController(IGkkKayitRepository gkkKayitRepository)
        {
            _gkkKayitRepository = gkkKayitRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetGkkKayitList()
        {
            var kayitlar = await _gkkKayitRepository.GetAllGkkKayitAsync();
            return Ok(kayitlar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGkkKayit(int id)
        {
            var kayit = await _gkkKayitRepository.GetGkkKayit(id);
            if (kayit == null)
            {
                return NotFound("Gkk Kaydı bulunamadı.");
            }
            return Ok(kayit);
        }


        [HttpPost]
        public async Task<IActionResult> CreateGkkKayit(CreateGkkKayitDto createGkkKayitDto)
        {
            createGkkKayitDto.gkk_islemtarihi = DateTime.Now;
            createGkkKayitDto.gkk_kontroltarihi = DateTime.Now;
            createGkkKayitDto.gkk_statu = true;

            await _gkkKayitRepository.CreateGkkKayit(createGkkKayitDto);
            return Ok("GKK Kaydı Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateGkkKayit(UpdateGkkKayitDto updateGkkKayitDto)
        {
            var __updated = await _gkkKayitRepository.UpdateGkkKayit(updateGkkKayitDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("GKK Kaydı Başarılı Bir Şekilde Güncellendi");
        }
    }
}
