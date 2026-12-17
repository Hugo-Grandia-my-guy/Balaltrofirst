using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.models
{
    public interface ICard
    {
        Value Value { get; set; }
        Suit Suit { get; set; }

        public virtual bool MatchSuit(Suit Suit)
        {
            return this.Suit == Suit;
        }

        int Chips { get; set; }

        string RankName { get; }
    }

}
