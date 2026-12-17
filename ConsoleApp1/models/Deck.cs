namespace ConsoleApp1.models;

using ConsoleApp1.models;
using System;
using System.Collections.Generic;

public class Deck
{
    private readonly List<Card> cards = new();
    private readonly List<Card> drawnCards = new();
    private readonly Random random = new();

    private readonly CardFactory factory;

    public int Count => cards.Count - drawnCards.Count;
    // Constructor that accepts a CardFactory instance
    public Deck(CardFactory factory)
    {
        this.factory = factory;
        CreateDeck();
        Shuffle();
    }

    public Deck() : this(new CardFactory())
    {
    }
    // Create a standard 52-card deck
    private void CreateDeck()
    {
        Suit[] suits =
        {
        Suit.Spades,
        Suit.Hearts,
        Suit.Diamonds,
        Suit.Clubs
    };

        foreach (Suit suit in suits)
        {
            for (int rank = 2; rank <= 14; rank++)
            {
                cards.Add(factory.Create(value, suit));
            }
        }
    }
    // Shuffle the deck using the Fisher-Yates algorithm
    public void Shuffle()
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }
    // Draw a card from the deck
    public Card? Draw()
    {
        if (cards.Count == 0)
            return null;

        Card card = cards[0];
        cards.RemoveAt(0);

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
    } //zorgt ervoor dat het deck weer op 52 kaarten staat na een ronde
    public void ReturnToDeck(Card card)
    {
        if (drawnCards.Contains(card))
        {
            drawnCards.Remove(card);
            Shuffle();
        }
    }
}
