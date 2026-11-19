namespace Krusty_Arcade.Models.Knucklebones
{
    public class KnucklebonesModel
    {
        int playerScore;
        int enemyScore;
        int[,] playerGameSpace = new int[3, 3];
        int[,] enemyGameSpace = new int[3, 3];


        public int Roll()
        {
            return Random.Shared.Next(1, 7);
        }

        public int SumRowScore(int[] row)
        {
            int sum = 0;
            foreach (int score in row)
            {
                sum += score;
            }
            return sum;
        }
    }
}
