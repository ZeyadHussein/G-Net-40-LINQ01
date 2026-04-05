namespace LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Product>
            {
                new Product { ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
                new Product { ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
                new Product { ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
                new Product { ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22, UnitsInStock = 53 },
                new Product { ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 20 },
                new Product { ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 }
            };

            var orders = new List<Order>
            {
                new Order { CustomerID = "ALFKI", OrderDate = new DateTime(1997, 5, 6) },
                new Order { CustomerID = "BONAP", OrderDate = new DateTime(1998, 10, 12) },
                new Order { CustomerID = "CACTU", OrderDate = new DateTime(1996, 3, 15) }
            };

            #region Q1: Get all Seafood products
            // Get all products from the "Seafood" category. Print each product's name and price. 

            //code
            //var seafoodProducts = products.Where(p => p.Category == "Seafood");

            //foreach (var p in seafoodProducts)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q2: Get only product names

            // Get only the product names. Print each name.
            //code
            //var productNames = products.Select(p => p.ProductName);

            //foreach (var name in productNames)
            //    Console.WriteLine(name);
            #endregion

            #region Q3: Sort by UnitPrice ascending

            // Sort the products by UnitPrice in ascending order. Print each product's name and price.

            //code

            //var sortedByPrice = products.OrderBy(p => p.UnitPrice);

            //foreach (var p in sortedByPrice)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q4: Products with price between 10 and 30
            // Get products with UnitPrice between 10 and 30 (inclusive). Print each product's name and price.

            //code
            //var priceRange = products.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            //foreach (var p in priceRange)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q5: In-stock Condiments
            // Get products that are in stock (UnitsInStock > 0) and belong to the "Condiments" category. Print each product's name and stock quantity.

            //code
            //var condiments = products
            //    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            //foreach (var p in condiments)
            //    Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
            #endregion

            #region Q6: Anonymous type (Name, Price, StockStatus)
            // Create an anonymous type that contains the product's name, price, and a stock status (e.g., "Available" if UnitsInStock > 0, otherwise "Out of Stock"). Print each product's name, price, and stock status.

            //code
            //var productStatus = products.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});

            //foreach (var p in productStatus)
            //    Console.WriteLine($"{p.Name} - {p.Price} - {p.StockStatus}");
            #endregion

            #region Q7: Product name with position (1-based)

            // Create an anonymous type that contains the product's name and its position in the original list (starting from 1). Print each product's position and name.

            //code
            //var indexedProducts = products.Select((p, i) => new
            //{
            //    Position = i + 1,
            //    Name = p.ProductName
            //});

            //foreach (var item in indexedProducts)
            //    Console.WriteLine($"{item.Position}. {item.Name}");
            #endregion


            #region Q8: Sort by Category asc then Price desc

            // Sort the products first by Category in ascending order, and then by UnitPrice in descending order. Print each product's category, name, and price.

            //code
            //var sortedProducts = products
            //    .OrderBy(p => p.Category)
            //    .ThenByDescending(p => p.UnitPrice);

            //foreach (var p in sortedProducts)
            //    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q9: Beverages sorted by stock desc
            // Get products in the "Beverages" category and sort them by UnitsInStock in descending order. Print each product's name and stock quantity.

            //code
            //var beverages = products
            //    .Where(p => p.Category == "Beverages")
            //    .OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in beverages)
            //    Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
            #endregion

            #region Q10: Query syntax orders from 1997+
            // Using query syntax, get orders with OrderDate in 1997 or later. Print each order's CustomerID and OrderDate.

            //code
            //var recentOrders =
            //    from o in orders
            //    where o.OrderDate.Year >= 1997
            //    select new { o.CustomerID, o.OrderDate };

            //foreach (var o in recentOrders)
            //    Console.WriteLine($"{o.CustomerID} - {o.OrderDate}");
            #endregion

            #region Q11: Show position with ProductName
            // Create an anonymous type that contains the product's name and its position in the original list (starting from 1). Print each product's position and name.

            //code

            //var posProducts = products.Select((p, i) => new
            //{
            //    Position = i + 1,
            //    Name = p.ProductName
            //});

            //foreach (var item in posProducts)
            //    Console.WriteLine($"{item.Position} - {item.Name}");
            #endregion

            #region Q12: Sort words by length then case-insensitive
            // Given an array of words, sort them first by their length in ascending order, and then by their value in a case-insensitive manner. Print each word.

            //code

            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = words
            //    .OrderBy(w => w.Length)
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in sortedWords)
            //    Console.WriteLine(w);
            #endregion


            #region Q13: Digits with second letter 'i' reversed
            // Given an array of digit names, get those that have 'i' as the second letter and reverse their order. Print each resulting digit name.
            //code

            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = digits
            //    .Where(d => d.Length > 1 && d[1] == 'i')
            //    .Reverse();

            //foreach (var d in result)
            //    Console.WriteLine(d);
            #endregion





        }
    }
}
