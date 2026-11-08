using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Tictactoe
{
    public class TictactoeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
