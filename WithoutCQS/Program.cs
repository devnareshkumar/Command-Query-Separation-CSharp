using System;
using System.Collections.Generic;
using System.Linq;

namespace CQS.WithoutCQS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== WITHOUT CQS: Mixed Responsibilities ===\n");
            Console.WriteLine("Demonstrating problems when queries have side effects\n");

            var cartService = new ShoppingCartService();

            // Add some items
            Console.WriteLine("Adding items to cart...\n");
            var item1 = cartService.AddItem("LAPTOP-001", 1, 1200.00m);
            Console.WriteLine($"Added: {item1.ProductId} - ${item1.Price}");

            var item2 = cartService.AddItem("MOUSE-001", 2, 25.00m);
            Console.WriteLine($"Added: {item2.ProductId} - ${item2.Price}\n");

            // Problem 1: Getting count has side effect
            Console.WriteLine("--- Problem 1: Hidden Side Effects ---");
            Console.WriteLine("Calling GetItemCount() twice...\n");

            var count1 = cartService.GetItemCount();
            Console.WriteLine($"First call to GetItemCount(): {count1}");

            var count2 = cartService.GetItemCount();
            Console.WriteLine($"Second call to GetItemCount(): {count2}");
            Console.WriteLine("❌ Results are different! GetItemCount() removes expired items.\n");

            Console.WriteLine(new string('-', 60) + "\n");

            // Problem 2: Getting AND removing
            Console.WriteLine("--- Problem 2: Query That Modifies State ---");
            var allItems1 = cartService.GetAllItems();
            Console.WriteLine($"Items before GetAndRemoveFirstItem(): {allItems1.Count}");

            var firstItem = cartService.GetAndRemoveFirstItem();
            Console.WriteLine($"Got first item: {firstItem?.ProductId}");

            var allItems2 = cartService.GetAllItems();
            Console.WriteLine($"Items after GetAndRemoveFirstItem(): {allItems2.Count}");
            Console.WriteLine("❌ Just checking first item also removed it!\n");

            Console.WriteLine(new string('-', 60) + "\n");

            Console.WriteLine("=== KEY PROBLEMS ===");
            Console.WriteLine("1. Methods that look like queries have hidden side effects");
            Console.WriteLine("2. Calling the same method twice gives different results");
            Console.WriteLine("3. Debugging is difficult - inspecting state changes it");
            Console.WriteLine("4. Testing is complicated - queries aren't pure");
            Console.WriteLine("5. Code behavior is unpredictable");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
