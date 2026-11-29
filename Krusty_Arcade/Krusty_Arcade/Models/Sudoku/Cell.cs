namespace Krusty_Arcade.Models.Sudoku
{
    public class Cell
    {
        public bool isDefault = false;
        public int value = 0;

        public Cell(bool isDefault, int value)
        {
            this.isDefault = isDefault;
            this.value = value;
        }
    }
}
