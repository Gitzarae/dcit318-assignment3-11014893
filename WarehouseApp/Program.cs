using System;

namespace WarehouseApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new WareHouseManager();
            manager.SeedData();

            Console.WriteLine("\n--- Grocery Items ---");
            manager.PrintAllItems(manager.GetGroceriesRepo());

            Console.WriteLine("\n--- Electronic Items ---");
            manager.PrintAllItems(manager.GetElectronicsRepo());

            Console.WriteLine("\n--- Test Exceptions ---");

            // 1. Add duplicate
            try
            {
                manager.GetGroceriesRepo().AddItem(new GroceryItem(1, "Yoghurt", 20, DateTime.Now.AddDays(5)));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            // 2. Remove non-existent
            manager.RemoveItemById(manager.GetElectronicsRepo(), 99);

            // 3. Invalid quantity update
            try
            {
                manager.GetElectronicsRepo().UpdateQuantity(1, -5);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
