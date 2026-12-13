using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace Krusty_Arcade.Models.Sudoku
{
    public class SudokuAI
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public SudokuAI(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["Gemini:ApiKey"] ?? "";
        }

        public async Task<(int row, int col, int value)> placeNumberAsync(Cell[,] board)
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

                var m = Regex.Match(text, @"\b([0-8])\s*,\s*([0-8])\s*,\s*([1-9])\b");
                if (m.Success)
                {
                    int r = int.Parse(m.Groups[1].Value);
                    int c = int.Parse(m.Groups[2].Value);
                    int v = int.Parse(m.Groups[3].Value);

                    if (r < 9 && c < 9 && (v >= 0 && v <= 9) && board[r, c].value == 0)
                        return (r, c, v);
                }
            }
            catch (Exception ex)
            {

            }

            return (9, 9, 10);
        }

        private static string BuildPrompt(Cell[,] board)
        {
            bool[,] defaultCells = new bool[9, 9];
            int[,] cellValues = new int[9, 9];

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    defaultCells[i, j] = board[i, j].isDefault;
                    cellValues[i, j] = board[i, j].value;
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine("I'm playing sudoku");

            sb.AppendLine("These are the values on the board:");
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    sb.Append($"{board[i, j].value} ");
                }
                sb.AppendLine();
            }

            sb.AppendLine("These values represent if the cells were filled by default (true means they were generated with the puzzle, and they can not be changed):");
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    sb.Append($"{board[i, j].isDefault} ");
                }
                sb.AppendLine();
            }

            sb.AppendLine("The board (row 0 is the top, column 0 is the left, 0 means empty):");
            sb.AppendLine("Play a move understadable by basic logic. Reply with ONLY the row, column and played number as: row, col (for example: 7, 1, 9).");
            sb.AppendLine("This move would place the number 9 into board[7, 1], so the 8th row, 2nd coloumn.");

            return sb.ToString();
        }
    }
}
