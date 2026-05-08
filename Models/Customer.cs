using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF04.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CustomerType { get; set; }
        public string NationalId { get; set; }


        // Account - AccountCustomer - Customer
        public ICollection<AccountCustomer> AccountCustomers { get; set; }

    }
}
