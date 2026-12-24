using LINQ.DataSources;

namespace linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region quesrtion - 1 
            var result = Source.ProductList.Where(x => x.Category == "Seafood").Select(p => new
            {
                p.ProductName,
                p.UnitPrice,
            });
            foreach (var item in result) 
            {
                Console.WriteLine(item);
            }
            #endregion
        }
    }
}
