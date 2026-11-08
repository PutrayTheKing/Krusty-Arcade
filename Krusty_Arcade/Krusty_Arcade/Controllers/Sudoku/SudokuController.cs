using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Sudoku
{
    public class SudokuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
