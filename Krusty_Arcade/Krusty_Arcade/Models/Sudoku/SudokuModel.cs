namespace Krusty_Arcade.Models.Sudoku
{
    public class SudokuModel
    {
        int[,] board = new int[9, 9];

        bool isRowVaild(int rowNum)
        {
            List<int> currentRow = new List<int>();

            for (int i = 0; i < 9; i++)
            {
                int item = board[rowNum, i];

                if (currentRow.Contains(item))
                    return false;

                currentRow.Add(item);
            }

            return true;
        }

        bool isColoumnValid(int ColoumnNum)
        {
            List<int> currentColoumn = new List<int>();

            for (int i = 0; i < 9; i++)
            {
                int item = board[i, ColoumnNum];

                if (currentColoumn.Contains(item))
                    return false;

                currentColoumn.Add(item);
            }

            return true;
        }

        bool isSquareValid(int squareRow, int squareColoumn)
        {
            List<int> currentSquare = new List<int>();

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int item = board[(squareRow * 3) + i, (squareColoumn * 3) + j];

                    if (currentSquare.Contains(item))
                        return false;

                    currentSquare.Add(item);
                }
            }

            return true;
        }

        bool isFullBoardValid()
        {
            bool valid = true;

            for (int i = 0; i < 9; i++)
            {
                if (!isRowVaild(i) || !isColoumnValid(i))
                    valid = false;
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (!isSquareValid(i, j))
                        valid = false;
                }
            }

            return valid;
        }        

        void generateFullBoard()
        {
            Random rnd = new Random();

            while(!isFullBoardValid())
            {
                for(int i = 0; i < 9; i++)
                {
                    List<int> currentRow = new List<int>();

                    for (int j = 0; j < 9; j++)
                    {
                        int rand = rnd.Next(0, 10);

                        while(currentRow.Contains(rand))
                        {
                            rand = rnd.Next(0, 10);
                        }
                        
                        board[i, j] = rand;
                    }
                }
            }
        }
    }
}
