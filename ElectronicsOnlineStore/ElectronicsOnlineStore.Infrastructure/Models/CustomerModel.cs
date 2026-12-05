using System;
using System.Collections.Generic;

namespace ElectronicsOnlineStore.Infrastructure
{
	public class CustomerModel
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }

		public virtual ICollection<OrderModel> Orders { get; set; }
		public virtual CustomerProfileModel CustomerProfile { get; set; }


		public CustomerModel( ElectronicsOnlineStore.Common.Customer customer) 
		{ 
			this.Id = customer.Id;
			this.Name = customer.Name;
			this.Email = customer.Email;
			this.Orders = new List<OrderModel>();
        }
	}
}
