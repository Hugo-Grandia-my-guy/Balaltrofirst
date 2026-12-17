namespace ConsoleApp1.models;

using System;
using System.Collections.Generic;
using System.Linq;

public class HandResult
{
    public string HandName { get; set; }
    public int BaseChips { get; set; }
    public int Mult { get; set; }
}

public class PokerHandEvaluator  
{
    private readonly List<PokerHand> pokerHands = new()
{
    new RoyalFlush(),
    new StraightFlush(),
    new FourOfAKind(),
    new FullHouse(),
    new Flush(),
    new Straight(),
    new ThreeOfAKind(),
    new TwoPair(),
    new Pair(),
    new HighCard()
};
    
    public HandResult Evaluate(List<Card> cards)
    {
        foreach (PokerHand hand in pokerHands)
        {
            if (hand.MatchSuit(cards))
            {
                return new HandResult
                {
                    HandName = hand.HandName,
                    BaseChips = hand.BaseChips,
                    Mult = hand.Mult
                    // Return the result for the first matching hand
                };
            }
        }
        
        return new HandResult
        {
            HandName = "High Card",
            BaseChips = 5,
            Mult = 1
        };
    }
}
