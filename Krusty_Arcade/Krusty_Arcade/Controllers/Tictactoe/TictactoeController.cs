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

        private async Task PlayTurn(int row, int col)
        {
            game.MakeAMove(row, col);

            if (game.CurrentPlayer == 'O' && !game.IsGameOver)
            {
                var (aiRow, aiCol) = await _ai.GetMoveAsync(game.Board);
                game.MakeAMove(aiRow, aiCol);
            }
        }

    }
}
