using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace ElectronicsOnlineStore.Infrastructure
{
    public class OrderModel
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime OrderDate { get; set; }
        public Guid CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual CustomerModel Customer { get; set; }
        public virtual ICollection<OrderItemModel> Items { get; set; }


        public OrderModel(Guid id, DateTime orderDate, Guid customerId)
        {
            this.Id = id;
            this.OrderDate = orderDate;
            this.CustomerId = customerId;
            this.Items = new List<OrderItemModel>();
        }


    }


}