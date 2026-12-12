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

        public async Task<IActionResult> MakeAMove1()
        {
            await PlayTurn(0, 0);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeAMove2()
        {
            await PlayTurn(0, 1);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeAMove3()
        {
            await PlayTurn(0, 2);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeAMove4()
        {
            await PlayTurn(1, 0);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeAMove5()
        {
            await PlayTurn(1, 1);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeAMove6()
        {
            await PlayTurn(1, 2);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> MakeAMove7()
        {
            await PlayTurn(2, 0);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeAMove8()
        {
            await PlayTurn(2, 1);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeAMove9()
        {
            await PlayTurn(2, 2);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ResetGame()
        {
            game.ResetGame();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> NewGame()
        {
            game.NewGame();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index()
        {
            ViewData["PlayerScore"] = game.PlayerScore;
            ViewData["EnemyScore"] = game.EnemyScore;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    ViewData[$"cell{i}{j}"] = game.Board[i, j];
                }
            }
            ViewData["AiStatus"] = LlmPlayer.LastMoveSource;
            return View();
        }
        

        private async Task PlayTurn(int row, int col)
        {
            game.MakeMove(row, col);

            if (game.CurrentPlayer == 'O' && !game.IsGameOver)
            {
                var (aiRow, aiCol) = await _ai.GetMoveAsync(game.Board);
                game.MakeMove(aiRow, aiCol);
            }
        }



    }
}
