using Krusty_Arcade.Models.Sudoku;
using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers.Sudoku
{
    public class SudokuController : Controller
    {
        public SudokuController(SudokuAI ai)
        {
            this.ai = ai;

            if (SudokuModel.cellBoard[0, 0] is null)
                StartGame();
        }
        SudokuAI ai;
        SudokuModel sudoku = new SudokuModel();

        public IActionResult Index()
        {
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    try
                    {

                        ViewData[$"cell{i}{j}"] = SudokuModel.cellBoard[i, j].value == 0 ? "" : SudokuModel.cellBoard[i, j].value;
                        ViewData[$"cell{i}{j}Default"] = SudokuModel.cellBoard[i, j].isDefault;
                        ViewData[$"cell{i}{j}Hint"] = SudokuModel.cellBoard[i, j].isHint;
                    }
                    catch (Exception ex)
                    {

                        ViewData[$"cell{i}{j}"] = SudokuModel.board[i, j] == 0 ? "" : SudokuModel.board[i, j];
                        ViewData[$"cell{i}{j}Default"] = false;
                        ViewData[$"cell{i}{j}Hint"] = false;
                    }
                }
            }

            return View();
        }

        public IActionResult StartGame()
        {
            int spaces = 30;

            SudokuModel.board = sudoku.sudokuGenerator(spaces);
            SudokuModel.cellBoard = sudoku.generateCellBoard();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MakeMove(string coord)
        {
            string[] pos = coord.Split(',');

            int pos1 = int.Parse(pos[0]);
            int pos2 = int.Parse(pos[1]);


            sudoku.placeOrRemoveNumber(pos1, pos2);

            ViewData["win"] = sudoku.CheckWin();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SelectNumber(string selection)
        {
            SudokuModel.selectedNumber = int.Parse(selection);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Hint()
        {
            var (row, col, num) = await ai.placeNumberAsync(SudokuModel.cellBoard);

            if (num != 10)
            {
                SudokuModel.cellBoard[row, col].value = num;
                SudokuModel.cellBoard[row, col].isHint = true;
            }

            return RedirectToAction("Index");
        }
    }
}
