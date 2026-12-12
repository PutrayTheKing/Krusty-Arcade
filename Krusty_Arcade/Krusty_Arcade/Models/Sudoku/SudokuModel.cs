using System.ComponentModel;
using System.Drawing;

namespace Krusty_Arcade.Models.Sudoku
{
    public class SudokuModel
    {
        static int size = 9;
        public static int[,] board = new int[size, size];
        public static Cell[,] cellBoard = new Cell[size, size];
        public static int selectedNumber = 0;

        static void fillBox(int[,] grid, int row, int col)
        {
            Random rand = new Random();
            int num;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    do
                    {
                        num = rand.Next(1, 10);
                    }
                    while (!unUsedInBox(grid, row, col, num));

                    grid[row + i, col + j] = num;
                }
            }
        }

        static bool unUsedInBox(int[,] grid, int rowStart, int colStart, int num)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (grid[rowStart + i, colStart + j] == num)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        static bool unUsedInRow(int[,] grid, int i, int num)
        {
            for (int j = 0; j < 9; j++)
            {
                if (grid[i, j] == num)
                {
                    return false;
                }
            }
            return true;
        }

        static bool unUsedInCol(int[,] grid, int j, int num)
        {
            for (int i = 0; i < 9; i++)
            {
                if (grid[i, j] == num)
                {
                    return false;
                }
            }
            return true;
        }

        static bool checkIfSafe(int[,] grid, int i, int j, int num)
        {
            return (unUsedInRow(grid, i, num) && unUsedInCol(grid, j, num) &&
                    unUsedInBox(grid, i - i % 3, j - j % 3, num));
        }

        static void fillDiagonal(int[,] grid)
        {
            for (int i = 0; i < 9; i += 3)
            {
                fillBox(grid, i, i);
            }
        }

        static bool fillRemaining(int[,] grid, int i, int j)
        {
            if (i == 9)
            {
                return true;
            }
            if (j == 9)
            {
                return fillRemaining(grid, i + 1, 0);
            }
            if (grid[i, j] != 0)
            {
                return fillRemaining(grid, i, j + 1);
            }
            for (int num = 1; num <= 9; num++)
            {
                if (checkIfSafe(grid, i, j, num))
                {
                    grid[i, j] = num;
                    if (fillRemaining(grid, i, j + 1))
                    {
                        return true;
                    }
                    grid[i, j] = 0;
                }
            }
            return false;
        }

        static void removeKDigits(int[,] grid, int k)
        {
            Random rand = new Random();
            while (k > 0)
            {
                int cellId = rand.Next(81);
                int i = cellId / 9;
                int j = cellId % 9;
                if (grid[i, j] != 0)
                {
                    grid[i, j] = 0;
                    k--;
                }
            }
        }

        public int[,] sudokuGenerator(int k)
        {
            int[,] grid = new int[9, 9];
            fillDiagonal(grid);
            fillRemaining(grid, 0, 0);
            removeKDigits(grid, k);
            return grid;
        }

        static bool unUsedInCellBox(Cell[,] grid, int rowStart, int colStart, int num)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (grid[rowStart + i, colStart + j].value == num)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        static bool unUsedInCellRow(Cell[,] grid, int i, int num)
        {
            for (int j = 0; j < 9; j++)
            {
                if (grid[i, j].value == num)
                {
                    return false;
                }
            }
            return true;
        }

        static bool unUsedInCellCol(Cell[,] grid, int j, int num)
        {
            for (int i = 0; i < 9; i++)
            {
                if (grid[i, j].value == num)
                {
                    return false;
                }
            }
            return true;
        }

        static bool checkIfCellSafe(Cell[,] grid, int i, int j, int num)
        {
            return (unUsedInCellRow(grid, i, num) && unUsedInCellCol(grid, j, num) &&
                    unUsedInCellBox(grid, i - i % 3, j - j % 3, num));
        }

        public Cell[,] generateCellBoard()
        {
            Cell[,] temp = new Cell[size, size];

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (board[i, j] == 0)
                    {
                        temp[i, j] = new Cell(board[i, j], false);
                    }
                    else
                    {
                        temp[i, j] = new Cell(board[i, j], true);
                    }
                }
            }

            return temp;
        }

        public void placeOrRemoveNumber(int row, int col)
        {
            try
            {
                if (!cellBoard[row, col].isDefault)
                {
                    if (cellBoard[row, col].value != selectedNumber)
                    {
                        cellBoard[row, col].value = selectedNumber;
                    }
                    else
                    {
                        cellBoard[row, col].value = 0;
                    }
                }
            }
            catch (Exception ex) { }
        }

       
    }
}
