using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Repositories.StokRepository;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StokController : ControllerBase
    {
        private readonly IStokRepository _stokRepository;

        public StokController(IStokRepository stokRepository)
        {
            _stokRepository = stokRepository;
        }

        [HttpGet]
        public async Task<IActionResult> StokList()
        {
            var values = await _stokRepository.GetAllStokAsync();
            return Ok(values);
        }
        [HttpGet("GetStoklarByKod")]
        public async Task<IActionResult> GetStoklarByKod(string kod = "152")
        {
            var stoklar = await _stokRepository.GetStoklarByKodAsync(kod);
            return Ok(stoklar);
        }




        [HttpGet("{id}")]
        public async Task<IActionResult> GetStok(int id)
        {
            var value = await _stokRepository.GetStok(id);
            return Ok(value);
        }
    }
}
