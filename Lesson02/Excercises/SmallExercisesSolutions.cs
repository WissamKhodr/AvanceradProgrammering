using System.Collections.Immutable;

namespace Playground.Lesson02;

// losningar till smallexercises.md
// gjort av student

public static class SmallExercisesSolutions
{
    public static void Entry()
    {
        Console.WriteLine("=== Small Exercises Solutions ===\n");
        
        RecordsExercise();
        TuplesExercise();
        PatternMatchingExercise();
        GenericsExercise();
    }

    #region Records Exercise - Immutable Shopping Cart
    
    // record for en vara i kundvagnen
    public record ShoppingCartItem(int ProductId, string ProductName, int Quantity, decimal UnitPrice)
    {
        public decimal TotalPrice => Quantity * UnitPrice;
    }

    // record for hela kundvagnen med immutable lista
    public record ShoppingCart(ImmutableList<ShoppingCartItem> Items)
    {
        // tom kundvagn
        public ShoppingCart() : this(ImmutableList<ShoppingCartItem>.Empty) { }

        // lagg till vara - returnerar ny cart
        public ShoppingCart AddItem(ShoppingCartItem item)
        {
            return this with { Items = Items.Add(item) };
        }

        // uppdatera antal - returnerar ny cart
        public ShoppingCart UpdateQuantity(int productId, int newQuantity)
        {
            var index = Items.FindIndex(i => i.ProductId == productId);
            if (index < 0) return this;
            
            var updatedItem = Items[index] with { Quantity = newQuantity };
            return this with { Items = Items.SetItem(index, updatedItem) };
        }

        // ta bort vara - returnerar ny cart
        public ShoppingCart RemoveItem(int productId)
        {
            var index = Items.FindIndex(i => i.ProductId == productId);
            if (index < 0) return this;
            return this with { Items = Items.RemoveAt(index) };
        }

        // rakna ut totalpris
        public decimal TotalPrice => Items.Sum(i => i.TotalPrice);
    }

    static void RecordsExercise()
    {
        Console.WriteLine("--- Records: Shopping Cart ---");
        
        var cart1 = new ShoppingCart();
        Console.WriteLine($"tom cart totalpris: {cart1.TotalPrice}");

        // lagg till varor
        var cart2 = cart1
            .AddItem(new ShoppingCartItem(1, "Bok", 2, 99.00m))
            .AddItem(new ShoppingCartItem(2, "Penna", 5, 15.00m));
        
        Console.WriteLine($"cart2 totalpris: {cart2.TotalPrice}");
        Console.WriteLine($"cart1 ar fortfarande tom: {cart1.TotalPrice}"); // visar att cart1 ar oforandrad

        // uppdatera antal
        var cart3 = cart2.UpdateQuantity(1, 3);
        Console.WriteLine($"cart3 efter uppdatering: {cart3.TotalPrice}");
        Console.WriteLine($"cart2 oforandrad: {cart2.TotalPrice}");

        // ta bort vara
        var cart4 = cart3.RemoveItem(2);
        Console.WriteLine($"cart4 efter borttagning: {cart4.TotalPrice}");
        Console.WriteLine();
    }
    
    #endregion

    #region Tuples Exercise - Multiple Return Values
    
    // analyserar en array och returnerar flera varden
    static (int Min, int Max, double Average, int EvenCount) AnalyzeNumbers(int[] numbers)
    {
        if (numbers.Length == 0)
            return (0, 0, 0, 0);
            
        return (
            numbers.Min(),
            numbers.Max(),
            numbers.Average(),
            numbers.Count(n => n % 2 == 0)
        );
    }

    // delar upp ett namn i fornamn och efternamn
    static (string FirstName, string LastName) SplitName(string fullName)
    {
        var parts = fullName.Split(' ', 2);
        if (parts.Length == 1)
            return (parts[0], "");
        return (parts[0], parts[1]);
    }

    static void TuplesExercise()
    {
        Console.WriteLine("--- Tuples: Multiple Return Values ---");
        
        var numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        
        // deconstruction - plockar ut vardena direkt
        var (min, max, avg, evenCount) = AnalyzeNumbers(numbers);
        Console.WriteLine($"min: {min}, max: {max}, avg: {avg:F1}, jamna tal: {evenCount}");

        // splitta namn
        var (first, last) = SplitName("Kalle Ansen");
        Console.WriteLine($"fornamn: {first}, efternamn: {last}");
        
        // funkar aven med bara fornamn
        var (f2, l2) = SplitName("Madonna");
        Console.WriteLine($"fornamn: {f2}, efternamn: '{l2}'");
        Console.WriteLine();
    }
    
    #endregion

    #region Pattern Matching Exercise - Shape Calculator
    
    // shape records
    public record Circle(double Radius);
    public record Rectangle(double Width, double Height);
    public record Triangle(double Base, double Height);

    // raknar ut area med pattern matching
    static double CalculateArea(object shape) => shape switch
    {
        Circle c => Math.PI * c.Radius * c.Radius,
        Rectangle r => r.Width * r.Height,
        Triangle t => t.Base * t.Height / 2,
        _ => 0
    };

    // beskriver formen med pattern matching och when
    static string Describe(object shape) => shape switch
    {
        Circle c when c.Radius > 10 => $"stor cirkel med radie {c.Radius}",
        Circle c when c.Radius < 1 => $"liten cirkel med radie {c.Radius}",
        Circle c => $"cirkel med radie {c.Radius}",
        Rectangle r when r.Width == r.Height => $"kvadrat {r.Width}x{r.Height}",
        Rectangle r => $"rektangel {r.Width}x{r.Height}",
        Triangle t => $"triangel med bas {t.Base} och hojd {t.Height}",
        _ => "okand form"
    };

    static void PatternMatchingExercise()
    {
        Console.WriteLine("--- Pattern Matching: Shapes ---");
        
        var shapes = new object[]
        {
            new Circle(5),
            new Circle(15),
            new Circle(0.5),
            new Rectangle(4, 4),
            new Rectangle(3, 7),
            new Triangle(6, 4)
        };

        foreach (var shape in shapes)
        {
            Console.WriteLine($"{Describe(shape)} - area: {CalculateArea(shape):F2}");
        }
        Console.WriteLine();
    }
    
    #endregion

    #region Generics Exercise - Box Container
    
    // enkel generisk box som kan halla vad som helst
    public class Box<T>
    {
        private T _value;

        public Box(T value)
        {
            _value = value;
        }

        public T GetValue() => _value;

        public bool IsEmpty() => _value == null;
    }

    // pair med tva typer
    public class Pair<TFirst, TSecond>
    {
        public TFirst First { get; }
        public TSecond Second { get; }

        public Pair(TFirst first, TSecond second)
        {
            First = first;
            Second = second;
        }

        // byter plats pa vardena
        public Pair<TSecond, TFirst> Swap()
        {
            return new Pair<TSecond, TFirst>(Second, First);
        }

        // transformerar bada vardena
        public Pair<TNewFirst, TNewSecond> Map<TNewFirst, TNewSecond>(
            Func<TFirst, TNewFirst> mapFirst, 
            Func<TSecond, TNewSecond> mapSecond)
        {
            return new Pair<TNewFirst, TNewSecond>(
                mapFirst(First), 
                mapSecond(Second)
            );
        }

        public override string ToString() => $"({First}, {Second})";
    }

    // hjalp metod for att skapa pair
    public static class PairHelper
    {
        public static Pair<T1, T2> Create<T1, T2>(T1 first, T2 second)
        {
            return new Pair<T1, T2>(first, second);
        }
    }

    static void GenericsExercise()
    {
        Console.WriteLine("--- Generics: Box and Pair ---");
        
        // box med olika typer
        var intBox = new Box<int>(42);
        var stringBox = new Box<string>("hej");
        var listBox = new Box<List<int>>(new List<int> { 1, 2, 3 });

        Console.WriteLine($"int box: {intBox.GetValue()}");
        Console.WriteLine($"string box: {stringBox.GetValue()}");
        Console.WriteLine($"list box: [{string.Join(", ", listBox.GetValue())}]");

        // pair
        var idName = PairHelper.Create(1, "Kansen");
        Console.WriteLine($"pair: {idName}");

        // swap
        var swapped = idName.Swap();
        Console.WriteLine($"swapped: {swapped}");

        // map - transformera bada
        var transformed = idName.Map(
            id => $"ID-{id}", 
            name => name.ToUpper()
        );
        Console.WriteLine($"transformed: {transformed}");
        Console.WriteLine();
    }
    
    #endregion
}

