namespace Krusty_Arcade.Models.Knucklebones
{
    public class KnucklebonesModel
    {
        int playerScore;
        int enemyScore;
        int[,] playerGameSpace = new int[3, 3];
        int[,] enemyGameSpace = new int[3, 3];

        // Resets both 3x3 boards, clears scores, and starts a fresh round automatically
        void ResetGameState()
        {

        }

        int Roll()
        {
            return Random.Shared.Next(1, 7);
        }

        // Advances the turn to the opposing player or opponent AI
        void SwitchTurn()
        {

        }

        // Checks if either player's 3x3 board is completely full to trigger game over
        bool IsBoardFull(int[,] board)
        {

        }

        // Evaluates final scores, records the winner, and calls ResetGameState() for the next match
        MatchResult EndGame()
        {

        }


        // --- Board Placement & Row Combat Mechanics ---

                // Validates whether a die can be placed into the chosen row index (0 to 2)
        bool CanPlaceDieInRow(int[,] board, int rowIndex)
        {
            
        }

        // Places the rolled die into the next open slot in the selected row
        void PlaceDieInRow(int[,] board, int rowIndex, int dieValue)
        {

        }

        // Removes all dice matching dieValue from the opponent's matching row
        int DestroyMatchingOpponentDiceInRow(int[,] opponentBoard, int rowIndex, int dieValue)
        {

        }

        // Compacts remaining dice along a row after opponent dice are destroyed
        void CompactRow(int[,] board, int rowIndex)
        {

        }

        int CalculateRowScore(int[] row)
        {
            int sum = 0;
            foreach (int score in row)
            {
                sum += score;
            }
            return sum;
        }

        // Sums all three row scores to return a player's total board score
        int CalculateTotalScore(int[,] board)
        {

        }


        // --- Opponent AI ---

                // Chooses the best row (0 to 2) for the AI based on destroying opponent dice or maximizing own score
        int ChooseAiRow(int[,] aiBoard, int[,] playerBoard, int rolledDie)
        {

        }
    }
}
