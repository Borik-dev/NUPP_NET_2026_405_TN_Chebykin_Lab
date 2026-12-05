using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ElectronicsOnlineStore.Infrastructure
{

    public class CustomerProfileModel
    {
        [Key, ForeignKey("Customer")]
        public Guid Id { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string PhoneNumber { get; set; }


        public virtual CustomerModel Customer { get; set; }


        public CustomerProfileModel(Guid id, string address, string phoneNumber)
        {
            this.Id = id;
            this.Address = address;
            this.PhoneNumber = phoneNumber;
        }
    }
}