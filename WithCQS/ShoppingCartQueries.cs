using System;
using System.Collections.Generic;
using System.Linq;

namespace CQS.WithCQS
{
    // QUERIES: Methods that return data without modifying anything
    public class ShoppingCartQueries
    {
        private List<CartItem> _items;

        public ShoppingCartQueries(List<CartItem> items)
        {
            _items = items;
        }

        // QUERY: Returns item without modifying anything
        public CartItem GetFirstItem()
        {
            return _items.FirstOrDefault();
        }

        // QUERY: Returns count without side effects
        public int GetItemCount()
        {
            return _items.Count;
        }

        // QUERY: Returns all items without modification
        public List<CartItem> GetAllItems()
        {
            // Return a copy to prevent external modification
            return _items.ToList();
        }

        // QUERY: Calculates total without changing anything
        public decimal GetTotalPrice()
        {
            return _items.Sum(item => item.Price * item.Quantity);
        }

        // QUERY: Checks if item exists without side effects
        public bool HasItem(string productId)
        {
            return _items.Any(i => i.ProductId == productId);
        }

        // QUERY: Gets specific item without modification
        public CartItem GetItemById(string productId)
        {
            return _items.FirstOrDefault(i => i.ProductId == productId);
        }

        // QUERY: Gets expired items count (doesn't remove them)
        public int GetExpiredItemCount()
        {
            return _items.Count(item => item.IsExpired());
        }
    }
}
