using Microsoft.AspNetCore.Mvc;

namespace Orion_GKK_UI.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
