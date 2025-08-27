namespace Route_CSharp_Linq_S2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productList = ListGenerators.ProductList;
            var customerList = ListGenerators.CustomerList;
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            string[] words = File.ReadAllLines("dictionary_english.txt");

            #region Element Operators

            var firstOutOfStock = productList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(firstOutOfStock?.ProductName);

            var firstExpensive = productList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(firstExpensive?.ProductName);

            var secondGreaterThan5 = numbers.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine(secondGreaterThan5);

            #endregion

            #region Aggregate Operators

            Console.WriteLine(numbers.Count(n => n % 2 != 0));

            foreach (var item in customerList.Select(c => new { c.CustomerName, OrdersCount = c.Orders.Count() }))
                Console.WriteLine($"{item.CustomerName} {item.OrdersCount}");

            foreach (var g in productList.GroupBy(p => p.Category))
                Console.WriteLine($"{g.Key} {g.Count()}");

            Console.WriteLine(numbers.Sum());

            Console.WriteLine(words.Sum(w => w.Length));
            Console.WriteLine(words.Min(w => w.Length));
            Console.WriteLine(words.Max(w => w.Length));
            Console.WriteLine(words.Average(w => w.Length));

            foreach (var g in productList.GroupBy(p => p.Category))
                Console.WriteLine($"{g.Key} {g.Sum(p => p.UnitsInStock)}");

            foreach (var g in productList.GroupBy(p => p.Category))
                Console.WriteLine($"{g.Key} {g.Min(p => p.UnitPrice)}");

            var cheapestProducts =
                from p in productList
                group p by p.Category into g
                let minPrice = g.Min(p => p.UnitPrice)
                from p in g
                where p.UnitPrice == minPrice
                select new { g.Key, p.ProductName, p.UnitPrice };

            foreach (var item in cheapestProducts)
                Console.WriteLine($"{item.Key} {item.ProductName} {item.UnitPrice}");

            foreach (var g in productList.GroupBy(p => p.Category))
                Console.WriteLine($"{g.Key} {g.Max(p => p.UnitPrice)}");

            var maxProducts =
                from p in productList
                group p by p.Category into g
                let maxP = g.Max(p => p.UnitPrice)
                from p in g
                where p.UnitPrice == maxP
                select new { g.Key, p.ProductName, p.UnitPrice };

            foreach (var item in maxProducts)
                Console.WriteLine($"{item.Key} {item.ProductName} {item.UnitPrice}");

            foreach (var g in productList.GroupBy(p => p.Category))
                Console.WriteLine($"{g.Key} {g.Average(p => p.UnitPrice)}");

            #endregion

            #region Set Operators

            foreach (var c in productList.Select(p => p.Category).Distinct())
                Console.WriteLine(c);

            foreach (var c in productList.Select(p => p.ProductName[0])
                                         .Union(customerList.Select(c => c.CustomerName[0])))
                Console.WriteLine(c);

            foreach (var c in productList.Select(p => p.ProductName[0])
                                         .Intersect(customerList.Select(c => c.CustomerName[0])))
                Console.WriteLine(c);

            foreach (var c in productList.Select(p => p.ProductName[0])
                                         .Except(customerList.Select(c => c.CustomerName[0])))
                Console.WriteLine(c);

            foreach (var s in productList.Select(p => p.ProductName.Length >= 3 ? p.ProductName[^3..] : p.ProductName)
                                         .Concat(customerList.Select(c => c.CustomerName.Length >= 3 ? c.CustomerName[^3..] : c.CustomerName)))
                Console.WriteLine(s);

            #endregion

            #region Partitioning Operators

            foreach (var o in customerList.Where(c => c.Region == "WA").SelectMany(c => c.Orders).Take(3))
                Console.WriteLine(o);

            foreach (var o in customerList.Where(c => c.Region == "WA").SelectMany(c => c.Orders).Skip(2))
                Console.WriteLine(o);

            foreach (var n in numbers.TakeWhile((n, i) => n >= i))
                Console.WriteLine(n);

            foreach (var n in numbers.SkipWhile(n => n % 3 != 0))
                Console.WriteLine(n);

            foreach (var n in numbers.SkipWhile((n, i) => n >= i))
                Console.WriteLine(n);

            #endregion

            #region Quantifiers

            Console.WriteLine(words.Any(w => w.Contains("ei")));

            foreach (var g in productList.Where(p => p.UnitsInStock == 0).GroupBy(p => p.Category))
            {
                Console.WriteLine(g.Key);
                foreach (var p in g) Console.WriteLine(p.ProductName);
            }

            foreach (var g in productList.GroupBy(p => p.Category).Where(g => g.All(p => p.UnitsInStock > 0)))
            {
                Console.WriteLine(g.Key);
                foreach (var p in g) Console.WriteLine(p.ProductName);
            }

            #endregion

            #region Grouping Operators

            List<int> nums = new() { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var groups = numbers.GroupBy(n => n % 5);

            foreach (var g in groups)
            {
                Console.WriteLine($"Numbers with a remainder of {g.Key} when divided by 5:");
                foreach (var n in g)
                    Console.WriteLine(n);
                Console.WriteLine("-----");
            }

            foreach (var g in words.GroupBy(w => w[0]))
            {
                Console.WriteLine(g.Key);
                foreach (var w in g) Console.WriteLine(w);
            }

            string[] arr = { "from", "salt", "earn", "last", "near", "form" };

            var groups2 = arr.GroupBy(w => new string(w.OrderBy(c => c).ToArray()));

            foreach (var g in groups2)
            {
                foreach (var w in g)
                    Console.WriteLine(w);
                Console.WriteLine("-----");
            }

            #endregion
        }
    }
}
