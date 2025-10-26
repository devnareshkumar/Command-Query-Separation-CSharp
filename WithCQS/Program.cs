using System;
using System.Collections.Generic;

namespace CQS.WithCQS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== WITH CQS: Clear Separation of Concerns ===\n");
            Console.WriteLine("Demonstrating proper Command-Query Separation\n");

            var items = new List<CartItem>();
            var commands = new ShoppingCartCommands(items);
            var queries = new ShoppingCartQueries(items);

            // Commands: Change state, return nothing
            Console.WriteLine("--- Using Commands (State-Changing Operations) ---\n");

            commands.AddItem("LAPTOP-001", 1, 1200.00m);
            Console.WriteLine("✅ AddItem command executed (returns void)");

            commands.AddItem("MOUSE-001", 2, 25.00m);
            Console.WriteLine("✅ AddItem command executed (returns void)");

            commands.AddItem("KEYBOARD-001", 1, 75.00m);
            Console.WriteLine("✅ AddItem command executed (returns void)\n");

            Console.WriteLine(new string('-', 60) + "\n");

            // Queries: Return data, no side effects
            Console.WriteLine("--- Using Queries (State-Reading Operations) ---\n");

            var count = queries.GetItemCount();
            Console.WriteLine($"📊 GetItemCount query: {count} items");

            var total = queries.GetTotalPrice();
            Console.WriteLine($"💰 GetTotalPrice query: ${total:F2}");

            var firstItem = queries.GetFirstItem();
            Console.WriteLine($"🔍 GetFirstItem query: {firstItem?.ProductId}");

            // Call queries multiple times - always consistent!
            Console.WriteLine("\n--- Calling Queries Multiple Times ---\n");

            var count1 = queries.GetItemCount();
            var count2 = queries.GetItemCount();
            var count3 = queries.GetItemCount();

            Console.WriteLine($"GetItemCount (1st call): {count1}");
            Console.WriteLine($"GetItemCount (2nd call): {count2}");
            Console.WriteLine($"GetItemCount (3rd call): {count3}");
            Console.WriteLine("✅ All calls return same result - queries are predictable!\n");

            Console.WriteLine(new string('-', 60) + "\n");

            // Explicit state changes with commands
            Console.WriteLine("--- Explicit State Changes ---\n");

            Console.WriteLine($"Items before removal: {queries.GetItemCount()}");

            commands.RemoveItem("MOUSE-001");
            Console.WriteLine("✅ RemoveItem command executed");

            Console.WriteLine($"Items after removal: {queries.GetItemCount()}\n");

            Console.WriteLine(new string('-', 60) + "\n");

            // Show all items
            Console.WriteLine("--- Final Cart State ---\n");
            var allItems = queries.GetAllItems();
            foreach (var item in allItems)
            {
                Console.WriteLine($"  {item.ProductId}: {item.Quantity} x ${item.Price}");
            }

            Console.WriteLine($"\n📊 Total Items: {queries.GetItemCount()}");
            Console.WriteLine($"💰 Total Price: ${queries.GetTotalPrice():F2}");

            Console.WriteLine("\n" + new string('-', 60) + "\n");

            Console.WriteLine("=== CQS BENEFITS ===");
            Console.WriteLine("✅ Predictable: Queries always return same result");
            Console.WriteLine("✅ No Hidden Side Effects: Clear what each method does");
            Console.WriteLine("✅ Easy to Debug: Safely inspect state with queries");
            Console.WriteLine("✅ Better Testing: Commands and queries test independently");
            Console.WriteLine("✅ Thread Safe: Multiple threads can call queries safely");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
