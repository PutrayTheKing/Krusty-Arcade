using System.Text;
using System.Text.Json;

namespace Krusty_Arcade.Models.Solitaire
{
	public class SoliAI
	{
		private readonly HttpClient _http;
		private readonly string _apiKey;
		private readonly string _model;

		public SoliAI(HttpClient http, IConfiguration config)
		{
			_http = http;
			_apiKey = config["Gemini:ApiKey"] ?? "";
			_model = config["Gemini:Model"] ?? "gemini-3.5-flash-lite";
		}

		public async Task<string> GetHintAsync(string prompt)
		{
			if (string.IsNullOrWhiteSpace(_apiKey))
			{
				return "Hiányzik a Gemini API-kulcs (Gemini:ApiKey).";
			}

			var body = new
			{
				contents = new[]
				{
					new
					{
						parts = new[]
						{
							new { text = prompt }
						}
					}
				}
			};

			string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
			using var request = new HttpRequestMessage(HttpMethod.Post, url);
			request.Headers.Add("x-goog-api-key", _apiKey);
			request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

			using var response = await _http.SendAsync(request);
			string responseBody = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				throw new Exception($"{(int)response.StatusCode}: {responseBody}");
			}

			using var doc = JsonDocument.Parse(responseBody);
			string text = doc.RootElement
				.GetProperty("candidates")[0]
				.GetProperty("content")
				.GetProperty("parts")[0]
				.GetProperty("text").GetString() ?? "";

			return string.IsNullOrWhiteSpace(text)
				? "Nem sikerült tippet kérni az AI-tól."
				: text.Trim();
		}
	}
}