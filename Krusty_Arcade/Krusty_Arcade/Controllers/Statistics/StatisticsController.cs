using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Statistics
{
    public class StatisticsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
