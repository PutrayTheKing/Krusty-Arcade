namespace Krusty_Arcade.Models.Knucklebones
{
    public class KnucklebonesModel
    {
        int playerPointCounter = 0;
        int enemyPointCounter = 0;

        public int Roll()
        {
            Random rnd = new Random();
            return rnd.Next(1, 7);
        }
    }
}
