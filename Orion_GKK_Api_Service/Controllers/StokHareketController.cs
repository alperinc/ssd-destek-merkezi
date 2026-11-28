using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Repositories.StokHareketRepository;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StokHareketController : ControllerBase
    {
        private readonly IStokHareketRepository _stokHareketRepository;

        public StokHareketController(IStokHareketRepository stokHareketRepository)
        {
            _stokHareketRepository = stokHareketRepository;
        }

        [HttpGet]
        public async Task<IActionResult> StokHareketList()
        {
            var values = await _stokHareketRepository.GetAllStokHareketAsync();
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStokHareket(int id)
        {
            var value = await _stokHareketRepository.GetStokHareket(id);
            return Ok(value);
        }
    }
}
