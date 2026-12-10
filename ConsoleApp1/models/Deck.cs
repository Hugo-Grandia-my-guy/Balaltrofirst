
using ConsoleApp1.models;
using System;
using System.Collections.Generic;
using System.Linq;

public class Deck
{
    private readonly List<Card> cards = new();
    private readonly List<Card> drawnCards = new();
    private readonly Random random = new();

    private readonly CardFactory factory;

    public int Count => cards.Count - drawnCards.Count;

    public Deck(CardFactory factory)
    {
        this.factory = factory;
        CreateDeck();
        Shuffle();
    }

    public Deck() : this(new CardFactory())
    {
    }

    private void CreateDeck()
    {
        cards.Clear();

        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Value value in Enum.GetValues(typeof(Value)))
            {
                cards.Add(factory.Create(value, suit));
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
        // Maak de getrokken kaarten weer beschikbaar
        drawnCards.Clear();

        // Schud het deck opnieuw
        Shuffle();
    }
    public void ResetDeck()
    {
        drawnCards.Clear();
        CreateDeck();
        Shuffle();
    }
    public void ReturnToDeck(Card card)
    {
        if (drawnCards.Contains(card))
        {
            drawnCards.Remove(card);
            Shuffle();
        }
    }
}
