using Krusty_Arcade.Models.Solitaire;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Krusty_Arcade.Controllers.Solitaire
{
    public class SolitaireController : Controller
    {
		private const string SessionKey = "SolitaireGame";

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
