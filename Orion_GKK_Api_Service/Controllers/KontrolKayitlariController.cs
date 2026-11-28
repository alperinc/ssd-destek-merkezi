using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.KontrolKayitDtos;
using Orion_GKK_Api_Service.Repositories.KontrolKayitRepository;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KontrolKayitlariController : ControllerBase
    {
        private readonly IKontrolKayitRepository _kontrolKayitRepository;

        public KontrolKayitlariController(IKontrolKayitRepository kontrolKayitRepository)
        {
            _kontrolKayitRepository = kontrolKayitRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetKontrolKayitList()
        {
            var values = await _kontrolKayitRepository.GetAllKontrolKayitAsync();
            return Ok(values);
        }

        [HttpPost]
        public async Task<IActionResult> CreateKontrolKayit(CreateKontrolKayitDto createKontrolKayitDto)
        {
            _kontrolKayitRepository.CreateKontrolKayit(createKontrolKayitDto);
            return Ok("Kontrol Kaydı Başarılı Bir Şekilde Eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKontrolKayit(int id)
        {
            _kontrolKayitRepository.DeleteKontrolKayit(id);
            return Ok("Kontrol Kaydı Başarılı Bir Şekilde Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateKontrolKayit(UpdateKontrolKayitDto updateKontrolKayitDto)
        {
            _kontrolKayitRepository.UpdateKontrolKayit(updateKontrolKayitDto);
            return Ok("Kontrol Kaydı Başarıyla Güncellendi");
        }
        [HttpGet("Gkk/{gkkid}")]
        public async Task<IActionResult> GetKontrolKayitlarByGkkId(int gkkid)
        {
            var values = await _kontrolKayitRepository.GetKontrolKayitlarByGkkIdAsync(gkkid);
            return Ok(values);
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetKontrolKayit(int id)
        {
            var value = await _kontrolKayitRepository.GetKontrolKayit(id);
            return Ok(value);
        }

   
    }
}
