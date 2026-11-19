using Microsoft.AspNetCore.Mvc;
using Krusty_Arcade.Models.Knucklebones;

namespace Krusty_Arcade.Controllers.Knucklebones
{
    public class KnucklebonesController : Controller
    {
        KnucklebonesModel model = new KnucklebonesModel();

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RollAction()
        {
            //var model = GetCurrentGameModel();
            int rollResult = model.Roll();

            TempData["RollResult"] = rollResult;
            return RedirectToAction("Index");
        }
    }
}
