/*using ConsoleApp1.models.Specialcards;

namespace ConsoleApp1.models;

public static class SuitHelper
{
    public static bool IsFlush(List<Card> cards)
    {
        var normalCards = cards
            .Where(c => c is not WildCard)
            .ToList();

        if (normalCards.Count == 0)
            return true;

        Suit requiredSuit = normalCards[0].Suit;

        return normalCards.All(c => c.Suit == requiredSuit);
    }
}
// Helper zorgt er voor dat flush hand correct wordt herkend, ook als er wildcards in de hand zitten.*/