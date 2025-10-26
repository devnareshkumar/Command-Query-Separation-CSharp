using System;
using System.Collections.Generic;
using System.Linq;

namespace CQS.WithCQS
{
    // COMMANDS: Methods that change state but return nothing (void)
    public class ShoppingCartCommands
    {
        private List<CartItem> _items;

        public ShoppingCartCommands(List<CartItem> items)
        {
            _items = items;
        }

        // COMMAND: Adds item, returns nothing
        public void AddItem(string productId, int quantity, decimal price)
        {
            var newItem = new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                Price = price
            };

            _items.Add(newItem);
        }

        // COMMAND: Removes item, returns nothing
        public void RemoveItem(string productId)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        // COMMAND: Clears cart, returns nothing
        public void ClearCart()
        {
            _items.Clear();
        }

        // COMMAND: Removes expired items, returns nothing
        public void RemoveExpiredItems()
        {
            _items.RemoveAll(item => item.IsExpired());
        }

        // COMMAND: Updates quantity, returns nothing
        public void UpdateQuantity(string productId, int newQuantity)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                item.Quantity = newQuantity;
            }
        }
    }
}
