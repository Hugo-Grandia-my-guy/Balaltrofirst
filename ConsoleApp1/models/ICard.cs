using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.models
{
    public interface ICard
    {
        Value Value { get; set; }
        Suit Suit { get; set; }
        int Chips { get; set; }

        string RankName { get; }
    }

}
