using G_NET_9_EF04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF04
{
    internal class AppDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Create DB
            // Connection String
            optionsBuilder.UseSqlServer("Server=MAYS\\MSSQLSERVER1; Database=EFCore04; Trusted_Connection=True; TrustServerCertificate=True;")
        .EnableSensitiveDataLogging();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Branch - Manager
            modelBuilder.Entity<Branch>()
                .HasOne(B => B.BranchManager)
                .WithOne(M => M.BranchManager)
                .HasForeignKey<Branch>(B => B.ManagerId);
            #endregion

            #region Branch - Account
            modelBuilder.Entity<Account>()
                .HasOne(A => A.AccountBranch)
                .WithMany(B => B.BranchAccounts)
                .HasForeignKey(A => A.BranchCode);

            #endregion

            #region Account - Transaction
            modelBuilder.Entity<Account>()
                .HasMany(A => A.Transactions)
                .WithOne(T => T.TransactionAccount)
                .HasForeignKey(T => T.AccountId);

            #endregion

            #region Account - AccountCustomer - Customer
            modelBuilder.Entity<AccountCustomer>().HasKey(E => new { E.AccountId , E.CustomerId });
            #endregion
        }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AccountCustomer> AccountCustomers { get; set; }
    }
}
