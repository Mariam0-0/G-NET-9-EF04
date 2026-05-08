using G_NET_9_EF04.Models;

namespace G_NET_9_EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppDBContext();

            #region Seeding Manager & Branch

            //var managers = new Manager[]
            //{
            //    new Manager { FullName = "John Smith", Email = "john.smith@bank.com", PhoneNumber = "1234567890", HireDate = new DateTime(2020, 1, 15) },
            //    new Manager { FullName = "Sarah Johnson", Email = "sarah.johnson@bank.com", PhoneNumber = "0987654321", HireDate = new DateTime(2019, 6, 20) },
            //    new Manager { FullName = "Michael Brown", Email = "michael.brown@bank.com", PhoneNumber = "1122334455", HireDate = new DateTime(2021, 3, 10) }
            //};

            //db.Managers.AddRange(managers);
            //db.SaveChanges();

            //db.Branches.AddRange(
            //    new Branch { Name = "Downtown Branch", Address = "123 Main Street, Downtown", PhoneNumber = "555-0101", ManagerId = managers[0].Id },
            //    new Branch { Name = "Uptown Branch", Address = "456 Oak Avenue, Uptown", PhoneNumber = "555-0102", ManagerId = managers[1].Id },
            //    new Branch { Name = "Westside Branch", Address = "789 Pine Road, Westside", PhoneNumber = "555-0103", ManagerId = managers[2].Id }
            //);

            //db.SaveChanges();

            //Console.WriteLine($"Seeded {db.Managers.Count()} managers and {db.Branches.Count()} branches");
            #endregion
        }
    }
}
