using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security;

namespace ElectronicsOnlineStore.Infrastructure
{
    public class OrderItemModel
    {
        [Key]
        public Guid Id { get; set; }
        [ForeignKey("Order")]
        public Guid OrderId { get; set; }
        [ForeignKey("Product")]
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public virtual OrderModel Order { get; set; }
        public virtual ProductModel Product { get; set; }

        public OrderItemModel(Guid id, Guid orderId, Guid productId, int quantity, decimal price)
        {
            this.Id = id;
            this.OrderId = orderId;
            this.ProductId = productId;
            this.Quantity = quantity;
            this.Price = price;
        }

    }
}