using Soruces;

namespace Linq01;

class Program
{
    static void Main(string[] args)
    {
        var products = Source.ProductList;
        var customers = Source.CustomerList;

        #region Q1

        Console.WriteLine("\t\tQUESTION 01");

        var q1 = products
            .Where(p => string.Equals(p.Category, "Seafood", StringComparison.OrdinalIgnoreCase))
            .Select(p => new { p.ProductName, p.UnitPrice });

        foreach (var p in q1)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice} EGP");

        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q2

        Console.WriteLine("\t\tQUESTION 02");

        var q2 = products
            .Select(p => new { p.ProductName });

        foreach (var p in q2)
            Console.WriteLine($"{p.ProductName}");

        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q3

        Console.WriteLine("\t\tQUESTION 03");

        var q3 = products
            .OrderBy(p => p.UnitPrice)
            .Select(p => new { p.ProductName, p.UnitPrice });

        foreach (var p in q3)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice} EGP");

        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q4

        Console.WriteLine("\t\tQUESTION 04");

        var q4 = products
            .Where(p => p.UnitPrice > 10 && p.UnitPrice < 30);

        foreach (var p in q4)
            Console.WriteLine(p.ToString());

        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q5

        Console.WriteLine("\t\tQUESTION 05");

        var q5 = products
            .Where(p => p.UnitsInStock > 0 &&
                        string.Equals(p.Category, "Condiments", StringComparison.OrdinalIgnoreCase));

        foreach (var p in q5)
            Console.WriteLine(p.ToString());

        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q6

        Console.WriteLine("\t\tQUESTION 06");

        var q6 = products
            .Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

        foreach (var p in q6)
            Console.WriteLine($"{p.Name} - {p.Price} EGP -  {p.StockStatus}");

        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q7

        Console.WriteLine("\t\tQUESTION 07");

        var q7 = products
            .Select((p, i) => $"{i + 1}. {p.ProductName}");

        foreach (var p in q7)
            Console.WriteLine(p);

        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q8

        Console.WriteLine("\t\tQUESTION 08");

        var q8 = products
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.UnitPrice);

        foreach (var p in q8)
            Console.WriteLine(p.ToString());

        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q9

        Console.WriteLine("\t\tQUESTION 09");

        var q9 = products
            .Where(p => string.Equals(p.Category, "Beverages", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(p => p.UnitPrice)
            .Select(p => new { p.ProductName, p.UnitsInStock });

        foreach (var p in q9)
            Console.WriteLine($"{p.ProductName} - {p.UnitsInStock} Unit");

        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q10

        Console.WriteLine("\t\tQUESTION 10");

        var q10 =
            from c in customers
            from o in c.Orders
            where o.OrderDate.Year >= 1997
            select new
            {
                c.CustomerID,
                o.OrderDate
            };
        
        foreach (var c in q10)
            Console.WriteLine($"{c.CustomerID} - {c.OrderDate}");

        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q11 
        // this question is already asked before

        Console.WriteLine("\t\tQUESTION 11");
        
        var q11 = products
            .Select((p, i) => $"{i + 1}. {p.ProductName}");
        
        foreach (var p in q11)
            Console.WriteLine(p);
        
        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q12

        Console.WriteLine("\t\tQUESTION 12");

        String [] arr = {"aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"};
        var q12 = arr
            .OrderBy(a => a.Length)
            .ThenBy(a => a, StringComparer.OrdinalIgnoreCase);
        
        foreach (var a in q12)
            Console.WriteLine(a);
        
        Console.WriteLine(new String('-', 70));

        #endregion

        #region Q13

        Console.WriteLine("\t\tQUESTION 13");

        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        var q13 = digits
            .Where(d => d[1] == 'i')
            .Reverse();
        
        foreach (var d in q13)
            Console.WriteLine(d);
        
        Console.WriteLine(new String('-', 70));

        #endregion
    }
}