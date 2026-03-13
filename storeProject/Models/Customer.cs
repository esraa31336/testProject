using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace storeProject.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime RegisterDate { get; set; }
        public Cart cart {  get; set; }


        [ForeignKey("roles")]
        public int RoleId { get; set; }
        public Roles roles { get; set; }
        public ICollection<Order> orders { get; set; }
        public ICollection<Review> reviews { get; set; }
        public ICollection<Payment> payments { get; set; }
        public ICollection<CustomerPhone> customerPhones { get; set; }
    }
}
