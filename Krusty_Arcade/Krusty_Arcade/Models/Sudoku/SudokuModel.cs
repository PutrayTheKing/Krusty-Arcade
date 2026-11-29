using System.ComponentModel;
using System.Drawing;

namespace Krusty_Arcade.Models.Sudoku
{
    public class SudokuModel
    {
        static int size = 9;
        int[,] board = new int[size, size];
        Cell[,] cellBoard = new Cell[size, size];
        int startingNumbers = 35;
        int selectedNumber = 0;
        Random rnd = new Random();

        bool isValid(int row, int col, int num)
        {
            for (int i = 0; i < size; i++)
            {
                if (board[row, i] == num || board[i, col] == num)
                    return false;
            }

            int boxStartRow = (row / 3) * 3;
            int boxStartCol = (col / 3) * 3;

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (board[boxStartRow + r, boxStartCol + c] == num)
                        return false;
                }
            }

            return true;
        }

        bool generateBoard()
        {
            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    if (board[row, col] == 0)
                    {
                        int[] numbers = Enumerable.Range(1, 9).OrderBy(_ => rnd.Next()).ToArray();

                        foreach (int num in numbers)
                        {
                            if (isValid(row, col, num))
                            {
                                board[row, col] = num;

                                if (generateBoard())
                                    return true;

                                board[row, col] = 0;
                            }
                        }

                        return false;
                    }
                }
            }

            return true;
        }

        void removeNumbers()
        {
            startingNumbers = Math.Clamp(startingNumbers, 17, 81);
            int cellsToRemove = (size * size) - startingNumbers;

            var positions = Enumerable.Range(0, size * size)
                .OrderBy(_ => rnd.Next())
                .ToList();

            foreach (int pos in positions)
            {
                if (cellsToRemove <= 0)
                    break;

                int row = pos / size;
                int col = pos % size;
                int backup = board[row, col];

                board[row, col] = 0;

                if (countSolutions(limit: 2) == 1)
                {
                    cellsToRemove--;
                }
                else
                {
                    board[row, col] = backup;
                }
            }
        }

        int countSolutions(int limit)
        {
            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    if (board[row, col] == 0)
                    {
                        int count = 0;
                        for (int num = 1; num <= 9; num++)
                        {
                            if (isValid(row, col, num))
                            {
                                board[row, col] = num;
                                count += countSolutions(limit - count);
                                board[row, col] = 0;

                                if (count >= limit)
                                    return count;
                            }
                        }
                        return count;
                    }
                }
            }

            return 1; 
        }

        void generateCellBoard()
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    cellBoard[i, j] = new Cell(true, board[i,j]);
                }
            }
        }

        void placeOrRemoveNumber(int row, int col)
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

    }
}
