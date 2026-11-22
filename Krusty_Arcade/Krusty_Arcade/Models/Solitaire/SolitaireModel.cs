namespace Krusty_Arcade.Models.Solitaire
{
    public class SolitaireModel
    {
		internal class PCards
		{
			public string name;
			public bool seen;
			public PCards(string name, bool seen = false)
			{
				this.name = name;
				this.seen = seen;
			}
			public PCards()
			{

			}
		}

		internal class Cards
		{
			public List<PCards> pulledCards = new List<PCards>();
			public List<List<PCards>> rows = new List<List<PCards>>();
			public List<PCards> Hearts = new List<PCards>();
			public List<PCards> Diamonds = new List<PCards>();
			public List<PCards> Spades = new List<PCards>();
			public List<PCards> Troff = new List<PCards>();

			public void generateRows()
			{
				for (int i = 0; i < 7; i++)
				{
					rows.Add(new List<PCards>());
				}
			}
			public PCards pullCard()
			{
				string[] suits = { "H", "D", "S", "C" };
				string[] values = { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };
				Random rnd = new Random();

				if (pulledCards.Count == 52)
				{
					pulledCards.Clear();
				}

				string cardName;
				do
				{
					cardName = suits[rnd.Next(suits.Length)] + values[rnd.Next(values.Length)];
				}

				while (pulledCards.Any(c => c.name == cardName));

				PCards card = new PCards(cardName);
				pulledCards.Add(card);
				return card;

			}

			public int OsztasFuggveny(string card)
			{
				string value = card.Substring(1);
				switch (value)
				{
					case "Ace":
						return 1;
					case "Jack":
						return 11;
					case "Queen":
						return 12;
					case "King":
						return 13;
					default:
						return int.Parse(value);
				}
			}

			public void Osztas()
			{

				generateRows();

				pulledCards.Clear();
				for (int i = 0; i < 7; i++)
				{
					rows[i].Clear();

				}
				for (int i = 0; i < 7; i++)
				{
					for (int j = 0; j <= i; j++)
					{
						PCards card = pullCard();
						if (j == i) card.seen = true;
						rows[i].Add(card);
					}
				}
				while (pulledCards.Count < 52)
				{
					pullCard();
				}
			}

			public bool Hasonlit(List<PCards> r1, List<PCards> r2)
			{
				if (r1.Count == 0)
				{
					return false;
				}
				if (r2.Count == 0 && OsztasFuggveny(r1[0].name) == 13)
				{
					return true;
				}
				string s1 = r1[0].name.Substring(0, 1);
				string s2 = r2[0].name.Substring(0, 1);

				bool sb1 = false;
				bool sb2 = false;

				if (s1 == "H" || s1 == "D")
				{
					sb1 = true;
				}
				if (s2 == "H" || s2 == "D")
				{
					sb2 = true;
				}

				if (sb1 != sb2)
				{
					if (OsztasFuggveny(r1[0].name) == OsztasFuggveny(r2[0].name) - 1)
					{
						return true;
					}
				}

				return false;
			}


			public void Move(List<PCards> r1, List<PCards> r2)
			{
				if (r2.Count >= 12)
				{
					Console.WriteLine("A lista már tele van");
				}
				if (OsztasFuggveny(r1[0].name) == 1)
				{
					string suit = r1[0].name.Substring(0, 1);
					switch (suit)
					{
						case "H":
							Hearts.Add(r1[0]);
							break;
						case "D":
							Diamonds.Add(r1[0]);
							break;
						case "S":
							Spades.Add(r1[0]);
							break;
						case "C":
							Troff.Add(r1[0]);
							break;
					}
				}
				if (Hasonlit(r1, r2))
				{
					r2.Insert(0, r1[0]);
					r1.RemoveAt(0);

					if (r1.Count > 0)
					{
						r1[0].seen = true;
					}
				}
				else
				{
					Console.WriteLine("Nem lehet átrakni az elemet");

				}
			}

		}
	}
}
