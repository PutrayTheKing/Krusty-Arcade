using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Knucklebones
{
    public class KnucklebonesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
