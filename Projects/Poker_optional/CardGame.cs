using System.Collections.Immutable;
using Playground.Projects.Poker.Extensions;
using Playground.Projects.Poker.Models;
using PlayGround.Extensions;

namespace Playground.Projects.Poker;

// haller koll pa vinster
public record Vinster(ImmutableDictionary<string, int> Poang)
{
    public Vinster() : this(ImmutableDictionary<string, int>.Empty) { }

    public Vinster LaggTill(string namn)
    {
        if (Poang.ContainsKey(namn))
            return this with { Poang = Poang.SetItem(namn, Poang[namn] + 1) };
        return this with { Poang = Poang.SetItem(namn, 1) };
    }
}

public static class PokerGame
{
    // ger ett nummer for varje handtyp sa man kan jamfora
    static int HandVarde(PokerHand h)
    {
        if (h is RoyalFlush) return 10;
        if (h is StraightFlush) return 9;
        if (h is FourOfAKind) return 8;
        if (h is FullHouse) return 7;
        if (h is Flush) return 6;
        if (h is Straight) return 5;
        if (h is ThreeOfAKind) return 4;
        if (h is TwoPair) return 3;
        if (h is OnePair) return 2;
        if (h is HighCard) return 1;
        return 0;
    }

    public static void RunSimulation()
    {
        Console.WriteLine("=== poker simulering ===\n");

        var lek = CardDeck.Create().Shuffle();
        var spelare = new List<Player> {
            new Player("alice", new PokerHand()),
            new Player("bob", new PokerHand()),
            new Player("charlie", new PokerHand())
        };
        var vinster = new Vinster();

        Console.WriteLine($"kort i leken: {lek.cards.Count}");
        Console.WriteLine($"spelare: {string.Join(", ", spelare.Select(s => s.Name))}\n");

        int runda = 1;
        
        // spela sa lange det finns kort
        while (lek.cards.Count >= spelare.Count * 5)
        {
            Console.WriteLine($"-- runda {runda} --");

            // dela ut 5 kort till varje spelare
            var spelareMedKort = new List<Player>();
            foreach (var sp in spelare)
            {
                var kort = new List<Card>();
                for (int i = 0; i < 5; i++)
                {
                    lek = lek.Draw(out var k);
                    kort.Add(k);
                }
                var hand = new PokerHand() { cards = kort.ToImmutableList() };
                spelareMedKort.Add(sp with { Hand = hand });
            }

            // kolla vem som vann
            var ranking = spelareMedKort
                .Select(s => new { Spelare = s, Hand = s.Hand.GetPokerRank() })
                .OrderByDescending(x => HandVarde(x.Hand))
                .ThenByDescending(x => x.Hand.cards.Max(c => c.Rank))
                .ToList();

            foreach (var r in ranking)
            {
                Console.WriteLine($"  {r.Spelare.Name}: {r.Hand.GetType().Name}");
                Console.WriteLine($"    kort: {string.Join(" ", r.Spelare.Hand.cards)}");
            }

            var vinnare = ranking.First();
            Console.WriteLine($"  vinnare: {vinnare.Spelare.Name}\n");
            vinster = vinster.LaggTill(vinnare.Spelare.Name);

            runda++;
        }

        // skriv ut resultat
        Console.WriteLine("=== resultat ===");
        Console.WriteLine($"spelade {runda - 1} rundor");
        Console.WriteLine($"kort kvar: {lek.cards.Count}");
        Console.WriteLine("vinster:");
        foreach (var v in vinster.Poang.OrderByDescending(x => x.Value))
            Console.WriteLine($"  {v.Key}: {v.Value}");

        if (vinster.Poang.Any())
        {
            var bast = vinster.Poang.OrderByDescending(x => x.Value).First();
            Console.WriteLine($"\nvinnare: {bast.Key} med {bast.Value} vinster!");
        }
    }
}