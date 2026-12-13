using Krusty_Arcade.Models.Solitaire;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Krusty_Arcade.Controllers.Solitaire
{
	public class SolitaireController : Controller
	{
		private const string SessionKey = "SolitaireGame";
		private readonly SoliAI _ai;
		public SolitaireController(SoliAI ai)
		{
			_ai = ai;
		}

		private SolitaireModel.Cards GetGame()
		{
			var json = HttpContext.Session.GetString(SessionKey);
			if (!string.IsNullOrEmpty(json))
			{
				var saved = JsonSerializer.Deserialize<SolitaireModel.Cards>(json);
				if (saved != null) return saved;
			}

			var newGame = new SolitaireModel.Cards();
			newGame.Osztas();
			SaveGame(newGame);
			return newGame;
		}

		private void SaveGame(SolitaireModel.Cards game)
		{
			HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(game));
		}

		private object BuildStateResponse(SolitaireModel.Cards game, bool moved = false)
		{
			return new
			{
				rows = game.rows,
				talonCount = game.pulledCards.Count,
				drawnCard = (game.pulledCards.Count > 0 && game.pulledCards[0].seen)
					? game.pulledCards[0]
					: null,
				hearts = game.Hearts,
				diamonds = game.Diamonds,
				spades = game.Spades,
				troff = game.Troff,
				moved,
				won = game.IsGameWon()
			};
		}

		private static string BuildSolitairePrompt(SolitaireModel.Cards game)
		{
			var sb = new StringBuilder();
			sb.AppendLine("We are playing Klondike Solitaire. The player needs a hint for their next best move.");
			sb.AppendLine("Card notation: H=Hearts, D=Diamonds (Red), S=Spades, C=Clubs (Black).");
			sb.AppendLine("In each column, cards are listed from TOP (playable) to BOTTOM (covered cards are marked as '?').");
			sb.AppendLine();

			for (int i = 0; i < game.rows.Count; i++)
			{
				if (game.rows[i].Count == 0)
				{
					sb.AppendLine($"Column {i + 1}: empty");
				}
				else
				{
					var cardsText = game.rows[i].Select(c => c.seen ? c.name : "?");
					sb.AppendLine($"Column {i + 1}: {string.Join(", ", cardsText)}");
				}
			}

			sb.AppendLine();

			if (game.pulledCards.Count > 0 && game.pulledCards[0].seen)
			{
				sb.AppendLine($"Drawn talon card (playable): {game.pulledCards[0].name} (remaining in talon: {game.pulledCards.Count})");
			}
			else
			{
				sb.AppendLine($"Drawn talon card: none (remaining face-down in talon: {game.pulledCards.Count})");
			}

			sb.AppendLine("Foundation piles (top card):");
			sb.AppendLine($"- Hearts (H): {(game.Hearts.Count > 0 ? game.Hearts[^1].name : "empty")}");
			sb.AppendLine($"- Diamonds (D): {(game.Diamonds.Count > 0 ? game.Diamonds[^1].name : "empty")}");
			sb.AppendLine($"- Spades (S): {(game.Spades.Count > 0 ? game.Spades[^1].name : "empty")}");
			sb.AppendLine($"- Clubs (C): {(game.Troff.Count > 0 ? game.Troff[^1].name : "empty")}");

			sb.AppendLine();
			sb.AppendLine("Rules reminder: Columns build down in alternating colors (e.g. red 6 on black 7). Only a King can go on an empty column. Foundations build up from Ace to King by suit.");
			sb.AppendLine("Give ONE short, helpful hint in Hungarian (1-2 sentences max) telling the player the single best move right now. If no board move is possible, tell them to draw from the talon. Reply ONLY with the Hungarian hint text.");

			return sb.ToString();
		}

		[HttpGet]
		public IActionResult Index()
		{
			var game = new SolitaireModel.Cards();
			game.Osztas();
			SaveGame(game);
			return View();
		}

		[HttpGet]
		public IActionResult GetState()
		{
			var game = GetGame();
			return Json(BuildStateResponse(game));
		}

		[HttpGet]
		public async Task<IActionResult> GetHint()
		{
			try
			{
				var game = GetGame();
				string prompt = BuildSolitairePrompt(game);
				string hint = await _ai.GetHintAsync(prompt);
				return Json(new { hint = hint.Trim() });
			}
			catch (HttpRequestException ex)
			{
				return Json(new { hint = $"AI API hiba: {ex.Message}" });
			}
		}

		[HttpPost]
		public IActionResult ClickCard(string cardName)
		{
			var game = GetGame();


			SolitaireModel.PCards? clicked = game.rows.SelectMany(r => r).FirstOrDefault(c => c.name == cardName);

			bool moved = false;
			if (clicked != null)
			{
				moved = game.cardClick(clicked);
				SaveGame(game);
			}

			return Json(BuildStateResponse(game, moved));
		}

		[HttpPost]
		public IActionResult DrawTalon()
		{
			var game = GetGame();
			game.NextTalonCard();
			SaveGame(game);
			return Json(BuildStateResponse(game, true));
		}

		[HttpPost]
		public IActionResult PlayTalon()
		{
			var game = GetGame();
			bool moved = game.PlayTalonCard();
			SaveGame(game);
			return Json(BuildStateResponse(game, moved));
		}


	}
}