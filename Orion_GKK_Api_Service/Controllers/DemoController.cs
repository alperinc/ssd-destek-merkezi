using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Orion_GKK_Api_Service.Middleware;

namespace Orion_GKK_Api_Service.Controllers
{
    /// <summary>
    /// Arayüz ve veri hazırlayıcı, bağlandıkları API'nin demo modunda olduğunu buradan doğrular.
    /// Veritabanı adı gibi ayrıntı döndürmez.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        private readonly DemoAyarlari _ayar;

        public DemoController(IOptions<DemoAyarlari> ayar) => _ayar = ayar.Value;

        [HttpGet("durum")]
        public IActionResult Durum() => Ok(new { demo = _ayar.Enabled, hazirlik = _ayar.HazirlikModu });
    }
}
