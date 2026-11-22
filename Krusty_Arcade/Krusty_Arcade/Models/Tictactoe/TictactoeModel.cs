namespace Krusty_Arcade.Models.Tictactoe
{
    public class TictactoeModel
    {
        public char[,] Board { get; set; }
        public char CurrentPlayer { get; set; }
        public string message { get; set; }

        public TictactoeModel()
        {
            Board = new char[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Board[i, j] = ' ';
                }
            }

            CurrentPlayer = 'X';
            message = "Amőba | X játékos köre következik.";
        }

        public bool CheckWin()
        {
            for (int i = 0; i < 3; i++)
            {
                if ((Board[i, 0] == CurrentPlayer && Board[i, 1] == CurrentPlayer && Board[i, 2] == CurrentPlayer) || (Board[0, i] == CurrentPlayer && Board[1, i] == CurrentPlayer && Board[2, i] == CurrentPlayer))
                {
                    return true;
                }
            }

            if ((Board[0, 0] == CurrentPlayer && Board[1, 1] == CurrentPlayer && Board[2, 2] == CurrentPlayer) || (Board[0, 2] == CurrentPlayer && Board[1, 1] == CurrentPlayer && Board[2, 0] == CurrentPlayer))
            {
                return true;
            }
            return false;
        }

        public bool CheckDraw()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Board[i, j] == ' ')
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public bool isBoardFull()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Board[i, j] == ' ')
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public void MakeMove(int row, int col)
        {
            if (Board[row, col] == ' ')
            {
                Board[row, col] = CurrentPlayer;
                if (CheckWin())
                {
                    message = $"Amőba | {CurrentPlayer} játékos nyert!";
                }
                else if (CheckDraw())
                {
                    message = "Amőba | Döntetlen!";
                }
                else
                {
                    CurrentPlayer = (CurrentPlayer == 'X') ? 'O' : 'X';
                    message = $"Amőba | {CurrentPlayer} játékos köre következik.";
                }
            }
        }



        public void ResetGame()
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Board[i, j] = ' ';
                    }
                }
                CurrentPlayer = 'X';
                message = "Amőba | X játékos köre következik...";
            }


    }
}