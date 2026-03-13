using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace storeProject.Models
{
    public class Cart
    {
        public int Id { get; set; }

        [ForeignKey("customer")]
        public int CustomerId { get; set; }
        public Customer customer { get; set; }

        public ICollection<CartItem> cartItems { get; set; }
    }
}
