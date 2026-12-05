using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;


namespace ElectronicsOnlineStore.Infrastructure
{
    public class ProductModel
    {
        //властивості продукту
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }

        public decimal Price { get; set; }

        public float Weight { get; set; }

        public virtual ICollection<OrderItemModel> OrderItems { get; set; }

        public ProductModel(Guid id, string name, decimal price, float weight)
        {
            this.Id = id;
            this.Name = name;
            this.Price = price;
            this.Weight = weight;
            this.OrderItems = new List<OrderItemModel>();
        }
    }
}