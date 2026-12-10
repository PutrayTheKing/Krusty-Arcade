using Krusty_Arcade.Models.Tictactoe;
using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Tictactoe
{
    public class TictactoeController : Controller
    {
        private static TictactoeModel game = new TictactoeModel();
        private readonly LlmPlayer _ai;
        public TictactoeController(LlmPlayer ai)
        {
            _ai = ai;
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}
