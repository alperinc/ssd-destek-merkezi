using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.SsdBildirimLogDtos;
using Orion_GKK_Api_Service.Repositories.SsdBildirimLogRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SsdBildirimLogController : ControllerBase
    {
        private readonly ISsdBildirimLogRepository _repository;

        public SsdBildirimLogController(ISsdBildirimLogRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _repository.GetAllLogs();
            return Ok(logs);
        }

        [HttpGet("{bilId}")]
        public async Task<IActionResult> GetLogsByBilId(int bilId)
        {
            var logs = await _repository.GetLogsByBilId(bilId);
            return Ok(logs);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLog(CreateSsdBildirimLogDto dto)
        {
            try
            {
                await _repository.CreateSsdBildirimLog(dto);
                return Ok("Log başarıyla oluşturuldu.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Log oluşturulurken hata: {ex.Message}");
            }
        }
    }
}
