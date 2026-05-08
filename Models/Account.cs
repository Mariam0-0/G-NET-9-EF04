using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF04.Models
{
    public class Account
    {
        [Key]
        public int AccountNumber { get; set; }

        public decimal CurrentBalance { get; set; }
        public string AccountType { get; set; }
        public DateTime MyProperty { get; set; }


        // relations 

        // Branch - Account
        public Branch AccountBranch { get; set; }
        public int BranchId { get; set; }

        // Account - Transaction
        public ICollection<Transaction> Transactions { get; set; }

        // Account - AccountCustomer - Customer
        public ICollection<AccountCustomer> AccountCustomers { get; set; }
    }
}
