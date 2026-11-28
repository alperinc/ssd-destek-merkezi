using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.KontrolFormuDtos;
using Orion_GKK_Api_Service.Repositories.KontrolFormuRepository;
using System;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KontrolFormuController : ControllerBase
    {
        private readonly IKontrolFormuRepository _kontrolFormuRepository;

        public KontrolFormuController(IKontrolFormuRepository kontrolFormuRepository)
        {
            _kontrolFormuRepository = kontrolFormuRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllKontrolFormu()
        {
            var kontrolFormuList = await _kontrolFormuRepository.GetAllKontrolFormuAsync();
            return Ok(kontrolFormuList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetKontrolFormu(int id)
        {
            var kontrolFormu = await _kontrolFormuRepository.GetKontrolFormu(id);
            if (kontrolFormu == null)
            {
                return NotFound("Kontrol Formu bulunamadı.");
            }
            return Ok(kontrolFormu);
        }

        [HttpPost]
        public async Task<IActionResult> CreateKontrolFormu(CreateKontrolFormuDto createKontrolFormuDto)
        {
            createKontrolFormuDto.kf_islemtarihi = DateTime.Now;

            await _kontrolFormuRepository.CreateKontrolFormu(createKontrolFormuDto);
            return Ok("Kontrol Formu Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateKontrolFormu(UpdateKontrolFormuDto updateKontrolFormuDto)
        {
            var __updated = await _kontrolFormuRepository.UpdateKontrolFormu(updateKontrolFormuDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Kontrol Formu Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKontrolFormu(int id)
        {
            var __deleted = await _kontrolFormuRepository.DeleteKontrolFormu(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Kontrol Formu Başarılı Bir Şekilde Silindi");
        }
    }
}
