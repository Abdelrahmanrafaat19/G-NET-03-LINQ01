

namespace G_NET_03_LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productList = Source.ProductList;
            //
            #region Assignment 1
            #region Question 1

            var allProductSeaFood = productList
                .Where(p => p.Category.Contains("Seafood"))
                .Select(p => new { Name = p.ProductName, Price = p.UnitPrice });

            foreach (var product in allProductSeaFood)
            {
                Console.WriteLine($"Name= {product.Name}  price = {product.Price} ");
            }

            #endregion
            Console.WriteLine("------------------Q2---------------------------------");

            #region Question 2

            var allProductOfOnlyName = productList.Select(p => p.ProductName);

            foreach (var product in allProductOfOnlyName)
            {
                Console.WriteLine($"Name= {product} ");
            }

            #endregion

            Console.WriteLine("--------------------Q3-------------------------------");


            #region Question 3

            var allProductOrdered = productList
                .OrderBy(p => p.UnitPrice)
                .Select(p => new { Name = p.ProductName, Price = p.UnitPrice });

            foreach (var product in allProductOrdered)
            {
                Console.WriteLine($"Name= {product.Name}  price = {product.Price} ");
            }
            #endregion


            Console.WriteLine("-----------------Q4----------------------------------");

            #region Question 4

            var allProductRange10To30 = productList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30)
                .OrderBy(p => p.UnitPrice)
                .Select(p => new { Name = p.ProductName, Price = p.UnitPrice });

            foreach (var product in allProductRange10To30)
            {
                Console.WriteLine($"Name= {product.Name}  price = {product.Price} ");
            }
            #endregion
            Console.WriteLine("------------------------Q5---------------------------");
            #region Question 5

            var allProductInStockAndCondiments = productList
                .Where(p => p.UnitsInStock > 0 && p.Category.Contains("Condiments"))
                .OrderBy(p => p.UnitPrice)
                .Select(p => new { Name = p.ProductName, Price = p.UnitPrice });

            foreach (var product in allProductRange10To30)
            {
                Console.WriteLine($"Name= {product.Name}  price = {product.Price} ");
            }
            #endregion

            Console.WriteLine("------------------------Q6---------------------------");
            #region Question 6

            var nameStatusProduct = productList.Select(p => new { Name = p.ProductName, Price = p.UnitPrice, Status = p.UnitsInStock > 0 ? "Available" : "Out of Stock" });


            foreach (var product in nameStatusProduct)
            {
                Console.WriteLine($"Name= {product.Name}  price = {product.Price} status = {product.Status} ");
            }
            #endregion


            Console.WriteLine("------------------------Q7---------------------------");
            #region Question 7

            var allProductWithName = productList.Select((p, i) => $"{i + 1} . {p.ProductName}");


            foreach (var product in allProductWithName)
            {
                Console.WriteLine(product);
            }
            #endregion


            Console.WriteLine("------------------------Q8---------------------------");
            #region Question 8

            var sortedProduct = productList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);


            foreach (var product in sortedProduct)
            {
                Console.WriteLine($"{product.Category} - {product.ProductName} - {product.UnitPrice}");
            }
            #endregion


            Console.WriteLine("------------------------Q9---------------------------");
            #region Question 9 

            var allBeveragesProduct = productList
                .Where(p => p.Category.Contains("Beverages"))
                .OrderByDescending(p => p.UnitsInStock);


            foreach (var product in sortedProduct)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitsInStock}");
            }
            #endregion

            Console.WriteLine("------------------------Q10---------------------------");
            #region Question 10 

            var allOrdersQuerySyntax = from c in Source.CustomerList
                                       from o in c.Orders
                                       where o.OrderDate.Year == 1997
                                       orderby o.OrderDate
                                       select new { c.CustomerID, o.OrderDate };


            foreach (var product in allOrdersQuerySyntax)
            {
                Console.WriteLine($"CustomerID : {product.CustomerID} - OrderDate : {product.OrderDate}");
            }
            #endregion

            Console.WriteLine("------------------------Q11---------------------------");
            #region Question 11

            var productsWithPosition = productList
                   .Select((p, index) => new
                   {
                       Position = index + 1,
                       ProductName = p.ProductName
                   });

            foreach (var product in productsWithPosition)
            {
                Console.WriteLine($"{product.Position} - {product.ProductName}");
            }
            #endregion
            Console.WriteLine("------------------------Q12---------------------------");
            #region Question 12

            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedArr = Arr.OrderBy(s => s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);

            foreach (var product in sortedArr)
            {
                Console.Write($"{product}  ");
            }
            Console.WriteLine("\n");
            #endregion

            Console.WriteLine("------------------------Q13---------------------------");
            #region Question 13

            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result = digits
                        .Where(d => d.Length > 1 && d[1] == 'i')
                        .Reverse()
                        .ToList();
            foreach (var product in result)
            {
                Console.Write($"{product}  ");
            }
            #endregion 
            #endregion
        }
    }
}
