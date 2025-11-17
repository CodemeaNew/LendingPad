using System;
using System.Collections.Generic;
using System.Linq;
using Common.Extensions;

namespace BusinessEntities
{
    public class OrderItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class Order : IdObject
    {
        private readonly List<OrderItem> _items = new List<OrderItem>();

        public string CustomerName { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public IEnumerable<OrderItem> Items { get => _items; private set => _items.Initialize(value); }

        public decimal Total => _items.Sum(i => i.UnitPrice * i.Quantity);

        public void SetCustomerName(string name)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("CustomerName was not provided.");
            CustomerName = name;
        }

        public void SetItems(IEnumerable<OrderItem> items)
        {
            _items.Initialize(items);
        }
    }
}
