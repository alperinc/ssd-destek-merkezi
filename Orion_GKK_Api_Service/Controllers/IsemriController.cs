using Microsoft.AspNetCore.Mvc;

using Orion_GKK_Api_Service.Dtos.IsEmriDtos;
using Orion_GKK_Api_Service.Repositories.IsemriRepository;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IsemriController : ControllerBase
    {
        private readonly IIsemriRepository _isemriRepository;

        public IsemriController(IIsemriRepository isemriRepository)
        {
            _isemriRepository = isemriRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllIsemri()
        {
            var isemriList = await _isemriRepository.GetAllIsemriAsync();
            return Ok(isemriList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetIsemri(int id)
        {
            var isemri = await _isemriRepository.GetIsemri(id);
            if (isemri == null)
            {
                return NotFound("İş Emri bulunamadı.");
            }
            return Ok(isemri);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIsemri(CreateIsemriDto createIsemriDto)
        {
            await _isemriRepository.CreateIsemri(createIsemriDto);
            return Ok("İş Emri Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateIsemri(CreateIsemriDto updateIsemriDto)
        {
            var __updated = await _isemriRepository.UpdateIsemri(updateIsemriDto);
            if (!__updated) return NotFound("Kayıt bulunamadı.");
            return Ok("İş Emri Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIsemri(int id)
        {
            var __deleted = await _isemriRepository.DeleteIsemri(id);
            if (!__deleted) return NotFound("Kayıt bulunamadı.");
            return Ok("İş Emri Başarılı Bir Şekilde Silindi");
        }
    }
}
