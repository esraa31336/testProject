using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace storeProject.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }


        [ForeignKey("order")]
        public int OrderId { get; set; }
        public Order order { get; set; }


        [ForeignKey("product")]
        public int ProductId { get; set; }
        public Product product { get; set; }


    }
}
