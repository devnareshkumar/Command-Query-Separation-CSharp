using System;
using System.Collections.Generic;
using System.Linq;

namespace CQS.WithoutCQS
{
    // This class VIOLATES CQS by mixing commands and queries
    public class ShoppingCartService
    {
        private List<CartItem> _items = new List<CartItem>();

        // VIOLATION: Returns data AND modifies state
        public CartItem GetAndRemoveFirstItem()
        {
            if (_items.Count == 0)
                return null;

            var item = _items[0];
            _items.RemoveAt(0);  // Hidden side effect!
            return item;
        }

        // VIOLATION: Modifies state AND returns data
        public CartItem AddItem(string productId, int quantity, decimal price)
        {
            var newItem = new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                Price = price
            };

            _items.Add(newItem);  // State change
            return newItem;  // Also returns data - violates CQS
        }

        // VIOLATION: Checking count has hidden side effect
        public int GetItemCount()
        {
            // Hidden side effect: removes expired items while counting!
            _items.RemoveAll(item => item.IsExpired());
            return _items.Count;
        }

        // This one is fine - pure query
        public List<CartItem> GetAllItems()
        {
            return _items;
        }
    }

    public class CartItem
    {
        public string ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.Now;

        // Mark items as expired after 24 hours (for demonstration)
        public bool IsExpired() => DateTime.Now - AddedAt > TimeSpan.FromHours(24);
    }
}
