
using System;
using System.Collections.Generic;
using System.Linq;

public class Deck
{
    private List<Card> cards = new();
    private List<Card> drawnCards = new();
    private Random random = new();

    public int Count => cards.Count - drawnCards.Count;

    public Deck()
    {
        CreateDeck();
        Shuffle();
    }

    private void CreateDeck()
    {
        cards.Clear();

        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Value value in Enum.GetValues(typeof(Value)))
            {
                if (value == Value.Seven)
                {
                    cards.Add(new BonusCard(value, suit));
                }
                else if (value == Value.Two)
                {
                    cards.Add(new MultCard(value, suit, 2));
                }
                else if (value == Value.Four && suit == Suit.Spades)
                {
                    cards.Add(new Glass(value, suit, 2));
                }
                else
                {
                    cards.Add(new Card(value, suit));
                }
            }
        }
    }

    public void Shuffle()
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);

            Card temp = cards[i];
            cards[i] = cards[j];
            cards[j] = temp;
        }
    }

    public Card? Draw()
    {
        Card? card = cards.FirstOrDefault(
            c => !drawnCards.Contains(c));

        if (card == null)
            return null;

        drawnCards.Add(card);

        return card;
    }

    public void EndRound(List<Card> usedCards)
    {
        foreach (Card card in usedCards)
        {
            cards.Remove(card);
        }

        // Reset de tijdelijke getrokken kaarten
        drawnCards.Clear();

        // Schud de overgebleven kaarten
        Shuffle();
    }
}
