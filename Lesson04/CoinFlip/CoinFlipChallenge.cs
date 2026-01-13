using System.Collections.Immutable;
using PlayGround.Extensions;
using PlayGround.Lesson04.CoinFlip.Models;

namespace PlayGround.Lesson04.CoinFlip;

public static class CoinFlipGame
{
    public static void RunSimulation()
    {
        Console.WriteLine("\n=== coin flip ovningar ===\n");

        // 1. testa att flippa ett mynt
        Console.WriteLine("-- ovning 1 --");
        var mynt = new Coin(CoinSide.Heads);
        Console.WriteLine("startar med: " + mynt);
        
        var f1 = mynt.Flip();
        var f2 = f1.Flip();
        var f3 = f2.Flip();
        Console.WriteLine("flip1: " + f1.FaceUp);
        Console.WriteLine("flip2: " + f2.FaceUp);
        Console.WriteLine("flip3: " + f3.FaceUp);
        // kollar att originalet inte andras pga immutability
        Console.WriteLine("original: " + mynt.FaceUp);

        // 2. testa validation
        Console.WriteLine("\n-- ovning 2 --");
        var c = new Coin(CoinSide.Heads);
        Console.WriteLine("myntet ar: " + c.FaceUp);
        if (c.ValidateGuess(CoinSide.Heads))
            Console.WriteLine("gissade ratt pa heads!");
        else
            Console.WriteLine("fel gissning");

        // 3. spelare
        Console.WriteLine("\n-- ovning 3 --");
        var alice = new Player("alice", new Coin(CoinSide.Heads));
        var bob = new Player("bob", new Coin(CoinSide.Tails));
        Console.WriteLine(alice);
        Console.WriteLine(bob);
        
        // flippa alices mynt med with
        var alice2 = alice with { Coin = alice.Coin.Flip() };
        Console.WriteLine("alice efter flip: " + alice2);

        // 4. scorecard grejer
        Console.WriteLine("\n-- ovning 4 --");
        var score = new ScoreCard();
        var spelare1 = new Player("kansen", new Coin(CoinSide.Heads));
        var spelare2 = new Player("pansen", new Coin(CoinSide.Tails));
        
        score = score.AddScore(spelare1, 3);
        score = score.AddScore(spelare2, 5);
        score = score.AddScore(spelare1, 2);
        Console.WriteLine(score);

        // 5. tap for att logga
        Console.WriteLine("\n-- ovning 5 --");
        var res = new Coin(CoinSide.Heads)
            .Tap(x => Console.WriteLine("borjar: " + x.FaceUp))
            .Flip()
            .Tap(x => Console.WriteLine("efter 1: " + x.FaceUp))
            .Flip()
            .Tap(x => Console.WriteLine("efter 2: " + x.FaceUp));
        Console.WriteLine("slut: " + res.FaceUp);

        // 6. aggregate for att flippa manga ganger
        Console.WriteLine("\n-- ovning 6 --");
        var startmynt = new Coin(CoinSide.Heads);
        var slutmynt = Enumerable.Range(1, 5).Aggregate(startmynt, (curr, i) => {
            var flipped = curr.Flip();
            Console.WriteLine($"flip {i}: {flipped.FaceUp}");
            return flipped;
        });

        // rakna heads vs tails
        var alla = Enumerable.Range(1, 10)
            .Select(_ => new Coin(CoinSide.Heads).Flip().FaceUp)
            .ToList();
        Console.WriteLine($"heads: {alla.Count(x => x == CoinSide.Heads)}, tails: {alla.Count(x => x == CoinSide.Tails)}");

        // 7. flera spelare
        Console.WriteLine("\n-- ovning 7 --");
        var spelare = ImmutableList.Create(
            new Player("a", new Coin(CoinSide.Heads)),
            new Player("b", new Coin(CoinSide.Tails)),
            new Player("c", new Coin(CoinSide.Heads)),
            new Player("d", new Coin(CoinSide.Tails))
        );
        
        // alla flippar sina mynt
        var efterFlip = spelare.Select(p => p with { Coin = p.Coin.Flip() }).ToImmutableList();
        efterFlip.ForEach(p => Console.WriteLine($"{p.Name}: {p.Coin.FaceUp}"));
        
        // gruppera
        var grupper = efterFlip.GroupBy(p => p.Coin.FaceUp);
        foreach (var g in grupper)
            Console.WriteLine($"{g.Key}: {g.Count()} st");

        // 8. gissningsspel
        Console.WriteLine("\n-- ovning 8 --");
        var spelarna = ImmutableList.Create(
            new Player("alice", new Coin(CoinSide.Heads)),
            new Player("bob", new Coin(CoinSide.Heads))
        );
        var poang = new ScoreCard();
        var rnd = new Random();

        // 3 rundor
        for (int runda = 1; runda <= 3; runda++)
        {
            Console.WriteLine($"\nrunda {runda}:");
            foreach (var sp in spelarna)
            {
                var gissning = rnd.Next(2) == 0 ? CoinSide.Heads : CoinSide.Tails;
                var resultat = sp.Coin.Flip();
                var ratt = resultat.ValidateGuess(gissning);
                Console.WriteLine($"  {sp.Name} gissade {gissning}, blev {resultat.FaceUp} - {(ratt ? "ratt!" : "fel")}");
                if (ratt) poang = poang.AddScore(sp, 1);
            }
        }
        Console.WriteLine("\nslutpoang:");
        Console.WriteLine(poang);

        // 10. statistik
        Console.WriteLine("\n-- ovning 10 --");
        var flips = new List<CoinSide>();
        for (int i = 0; i < 1000; i++)
            flips.Add(new Coin(CoinSide.Heads).Flip().FaceUp);

        var h = flips.Count(x => x == CoinSide.Heads);
        var t = flips.Count(x => x == CoinSide.Tails);
        Console.WriteLine($"1000 flips: {h} heads ({h/10.0}%), {t} tails ({t/10.0}%)");

        // hitta streaks
        int maxHeads = 0, maxTails = 0, currStreak = 1;
        for (int i = 1; i < flips.Count; i++)
        {
            if (flips[i] == flips[i-1])
                currStreak++;
            else
            {
                if (flips[i-1] == CoinSide.Heads && currStreak > maxHeads)
                    maxHeads = currStreak;
                if (flips[i-1] == CoinSide.Tails && currStreak > maxTails)
                    maxTails = currStreak;
                currStreak = 1;
            }
        }
        Console.WriteLine($"langsta streak heads: {maxHeads}");
        Console.WriteLine($"langsta streak tails: {maxTails}");

        Console.WriteLine("\nklart!");
    }
}