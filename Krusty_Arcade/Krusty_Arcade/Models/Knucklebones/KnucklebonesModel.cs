using System.Text.Json.Serialization;

namespace Krusty_Arcade.Models.Knucklebones
{
    public class KnucklebonesModel
    {
        public int[] PlayerBoard { get; set; } = new int[9];
        public int[] EnemyBoard { get; set; } = new int[9];

        public int? RolledDie { get; set; }
        public bool IsPlayerTurn { get; set; } = true;
        public string? StatusMessage { get; set; }
        public string? LastMatchSummary { get; set; }

        [JsonIgnore]
        public int PlayerScore => CalculateTotalScore(ToGrid(PlayerBoard));

        [JsonIgnore]
        public int EnemyScore => CalculateTotalScore(ToGrid(EnemyBoard));

        public static int[,] ToGrid(int[] flat)
        {
            var grid = new int[3, 3];
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    grid[r, c] = flat[r * 3 + c];
                }
            }
            return grid;
        }

        public static int[] FromGrid(int[,] grid)
        {
            var flat = new int[9];
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    flat[r * 3 + c] = grid[r, c];
                }
            }
            return flat;
        }

        public int GetRowScoreForPlayer(int rowIndex)
        {
            int[] row = { PlayerBoard[rowIndex * 3], PlayerBoard[rowIndex * 3 + 1], PlayerBoard[rowIndex * 3 + 2] };
            return CalculateRowScore(row);
        }

        public int GetRowScoreForEnemy(int rowIndex)
        {
            int[] row = { EnemyBoard[rowIndex * 3], EnemyBoard[rowIndex * 3 + 1], EnemyBoard[rowIndex * 3 + 2] };
            return CalculateRowScore(row);
        }

        public static int CalculateRowScore(int[] row)
        {
            int total = 0;
            for (int i = 0; i < row.Length; i++)
            {
                int val = row[i];
                if (val == 0) continue;

                int countInRow = 0;
                for (int j = 0; j < row.Length; j++)
                {
                    if (row[j] == val) countInRow++;
                }

                total += val * countInRow;
            }
            return total;
        }

        public static int CalculateTotalScore(int[,] board)
        {
            int sum = 0;
            for (int r = 0; r < 3; r++)
            {
                int[] row = { board[r, 0], board[r, 1], board[r, 2] };
                sum += CalculateRowScore(row);
            }
            return sum;
        }
    }
}
