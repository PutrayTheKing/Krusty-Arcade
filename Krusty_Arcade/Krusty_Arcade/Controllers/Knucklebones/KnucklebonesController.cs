using System.Text.Json;
using Krusty_Arcade.Models.Knucklebones;
using Microsoft.AspNetCore.Mvc;

namespace Krusty_Arcade.Controllers
{
    public class KnucklebonesController : Controller
    {
        private const string StateKey = "KnucklebonesState";

        [HttpGet]
        public IActionResult Index()
        {
            var model = LoadOrCreateModel();
            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RollAction()
        {
            var model = LoadOrCreateModel();

            if (!model.RolledDie.HasValue)
            {
                model.RolledDie = RollDie();
                model.StatusMessage = $"You rolled {model.RolledDie}. Selekt a row.";
            }

            SaveModel(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceDieAction(int rowIndex)
        {
            var model = LoadOrCreateModel();

            if (!model.RolledDie.HasValue || rowIndex < 0 || rowIndex > 2)
            {
                SaveModel(model);
                return RedirectToAction(nameof(Index));
            }

            int dieValue = model.RolledDie.Value;
            int[,] playerGrid = KnucklebonesModel.ToGrid(model.PlayerBoard);
            int[,] enemyGrid = KnucklebonesModel.ToGrid(model.EnemyBoard);

            if (!CanPlaceDieInRow(playerGrid, rowIndex))
            {
                model.StatusMessage = $"Row {rowIndex + 1} is full. Pikk another row.";
                SaveModel(model);
                return RedirectToAction(nameof(Index));
            }

            // Player turn
            PlaceDieInRow(playerGrid, rowIndex, dieValue);
            int destroyedByPlayer = DestroyMatchingOpponentDiceInRow(enemyGrid, rowIndex, dieValue);
            if (destroyedByPlayer > 0)
            {
                CompactRow(enemyGrid, rowIndex);
            }

            model.RolledDie = null;
            model.PlayerBoard = KnucklebonesModel.FromGrid(playerGrid);
            model.EnemyBoard = KnucklebonesModel.FromGrid(enemyGrid);

            if (IsBoardFull(playerGrid) || IsBoardFull(enemyGrid))
            {
                model.LastMatchSummary = EndGame(model);
                ResetGameState(model);
                SaveModel(model);
                return RedirectToAction(nameof(Index));
            }

            // Enemy AI turn
            SwitchTurn(model, toPlayer: false);
            int aiDie = RollDie();
            int aiRow = ChooseAiRow(enemyGrid, playerGrid, aiDie);

            if (aiRow >= 0)
            {
                PlaceDieInRow(enemyGrid, aiRow, aiDie);
                int destroyedByEnemy = DestroyMatchingOpponentDiceInRow(playerGrid, aiRow, aiDie);
                if (destroyedByEnemy > 0)
                {
                    CompactRow(playerGrid, aiRow);
                }
            }

            model.PlayerBoard = KnucklebonesModel.FromGrid(playerGrid);
            model.EnemyBoard = KnucklebonesModel.FromGrid(enemyGrid);
            model.StatusMessage = $"Enemy rolled {aiDie} and played row {aiRow + 1}. Roll your die!";
            SwitchTurn(model, toPlayer: true);

            if (IsBoardFull(playerGrid) || IsBoardFull(enemyGrid))
            {
                model.LastMatchSummary = EndGame(model);
                ResetGameState(model);
            }

            SaveModel(model);
            return RedirectToAction(nameof(Index));
        }

        private void ResetGameState(KnucklebonesModel model)
        {
            model.PlayerBoard = new int[9];
            model.EnemyBoard = new int[9];
            model.RolledDie = null;
            model.IsPlayerTurn = true;
            model.StatusMessage = "New match. Roll your die!";
        }

        private int RollDie()
        {
            return Random.Shared.Next(1, 7);
        }

        private void SwitchTurn(KnucklebonesModel model, bool toPlayer)
        {
            model.IsPlayerTurn = toPlayer;
        }

        private bool IsBoardFull(int[,] board)
        {
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (board[r, c] == 0)
                        return false;
                }
            }
            return true;
        }

        private string EndGame(KnucklebonesModel model)
        {
            int pScore = model.PlayerScore;
            int eScore = model.EnemyScore;

            if (pScore > eScore)
                return $"Previous match: You won ({pScore} - {eScore}).";
            if (eScore > pScore)
                return $"Previous match: Enemy won ({eScore} - {pScore}).";
            return $"Previous match: Draw ({pScore} - {eScore}).";
        }

        private bool CanPlaceDieInRow(int[,] board, int rowIndex)
        {
            for (int c = 0; c < 3; c++)
            {
                if (board[rowIndex, c] == 0)
                    return true;
            }
            return false;
        }

        private void PlaceDieInRow(int[,] board, int rowIndex, int dieValue)
        {
            for (int c = 0; c < 3; c++)
            {
                if (board[rowIndex, c] == 0)
                {
                    board[rowIndex, c] = dieValue;
                    return;
                }
            }
        }

        private int DestroyMatchingOpponentDiceInRow(int[,] opponentBoard, int rowIndex, int dieValue)
        {
            int removedCount = 0;
            for (int c = 0; c < 3; c++)
            {
                if (opponentBoard[rowIndex, c] == dieValue)
                {
                    opponentBoard[rowIndex, c] = 0;
                    removedCount++;
                }
            }
            return removedCount;
        }

        private void CompactRow(int[,] board, int rowIndex)
        {
            int[] compacted = new int[3];
            int writeIndex = 0;

            for (int c = 0; c < 3; c++)
            {
                if (board[rowIndex, c] != 0)
                {
                    compacted[writeIndex++] = board[rowIndex, c];
                }
            }

            for (int c = 0; c < 3; c++)
            {
                board[rowIndex, c] = compacted[c];
            }
        }

        private int ChooseAiRow(int[,] aiBoard, int[,] playerBoard, int rolledDie)
        {
            int bestRow = -1;
            int bestScoreSwing = int.MinValue;

            for (int row = 0; row < 3; row++)
            {
                if (!CanPlaceDieInRow(aiBoard, row))
                    continue;

                int[] aiRowBefore = GetRow(aiBoard, row);
                int[] aiRowAfter = SimulatePlaceDie(aiRowBefore, rolledDie);
                int aiGain = KnucklebonesModel.CalculateRowScore(aiRowAfter) - KnucklebonesModel.CalculateRowScore(aiRowBefore);

                int[] playerRowBefore = GetRow(playerBoard, row);
                int[] playerRowAfter = SimulateDestroyDice(playerRowBefore, rolledDie);
                int playerLoss = KnucklebonesModel.CalculateRowScore(playerRowBefore) - KnucklebonesModel.CalculateRowScore(playerRowAfter);

                int totalSwing = aiGain + playerLoss;
                if (totalSwing > bestScoreSwing)
                {
                    bestScoreSwing = totalSwing;
                    bestRow = row;
                }
            }

            return bestRow;
        }

        private int[] GetRow(int[,] board, int rowIndex)
        {
            return new[] { board[rowIndex, 0], board[rowIndex, 1], board[rowIndex, 2] };
        }

        private int[] SimulatePlaceDie(int[] row, int dieValue)
        {
            int[] copy = (int[])row.Clone();
            for (int i = 0; i < 3; i++)
            {
                if (copy[i] == 0)
                {
                    copy[i] = dieValue;
                    break;
                }
            }
            return copy;
        }

        private int[] SimulateDestroyDice(int[] row, int dieValue)
        {
            int[] compacted = new int[3];
            int writeIndex = 0;
            for (int i = 0; i < 3; i++)
            {
                if (row[i] != 0 && row[i] != dieValue)
                {
                    compacted[writeIndex++] = row[i];
                }
            }
            return compacted;
        }

        private KnucklebonesModel LoadOrCreateModel()
        {
            if (TempData[StateKey] is string json && !string.IsNullOrWhiteSpace(json))
            {
                var restored = JsonSerializer.Deserialize<KnucklebonesModel>(json);
                if (restored != null)
                {
                    return restored;
                }
            }

            var fresh = new KnucklebonesModel();
            ResetGameState(fresh);
            return fresh;
        }

        private void SaveModel(KnucklebonesModel model)
        {
            TempData[StateKey] = JsonSerializer.Serialize(model);
        }
    }
}