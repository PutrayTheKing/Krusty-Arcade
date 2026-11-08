using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Solitaire
{
    public class SolitaireController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
