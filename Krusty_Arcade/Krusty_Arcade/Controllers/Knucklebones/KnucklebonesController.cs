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

        // Initializes a match if none is active and renders the HTML view with the current game model
        //IActionResult Index()
        {}

        //// Rolls a die for the active turn via a form POST and re-renders the view
        //IActionResult RollDiceAction()

        //// Processes a row placement, ends and resets the match if full, runs AI if needed, and re-renders the view
        //IActionResult PlaceDieAction(int rowIndex)
    }
}
