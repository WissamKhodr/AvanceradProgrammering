using System.Collections.Immutable;
using Playground.Projects.Yahtzee.Extensions;
using Playground.Projects.Yahtzee.Models;
using PlayGround.Extensions;

namespace Playground.Projects.Yahtzee;

// haller koll pa poangen for en spelare
public class Protokoll
{
    // alla rutor man kan fylla i
    public Dictionary<string, int?> Rutor = new Dictionary<string, int?>
    {
        {"Ettor", null}, {"Tvaor", null}, {"Treor", null}, 
        {"Fyror", null}, {"Femmor", null}, {"Sexor", null},
        {"Tretal", null}, {"Fyrtal", null}, {"Kak", null},
        {"LitenStege", null}, {"StorStege", null}, {"Yatzy", null}, {"Chansen", null}
    };

    public bool ArLedig(string ruta) => Rutor.ContainsKey(ruta) && Rutor[ruta] == null;
    
    public List<string> LedigaRutor() => Rutor.Where(r => r.Value == null).Select(r => r.Key).ToList();

    public void FyllI(string ruta, int poang)
    {
        if (ArLedig(ruta))
            Rutor[ruta] = poang;
    }

    public int OvreDelen()
    {
        var ovre = new[] { "Ettor", "Tvaor", "Treor", "Fyror", "Femmor", "Sexor" };
        return ovre.Sum(r => Rutor[r] ?? 0);
    }

    public int Bonus() => OvreDelen() >= 63 ? 35 : 0;

    public int UndreDelen()
    {
        var undre = new[] { "Tretal", "Fyrtal", "Kak", "LitenStege", "StorStege", "Yatzy", "Chansen" };
        return undre.Sum(r => Rutor[r] ?? 0);
    }

    public int Totalt() => OvreDelen() + Bonus() + UndreDelen();

    public void Skriv()
    {
        Console.WriteLine("  ovre:");
        foreach (var r in new[] { "Ettor", "Tvaor", "Treor", "Fyror", "Femmor", "Sexor" })
            Console.WriteLine($"    {r}: {Rutor[r]?.ToString() ?? "-"}");
        Console.WriteLine($"    bonus: {Bonus()}");
        Console.WriteLine("  undre:");
        foreach (var r in new[] { "Tretal", "Fyrtal", "Kak", "LitenStege", "StorStege", "Yatzy", "Chansen" })
            Console.WriteLine($"    {r}: {Rutor[r]?.ToString() ?? "-"}");
        Console.WriteLine($"  totalt: {Totalt()}");
    }
}

// en spelare med namn, tarningar och protokoll
public class Spelare
{
    public string Namn;
    public YahzeeCup Tarningar;
    public Protokoll Protokoll;

    public Spelare(string namn)
    {
        Namn = namn;
        Tarningar = new YahzeeCup();
        Protokoll = new Protokoll();
    }
}

public static class YahzeeGame
{
    // raknar ut poang for en specifik ruta
    static int RaknaPoang(YahzeeCup cup, string ruta)
    {
        var tarningar = cup.dice.Select(d => (int)d.Pip).ToList();
        var grupper = tarningar.GroupBy(t => t).ToList();

        switch (ruta)
        {
            case "Ettor": return tarningar.Where(t => t == 1).Sum();
            case "Tvaor": return tarningar.Where(t => t == 2).Sum();
            case "Treor": return tarningar.Where(t => t == 3).Sum();
            case "Fyror": return tarningar.Where(t => t == 4).Sum();
            case "Femmor": return tarningar.Where(t => t == 5).Sum();
            case "Sexor": return tarningar.Where(t => t == 6).Sum();
            case "Tretal":
                return grupper.Any(g => g.Count() >= 3) ? tarningar.Sum() : 0;
            case "Fyrtal":
                return grupper.Any(g => g.Count() >= 4) ? tarningar.Sum() : 0;
            case "Kak":
                // kaka = 3 lika + 2 lika
                return grupper.Any(g => g.Count() == 3) && grupper.Any(g => g.Count() == 2) ? 25 : 0;
            case "LitenStege":
                var sorterade = tarningar.Distinct().OrderBy(t => t).ToList();
                if (sorterade.Count >= 4)
                {
                    // kolla om det finns 4 i rad
                    for (int i = 0; i <= sorterade.Count - 4; i++)
                        if (sorterade[i+3] - sorterade[i] == 3) return 30;
                }
                return 0;
            case "StorStege":
                var sort = tarningar.Distinct().OrderBy(t => t).ToList();
                if (sort.Count == 5 && sort[4] - sort[0] == 4) return 40;
                return 0;
            case "Yatzy":
                return grupper.Any(g => g.Count() == 5) ? 50 : 0;
            case "Chansen":
                return tarningar.Sum();
            default:
                return 0;
        }
    }

    // hittar basta rutan att fylla i
    static (string ruta, int poang) HittaBasta(YahzeeCup cup, Protokoll prot)
    {
        var lediga = prot.LedigaRutor();
        if (lediga.Count == 0) return ("", 0);

        string bastaRuta = "";
        int bastaPoang = -1;

        foreach (var ruta in lediga)
        {
            var p = RaknaPoang(cup, ruta);
            if (p > bastaPoang)
            {
                bastaPoang = p;
                bastaRuta = ruta;
            }
        }
        return (bastaRuta, bastaPoang);
    }

    public static void RunSimulation()
    {
        Console.WriteLine("=== yatzy simulering ===\n");

        // skapa spelare
        var spelare = new List<Spelare> {
            new Spelare("alice"),
            new Spelare("bob"),
            new Spelare("charlie")
        };

        Console.WriteLine($"spelare: {string.Join(", ", spelare.Select(s => s.Namn))}\n");

        // 13 rundor
        for (int runda = 1; runda <= 13; runda++)
        {
            Console.WriteLine($"-- runda {runda} --");

            foreach (var sp in spelare)
            {
                // kasta tarningarna
                sp.Tarningar = sp.Tarningar.ShakeAndRoll();
                var varden = sp.Tarningar.dice.Select(d => (int)d.Pip);
                Console.WriteLine($"{sp.Namn}: {string.Join(" ", varden)}");

                // hitta basta rutan
                var (ruta, poang) = HittaBasta(sp.Tarningar, sp.Protokoll);
                if (!string.IsNullOrEmpty(ruta))
                {
                    sp.Protokoll.FyllI(ruta, poang);
                    Console.WriteLine($"  -> {ruta}: {poang}p");
                }
            }
            Console.WriteLine();
        }

        // visa resultat
        Console.WriteLine("=== resultat ===\n");
        
        var sorterade = spelare.OrderByDescending(s => s.Protokoll.Totalt()).ToList();
        foreach (var sp in sorterade)
        {
            Console.WriteLine($"{sp.Namn}:");
            sp.Protokoll.Skriv();
            Console.WriteLine();
        }

        var vinnare = sorterade.First();
        Console.WriteLine($"vinnare: {vinnare.Namn} med {vinnare.Protokoll.Totalt()} poang!");
    }
}