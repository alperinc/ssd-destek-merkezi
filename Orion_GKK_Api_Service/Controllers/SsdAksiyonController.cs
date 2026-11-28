using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdAksiyonDtos;
using Orion_GKK_Api_Service.Helpers;
using Orion_GKK_Api_Service.Models.DapperContext;
using Orion_GKK_Api_Service.Repositories.SsdAksiyonRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdAksiyonController : ControllerBase
    {
        private readonly ISsdAksiyonRepository _ssdAksiyonRepository;
        private readonly IPushService _pushService;

        public SsdAksiyonController(ISsdAksiyonRepository ssdAksiyonRepository, IPushService pushService)
        {
            _ssdAksiyonRepository = ssdAksiyonRepository;
            _pushService = pushService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSsdAksiyonList()
        {
            var aksiyonlar = await _ssdAksiyonRepository.GetAllSsdAksiyonAsync();
            return Ok(aksiyonlar);
        }

        //[HttpGet("GetByAksDurum")]
        //public async Task<IActionResult> GetByAksDurum(string aks_durum)
        //{
        //    var aksiyon = await _ssdAksiyonRepository.GetSsdAksiyonByAksDurum(aks_durum);
        //    if (aksiyon == null)
        //    {
        //        return NotFound("Aksiyon bulunamadı.");
        //    }
        //    return Ok(aksiyon);
        //}
        [HttpGet]
        [Route("GetByAksDurum")]
        public async Task<IActionResult> GetByAksDurum(string aks_durum)
        {
            var aksiyonlar = await _ssdAksiyonRepository.GetSsdAksiyonByAksDurum(aks_durum);
            if (aksiyonlar == null || !aksiyonlar.Any())
            {
                return NotFound("Belirtilen duruma ait aksiyon bulunamadı.");
            }
            return Ok(aksiyonlar);
        }




        [HttpGet("GetByBilId/{bilId}")]
        public async Task<IActionResult> GetByBilId(int bilId)
        {
            var aksiyonlar = await _ssdAksiyonRepository.GetSsdAksiyonByBilId(bilId);
            return Ok(aksiyonlar);
        }

        [HttpGet("GetByBilIsim")]
        public async Task<IActionResult> GetByBilIsim(string bil_isim)
        {
            var aksiyonlar = await _ssdAksiyonRepository.GetSsdAksiyonByBilIsim(bil_isim);
            if (aksiyonlar == null || !aksiyonlar.Any())
            {
                return NotFound("Aksiyon bulunamadı.");
            }
            return Ok(aksiyonlar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSsdAksiyon(int id)
        {
            var aksiyon = await _ssdAksiyonRepository.GetSsdAksiyon(id);
            if (aksiyon == null)
            {
                return NotFound("Aksiyon bulunamadı.");
            }
            return Ok(aksiyon);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSsdAksiyon(CreateSsdAksiyonDto createSsdAksiyonDto)
        {
            try
            {
                await _ssdAksiyonRepository.CreateSsdAksiyon(createSsdAksiyonDto);

                // Bir servise atandıysa o servisin teknisyenlerine push bildirimi gönder (best-effort)
                if (createSsdAksiyonDto.aks_servis_id is int servisId && servisId > 0)
                {
                    try
                    {
                        var govde = string.IsNullOrWhiteSpace(createSsdAksiyonDto.aks_bilgi)
                            ? "Size yeni bir servis işi atandı."
                            : createSsdAksiyonDto.aks_bilgi!;
                        await _pushService.NotifyServisAsync(servisId, "Yeni Servis İşi", govde, "/Servis/Index");
                    }
                    catch { /* push hatası aksiyon eklemeyi etkilemesin */ }
                }

                return Ok("Aksiyon Başarılı Bir Şekilde Eklendi");
            }
            catch (Exception ex)
            {
                return BadRequest($"Aksiyon eklenirken bir hata oluştu: {ex.Message}");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSsdAksiyon(UpdateSsdAksiyonDto updateSsdAksiyonDto)
        {
            var __updated = await _ssdAksiyonRepository.UpdateSsdAksiyon(updateSsdAksiyonDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("Aksiyon Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSsdAksiyon(int id)
        {
            var __deleted = await _ssdAksiyonRepository.DeleteSsdAksiyon(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("Aksiyon Başarılı Bir Şekilde Silindi");
        }


    }
}
