using System;

namespace CQS.WithCQS
{
    public class CartItem
    {
        public string ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.Now;

        // Query method on the model itself
        public bool IsExpired() => DateTime.Now - AddedAt > TimeSpan.FromHours(24);
    }
}
