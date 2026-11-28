// KontrolFormuKayitlariController.cs
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.KontrolFormuKayitDtos;
using Orion_GKK_Api_Service.Repositories.KontrolFormuKayitRepository;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KontrolFormuKayitlariController : ControllerBase
    {
        private readonly IKontrolFormuKayitRepository _kontrolFormuKayitRepository;

        public KontrolFormuKayitlariController(IKontrolFormuKayitRepository kontrolFormuKayitRepository)
        {
            _kontrolFormuKayitRepository = kontrolFormuKayitRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetKontrolFormuKayitList()
        {
            var values = await _kontrolFormuKayitRepository.GetAllKontrolFormuKayitAsync();
            return Ok(values);
        }

        [HttpPost]
        public async Task<IActionResult> CreateKontrolFormuKayit(CreateKontrolFormuKayitDto createKontrolFormuKayitDto)
        {
            _kontrolFormuKayitRepository.CreateKontrolFormuKayit(createKontrolFormuKayitDto);
            return Ok("Kontrol Formu Kaydı Başarılı Bir Şekilde Eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKontrolFormuKayit(int id)
        {
            _kontrolFormuKayitRepository.DeleteKontrolFormuKayit(id);
            return Ok("Kontrol Formu Kaydı Başarılı Bir Şekilde Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateKontrolFormuKayit(UpdateKontrolFormuKayitDto updateKontrolFormuKayitDto)
        {
            _kontrolFormuKayitRepository.UpdateKontrolFormuKayit(updateKontrolFormuKayitDto);
            return Ok("Kontrol Formu Kaydı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetKontrolFormuKayit(int id)
        {
            var value = await _kontrolFormuKayitRepository.GetKontrolFormuKayit(id);
            return Ok(value);
        }

        [HttpGet("KontrolFormu/{kfid}")]
        public async Task<IActionResult> GetKontrolFormuKayitlarByKfid(int kfid)
        {
            var values = await _kontrolFormuKayitRepository.GetKontrolFormuKayitlarByKfidAsync(kfid);
            return Ok(values);
        }
    }
}
