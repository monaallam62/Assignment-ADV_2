using System;
using System.Collections.Generic;
using Assignment_ADV_2.ProductsInfo;
namespace Assignment_ADV_2
{
    internal class Program
    {
        static List<Product> catalog = new List<Product>
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };

        static void Main(string[] args)
        {
            Console.WriteLine("==================== TASK 01: SMART PRODUCT SEARCH ====================");
            ExecuteTask01();

            Console.WriteLine("\n==================== TASK 03: CUSTOM REPORT GENERATOR ====================");
            Console.WriteLine("--- 3.1 Print Reports ---");
            ExecuteTask03_PrintReports();

            Console.WriteLine("\n--- 3.2 Transform Products ---");
            ExecuteTask03_TransformProducts();

            Console.WriteLine("\n--- 3.3 Filter Products ---");
            ExecuteTask03_FilterProducts();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // ==================== TASK 01  ====================
        static void ExecuteTask01()
        {
            var searchService = new ProductSearchService();

            var electronics = searchService.SearchProducts(catalog, p => p.Category == "Electronics");
            Console.WriteLine("--- Electronics ---");
            foreach (var p in electronics)
                Console.WriteLine($"- {p.Name} - ${p.Price} (Stock: {p.Stock})");

            var cheapProducts = searchService.SearchProducts(catalog, p => p.Price < 50);
            Console.WriteLine("\n--- Under $50 ---");
            foreach (var p in cheapProducts)
                Console.WriteLine($"- {p.Name} - ${p.Price} (Stock: {p.Stock})");

            var inStock = searchService.SearchProducts(catalog, p => p.Stock > 0);
            Console.WriteLine("\n--- In Stock ---");
            foreach (var p in inStock)
                Console.WriteLine($"- {p.Name} - ${p.Price} (Stock: {p.Stock})");

            var clothingUnder100 = searchService.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            Console.WriteLine("\n--- Clothing Under $100 ---");
            foreach (var p in clothingUnder100)
                Console.WriteLine($"- {p.Name} - ${p.Price} (Stock: {p.Stock})");
        }

        // ==================== TASK 03.1  ====================
        static void ExecuteTask03_PrintReports()
        {
            var reportService = new ReportService();

            Console.WriteLine("--- Short Report ---");
            reportService.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n--- Detailed Report ---");
            reportService.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
        }

        // ==================== TASK 03.2  ====================
        static void ExecuteTask03_TransformProducts()
        {
            var reportService = new ReportService();

            var summaries = reportService.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            Console.WriteLine("--- Summary List ---");
            foreach (var summary in summaries)
                Console.WriteLine(summary);

            var priceLabels = reportService.TransformProducts(catalog, p => new { p.Name, Label = p.Price > 100 ? "Expensive!" : "Affordable" });
            Console.WriteLine("\n--- Price Labels ---");
            foreach (var item in priceLabels)
                Console.WriteLine($"{item.Name}: {item.Label}");
        }

        // ==================== TASK 03.3  ====================
        static void ExecuteTask03_FilterProducts()
        {
            var reportService = new ReportService();

            var lowStockProducts = reportService.FilterProducts(catalog, p => p.Stock < 20);
            Console.WriteLine("--- Low-Stock Alert ---");
            foreach (var p in lowStockProducts)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
        }
    }
}
