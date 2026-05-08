using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF04.Models
{
    public class Branch
    {
        [Key]
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }


        // relations 
        // Manager - Branch 
        public Manager BranchManager { get; set; }
        public int ManagerId { get; set; }

        // Branch - Account
        public ICollection<Account> BranchAccounts { get; set; } = new HashSet<Account>();

    }
}
