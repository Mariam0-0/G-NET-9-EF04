using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF04.Models
{
    //[PrimaryKey(nameof(AccountId) , nameof(CustomerId))]
    public class AccountCustomer
    {
        public int AccountId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public string OwnershipType { get; set; }
        public string AccountStatus { get; set; }

        // relation
        public Account Account { get; set; }
        public Customer Customer { get; set; }
    }
}
