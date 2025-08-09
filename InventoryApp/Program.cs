using System;

namespace InventoryApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "inventory.json";

            var app = new InventoryApp(filePath);

            Console.WriteLine("=== Seeding Sample Data ===");
            app.SeedSampleData();
            app.SaveData();

            // Simulate clearing memory (new session)
            app = new InventoryApp(filePath);

            Console.WriteLine("\n=== Loading Data from File ===");
            app.LoadData();

            Console.WriteLine("\n=== Printing All Items ===");
            app.PrintAllItems();
        }
    }
}
