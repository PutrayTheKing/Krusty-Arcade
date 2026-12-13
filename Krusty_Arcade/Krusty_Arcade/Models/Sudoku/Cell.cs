namespace Krusty_Arcade.Models.Sudoku
{
    public class Cell
    {
        public bool isDefault = false;
        public bool isHint = false;
        public int value = 0;

        public Cell(int value, bool isDefault)
        {
            this.isDefault = isDefault;
            this.value = value;
        }
    }
}
