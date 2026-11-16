using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Knucklebones
{
    public class KnucklebonesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RollAction()
        {
            return View("Index");
        }
    }
}
