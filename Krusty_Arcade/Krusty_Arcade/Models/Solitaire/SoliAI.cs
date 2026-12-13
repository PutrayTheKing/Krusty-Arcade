using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Krusty_Arcade.Models.Solitaire
{
	public class SoliAI
	{
		private readonly HttpClient _httpClient;
		private readonly string _apiKey;
		private readonly string _model;

		public SoliAI(HttpClient httpClient, IConfiguration config)
		{
			_httpClient = httpClient;
			_apiKey = config["AI:ApiKey"] ?? "";
			_model = config["AI:Model"] ?? "gemini-2.5-flash";
		}

		public async Task<string> GetHintAsync(string prompt)
		{
			if (string.IsNullOrWhiteSpace(_apiKey))
			{
				return "Hiányzik a Gemini API-kulcs (AI:ApiKey).";
			}

			string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={Uri.EscapeDataString(_apiKey)}";

			var payload = new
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
				},
				generationConfig = new
				{
					temperature = 0.2
				}
			};

			using var content = new StringContent(
				JsonSerializer.Serialize(payload),
				Encoding.UTF8,
				"application/json"
			);

			using var response = await _httpClient.PostAsync(url, content);
			response.EnsureSuccessStatusCode();

			using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
			return doc.RootElement
				.GetProperty("candidates")[0]
				.GetProperty("content")
				.GetProperty("parts")[0]
				.GetProperty("text")
				.GetString() ?? "Nem sikerült tippet kérni a Geminitől.";
		}
	}
}
