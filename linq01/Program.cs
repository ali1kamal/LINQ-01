using LINQ.DataSources;

namespace linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question - 1 
            //var result = Source.ProductList.Where(x => x.Category == "Seafood").Select(p => new
            //{
            //    p.ProductName,
            //    p.UnitPrice,
            //});
            //foreach (var item in result) 
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 2
            //var result = Source.ProductList.Select(p => p.ProductName);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region question = 3
            //var result = Source.ProductList.OrderBy(x => x.UnitPrice).Select(p => new
            //{
            //    p.ProductName,
            //    p.UnitPrice,
            //});
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region question - 4
            //var result = Source.ProductList.Where(x => x.UnitPrice > 10 && x.UnitPrice < 30);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 5
            //var result = Source.ProductList.Where(x => x.UnitsInStock > 0 && x.Category.Contains("Condiments"));
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 6
            //var result = Source.ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 7
            //var result = Source.ProductList.Select((p,i) => new
            //{
            //    Name = p.ProductName,
            //    Index = i,
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 8
            //var result = Source.ProductList.OrderBy(x => x.Category).ThenByDescending(x => x.UnitPrice);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 9
            //var result = Source.ProductList.Where(x => x.Category == "Beverages").OrderByDescending(x => x.UnitsInStock).Select(p => new
            //{
            //    p.ProductName,
            //    p.UnitsInStock,
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 10
            //var result =
            //    from c in Source.CustomerList
            //    from o in c.Orders
            //    where o.OrderDate.Year >= 1997
            //    select new
            //    {
            //        c.CustomerID,
            //        o.OrderDate
            //    };

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 11
            //var result = Source.ProductList.Select((p, index) => new
            //{
            //    Position = index + 1,
            //    p.ProductName,
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Position} - {item.ProductName}");
            //}
            #endregion

            #region question - 12
            string[] word = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"};
            //var result = word.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region question - 13
            var result = word.Where(w => w.Length > 1 && w[1] == 'i').Reverse().ToList();
            #endregion
        }
    }
}
