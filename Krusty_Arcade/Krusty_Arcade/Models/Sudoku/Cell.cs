namespace Krusty_Arcade.Models.Sudoku
{
    public class Cell
    {
        bool isDefault = false;
        int value = 0;

        public Cell(bool isDefault, int value)
        {
            this.isDefault = isDefault;
            this.value = value;
        }
    }
}
