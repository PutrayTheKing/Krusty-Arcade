using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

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

        public async Task<(int row, int col, int value)> GetMoveAsync(Cell[,] board)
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
                    "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent");
                request.Headers.Add("x-goog-api-key", _apiKey);
                request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

                var response = await _http.SendAsync(request);
                response.EnsureSuccessStatusCode();

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                string text = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text").GetString() ?? "";

                var m = Regex.Match(text, @"^\s*(\d)\s*,\s*(\d)\s*,\s*(\d)\s*$");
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

            return (0, 0, 0);
        }

        private static string BuildPrompt(Cell[,] board)
        {
            var sb = new StringBuilder();

            sb.AppendLine("Prompt");

            return sb.ToString();
        }
    }
}
