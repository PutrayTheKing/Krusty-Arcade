using static Krusty_Arcade.Models.Solitaire.SolitaireModel;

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
				rows.Clear();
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
						if (j == 0)
						{
							card.seen = true;
						}
						rows[i].Add(card);
					}
				}
				while (pulledCards.Count < 52)
				{
					pullCard();
				}
				pulledCards.RemoveRange(0, 28);
			}

			public bool Hasonlit(PCards r1, List<PCards> r2)
			{

				if (r2.Count == 0)
				{
					if(OsztasFuggveny(r1.name) == 13)
					{
						return true;
					}
					return false;
				}
				string s1 = r1.name.Substring(0, 1);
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
					if (OsztasFuggveny(r1.name) == OsztasFuggveny(r2[0].name) - 1)
					{
						return true;
					}
				}

				return false;
			}

			public void whatSuit(PCards card)
			{
				
					string suit = card.name.Substring(0, 1);
					switch (suit)
					{
						case "H":
							Hearts.Add(card);
							break;
						case "D":
							Diamonds.Add(card);
							break;
						case "S":
							Spades.Add(card);
							break;
						case "C":
							Troff.Add(card);
							break;
					}
				
			}

			public bool Move(PCards r1, List<PCards> r1list, List<PCards> r2)
			{
				if (OsztasFuggveny(r1.name) == 1)
				{
					whatSuit(r1);
					r1list.Remove(r1);
					if (r1list.Count > 0)
					{
						r1list[0].seen = true;
					}
					return true;
				}
				else
				{
					if (r2.Count >= 12)
					{
						return false;
					}

					if (Hasonlit(r1, r2))
					{
						int indOf = r1list.IndexOf(r1);
						for (int i = indOf; 0 <= i;i--)
						{
							r2.Insert(0, r1list[i]);
							r1list.RemoveAt(i);
						}
						

						if (r1list.Count > 0)
						{
							r1list[0].seen = true;
						}
						return true;
					}
					else
					{
						return false;

					}
				}
			}
			public int goodRowIndex = 0;
			public bool cardClick(PCards card)
			{
				int rowIndex = -1;
				for (int i = 0; i < 7; i++) 
				{
						if (rows[i].Contains(card))
						{
							rowIndex = i;
						}
					
				}
				if(rowIndex==-1 || !card.seen)
				{
					return false;
				}
				if(card.seen)
				{
					for(int i = 0;i < rows.Count; i++)
					{
						//if (i!=rowIndex && Move(card, rows[rowIndex], rows[i]))
						//{
						//	goodRowIndex = i;
						//	if (goodRowIndex == 6)
						//	{
						//		goodRowIndex = 0;
						//	}
						//	return true;	
						//}
						int target = (goodRowIndex + i) % rows.Count;
						if (target != rowIndex && Move(card, rows[rowIndex], rows[target]))
						{
							goodRowIndex = (target + 1) % rows.Count;
							return true;
						}
					}
					
				}
				return false;
			}

			public bool talonClick()
			{
				if(pulledCards.Count==0)
				{
					return false;
				}
				pulledCards[0].seen = true;
				if (pulledCards[0].seen)
				{
					for(int i=0;i<7;i++)
					{
						if (Hasonlit(pulledCards[0], rows[i]))
						{
							rows[i].Insert(0, pulledCards[0]);
							pulledCards.RemoveAt(0);
							return true;
						}
					}
				}
				PCards top = pulledCards[0];
				pulledCards.RemoveAt(0);
				pulledCards.Add(top);
				return false;
			}

		}
	}
}
