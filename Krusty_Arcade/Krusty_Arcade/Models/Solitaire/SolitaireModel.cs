namespace Krusty_Arcade.Models.Solitaire
{
    public class SolitaireModel
    {
		public List<string> pulledCards = new List<string>();
		public Tuple<int, int> cards;
		
		
		List<string> row1 = new List<string>();
		List<string> row2 = new List<string>();
		List<string> row3 = new List<string>();
		List<string> row4 = new List<string>();
		List<string> row5 = new List<string>();
		List<string> row6 = new List<string>();
		List<string> row7 = new List<string>();



		public string pullCard()
		{


			string[] suits = { "H", "D", "S", "C" };
			string[] values = { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };

			string card;
			Random rnd = new Random();

			do
			{
				if (pulledCards.Count == 52)
				{
					pulledCards.Clear();
				}

				card = "";
				card += suits[rnd.Next(0, suits.Length)];
				card += values[rnd.Next(0, values.Length)];
			}
			while (pulledCards.Contains(card));

			pulledCards.Add(card);

			return card;
		}

		public void OsztasFuggveny(string card, int[] tomb, int i)
		{
			try
			{
				tomb[i] = Convert.ToInt16(card.Substring(1));
			}
			catch (Exception ex)
			{
				string value = card.Substring(1);

				switch (value)
				{
					case "Ace":
						tomb[i] = 14;
						break;

					case "King":
						tomb[i] = 13;
						break;

					case "Queen":
						tomb[i] = 12;
						break;

					case "Jack":
						tomb[i] = 11;
						break;
				}
			}
		}

		public void Osztas()
		{
			List<string> DeckClone=new List<string>();
			for (int i = 0; i < 52; i++)
			{
				pullCard();
				if (i <= 27)
				{
					DeckClone.Add(pulledCards[i]);
				}
			}

			for (int i = 0; i < 7; i++)
			{
				switch(i)
				{
					case 0:
						for (int j=0;j<i+1;j++)
						{
							row1.Add(DeckClone[0]);
							DeckClone.RemoveAt(0);
						}
						break;
					case 1:
						for (int j = 0; j < i + 1; j++)
						{
							row2.Add(DeckClone[0]);
							DeckClone.RemoveAt(0);
						}
						break;
					case 2:
						for (int j = 0; j < i + 1; j++)
						{
							row3.Add(DeckClone[0]);
							DeckClone.RemoveAt(0);
						}
						break;
					case 3:
						for (int j = 0; j < i + 1; j++)
						{
							row4.Add(DeckClone[0]);
							DeckClone.RemoveAt(0);
						}
						break;
					case 4:
						for (int j = 0; j < i + 1; j++)
						{
							row5.Add(DeckClone[0]);
							DeckClone.RemoveAt(0);
						}
						break;
					case 5:
						for (int j = 0; j < i + 1; j++)
						{
							row6.Add(DeckClone[0]);
							DeckClone.RemoveAt(0);
						}
						break;
					case 6:
						for (int j = 0; j < i + 1; j++)
						{
							row7.Add(DeckClone[0]);
							DeckClone.RemoveAt(0);
						}
						break;
				}
				
			}
		}

		public bool Hasonlit(string card1, string card2)
		{
			if (card1[0] == 'H' || card1[0] == 'D' && card2[0] == 'C' || card2[0] == 'S')
			{
				int c1 = 0;
				int c2 = 0;
				if (card1.Length == 2)
				{
					c1 = int.Parse(card1.Substring(1, 1));
				}
				else
				{
					c1 = int.Parse(card1.Substring(1, 2));
				}
				if (card2.Length == 2)
				{
					c2 = int.Parse(card2.Substring(1, 1));
				}
				else
				{
					c2 = int.Parse(card2.Substring(1, 2));
				}

				if(c1==(c2-1))
				{
					return true;
				}

			}

			return false;
		}




	}
}
