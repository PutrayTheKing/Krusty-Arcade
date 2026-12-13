using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Krusty_Arcade.Models.Tictactoe
{
    public class TictactoeModel
    {
        private const char EmptyCell = '\u00A0';

        public char[,] Board { get; set; }
        public char CurrentPlayer { get; set; }
        public string Message { get; set; }
        public int PlayerScore { get; set; }
        public int EnemyScore { get; set; }
        public bool IsGameOver { get; set; }

        public TictactoeModel()
        {
            Board = new char[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Board[i, j] = EmptyCell;
                }
            }

            CurrentPlayer = 'X';
            Message = "Amőba | X játékos köre következik.";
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
                    if (Board[i, j] == EmptyCell)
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
                    if (Board[i, j] == EmptyCell)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public void MakeMove(int row, int col)
        {
            if (CheckWin())
                ResetGame();
            else if (Board[row, col] == EmptyCell)
            {

                Board[row, col] = CurrentPlayer;
                if (CheckWin())
                {
                    Message = $"Amőba | {CurrentPlayer} játékos nyert!";
                    if (CurrentPlayer == 'X')
                        PlayerScore++;
                    else
                        EnemyScore++;
                }
                else if (CheckDraw())
                {
                    Message = "Amőba | Döntetlen!";
                }
                else
                {
                    CurrentPlayer = (CurrentPlayer == 'X') ? 'O' : 'X';
                    Message = $"Amőba | {CurrentPlayer} játékos köre következik.";
                }
            }
        }



        public void ResetGame()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Board[i, j] = EmptyCell;
                }
            }
            CurrentPlayer = 'X';
            Message = "Amőba | X játékos köre következik...";
        }

        public void NewGame()
        {
            ResetGame();
            PlayerScore = 0;
            EnemyScore = 0;
            IsGameOver = false;
        }
    }

    public class LlmPlayer
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        public static string LastMoveSource { get; private set; } = "";

        public LlmPlayer(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["Gemini:ApiKey"] ?? "";
        }

        private static string BuildPrompt(char[,] b)
        {
            var sb = new StringBuilder();
            sb.AppendLine("We are playing tic-tac-toe. You are O, the opponent is X.");
            sb.AppendLine("The board (row 0 is the top, column 0 is the left, '.' means empty):");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    sb.Append(char.IsWhiteSpace(b[i, j]) ? '.' : b[i, j]);
                sb.AppendLine();
            }

            var free = new List<string>();

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (char.IsWhiteSpace(b[i, j])) free.Add($"{i},{j}");
                }
            }

            sb.AppendLine("Free cells you may choose from: " + string.Join("  ", free));
            sb.AppendLine("Play the best move. Reply with ONLY the row and column as: row,col (for example: 1,1).");

            return sb.ToString();
        }

        private static (int, int) RandomMove(char[,] b)
        {

            var empty = new List<(int, int)>();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (char.IsWhiteSpace(b[i, j])) empty.Add((i, j));
            return empty[Random.Shared.Next(empty.Count)];
        }

        public async Task<(int row, int col)> GetMoveAsync(char[,] board)
        {
            try
            {
                var body = new
                {
                    contents = new[]
                     {
                        new { parts = new[] { new { text = BuildPrompt(board) } } }
                     }
                };


                var request = new HttpRequestMessage(HttpMethod.Post,
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent");
                request.Headers.Add("x-goog-api-key", _apiKey);
                request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

                var response = await _http.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    string errBody = await response.Content.ReadAsStringAsync();
                    throw new Exception($"{(int)response.StatusCode}: {errBody}");
                }

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                string text = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text").GetString() ?? "";

                var m = Regex.Match(text, @"(\d)\s*,\s*(\d)");
                if (m.Success)
                {
                    int r = int.Parse(m.Groups[1].Value);
                    int c = int.Parse(m.Groups[2].Value);
                    if (r < 3 && c < 3 && char.IsWhiteSpace(board[r, c]))
                    {
                        LastMoveSource = "Gemini AI";
                        return (r, c);
                    }
                }
            }
            catch (Exception ex)
            {
                LastMoveSource = $"Random Fallback ({ex.Message})";
                return RandomMove(board);
            }
            LastMoveSource = "Random Fallback (Gemini picked an invalid cell)";
            return RandomMove(board);

        }
    }
}