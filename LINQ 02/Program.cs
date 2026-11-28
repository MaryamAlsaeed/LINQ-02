using LINQ.Models;
using System.Numerics;
using static LINQ.DataSources.Source;

namespace LINQ_02
{
    internal class Program
    {
        public static void Space()
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();
        }
        public static void QuestionNumber(int number)
        {
            Console.WriteLine();
            Console.WriteLine($"-- Question {number}: --");
            Console.WriteLine("-----------------");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            #region Q1
            QuestionNumber(1);
            var top3Products = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var product in top3Products)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            }
            Space();
            #endregion

            #region Q2
            QuestionNumber(2);

            Space();
            #endregion

            #region Q3
            QuestionNumber(3);
            var cheap = ProductList.Where(p => p.UnitPrice < 25).OrderBy(p => p.UnitPrice);
            foreach (var product in cheap)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            }
            Space();
            #endregion


            #region Q4
            QuestionNumber(4);
            var seafoodInstock = ProductList.Where(p => p.Category == "Seafood" && p.UnitsInStock > 0);
            foreach (var product in seafoodInstock)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Units in Stock: {product.UnitsInStock}");
            }
            Space();
            #endregion

            #region Q5
            QuestionNumber(5);
            int[] ids = { 3, 9, 13, 18 };
            bool contains9 = ids.Contains(9);
            Console.WriteLine($"Contains 9: {contains9}");
            Space();
            #endregion

            #region Q6
            QuestionNumber(6);
            var category = ProductList.GroupBy(p => p.Category);
            foreach (var group in category)
            {
                Console.WriteLine();
                Console.WriteLine($"Category: {group.Key}");
                Console.WriteLine();
                foreach (var product in group)
                {
                    Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
                }
            }
            Space();
            #endregion

            #region Q7
            // Still not completed
            #endregion

            #region Q8
            QuestionNumber(8);
            var marethan3 = ProductList.Where(p => p.UnitsInStock > 3).OrderBy(p => p.ProductName);
            foreach (var product in marethan3)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Units in Stock: {product.UnitsInStock}");
            }
            Space();
            #endregion

            #region Q9
            QuestionNumber(9);
            var CustomersByCountry = from c in CustomerList
                                     group c by c.Country into g
                                     select new { Country = g.Key,
                                                  Count = g.Count(),
                                                  TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total)) 
                                     };

            foreach (var country in CustomersByCountry)
            {
                Console.WriteLine($"Country: {country.Country}, Customer Count: {country.Count}, Total Order Value: {country.TotalOrderValue}");
            }
            Space();
            #endregion

            #region Q10
            QuestionNumber(10);
            var TotalnumOfUnitsInStock = ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine($"Total Number of Units in Stock: {TotalnumOfUnitsInStock}");
            Space();
            #endregion

            #region Q11
            QuestionNumber(11);
            var cheapestProduct = ProductList.Min(p => p.UnitPrice);
            var MostExpensiveProduct = ProductList.Max(p => p.UnitPrice);   
            Console.WriteLine($"Cheapest Product Price: {cheapestProduct}");
            Console.WriteLine($"Most Expensive Product Price: {MostExpensiveProduct}");
            Space();
            #endregion

            #region Q12
            QuestionNumber(12);
            var distinctCategories = ProductList.Select(p => p.Category).Distinct();
            foreach (var c in distinctCategories)
            {
                Console.WriteLine($"Category: {c}");
            }
            Space();
            #endregion

            #region Q13
            QuestionNumber(13);
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var inANotInB = ;
            #endregion

        }
    }
}
