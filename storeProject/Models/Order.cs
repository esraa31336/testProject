using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace storeProject.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string OrderStatus { get; set; }
        public Shipping shipping { get; set; }

        [ForeignKey("customer")]
        public int CustomerId { get; set; }
        public Customer customer { get; set; }


        [ForeignKey("Address")]
        public int AddressId { get; set; }
        public Address address { get; set; }
        public virtual ICollection<OrderItem> orderItem { get; set; }
        public ICollection<Payment> payments { get; set; }
    }
}
