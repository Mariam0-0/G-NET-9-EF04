using G_NET_9_EF04.Models;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Identity.Client;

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
            //    new Branch { Code = "BR001", Name = "Downtown Branch", Address = "123 Main Street, Downtown", PhoneNumber = "555-0101", ManagerId = managers[0].Id },
            //    new Branch { Code = "BR002", Name = "Uptown Branch", Address = "456 Oak Avenue, Uptown", PhoneNumber = "555-0102", ManagerId = managers[1].Id },
            //    new Branch { Code = "BR003", Name = "Westside Branch", Address = "789 Pine Road, Westside", PhoneNumber = "555-0103", ManagerId = managers[2].Id }
            //);

            //db.SaveChanges();

            //Console.WriteLine($"Seeded {db.Managers.Count()} managers and {db.Branches.Count()} branches");
            #endregion

            #region Part 03

            bool isEnd = false;
            while (!isEnd)
            {
                printMenu();
                while (true)
                {
                    string choice = GetValidMenuChoice();
                    if (choice == "1")
                    {
                        AddNewCustomer(db);
                        break;

                    }
                    else if (choice == "2")
                    {
                        OpenNewAccount(db);
                        break;

                    }
                    else if (choice == "3")
                    {
                        UpdateAccountStatus(db);
                        break;

                    }
                    else if (choice == "4")
                    {
                        RemoveAccount(db);
                        break;

                    }
                    else if (choice == "5")
                    {
                        ListAllCustomers(db);
                        break;

                    }
                    else if (choice == "6")
                    {
                        Console.WriteLine("Thank You For Using Our Program ^_^");
                        Console.WriteLine("Terminating...");
                        isEnd = true;
                        break; 
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Invalid input, Please enter a number (1-6) only.");
                        Console.WriteLine();

                        break;
                    }


                }
            }


            #endregion
        }
        static void printMenu()
        {

            Console.WriteLine("======================================");
            Console.WriteLine("     National Bank - Management");
            Console.WriteLine("======================================");
            Console.WriteLine(" 1) Add a new Customer.");
            Console.WriteLine(" 2) Open a new Account for a Customer.");
            Console.WriteLine(" 3) Update Account Status (Active/Closed).");
            Console.WriteLine(" 4) Remove an Account from a Customer.");
            Console.WriteLine(" 5) List all Customers (with Accounts).");
            Console.WriteLine(" 6) Exit.");
            Console.WriteLine("======================================");


        }
        static string GetValidMenuChoice()
        {
            while (true)
            {
                Console.Write("\nEnter choice (1-6): ");
                string choice = Console.ReadLine();

                if (choice == "1" || choice == "2" || choice == "3" ||
                    choice == "4" || choice == "5" || choice == "6")
                {
                    return choice;
                }
                else
                {
                    Console.WriteLine("\nInvalid input! Please enter a number between 1 and 6 only.");
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                    Console.Clear();
                    printMenu();
                }
            }
        }

        static void PauseBeforeMenu()
        {
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }

        static void AddNewCustomer(AppDBContext db)
        {
            string name, email, phone, address, nationalId;
            DateTime DOB;

            Console.WriteLine("--- Add New Customer ---");
            Console.Write("Full Name        : ");
            name = Console.ReadLine();
            Console.Write("National ID      : ");
            nationalId = Console.ReadLine();
            DOB = GetValidDate("Date Of Birth (yyyy-MM-dd): ");
            Console.Write("Email            : ");
            email = Console.ReadLine();
            Console.Write("Phone            : ");
            phone = Console.ReadLine();
            Console.Write("Address          : ");
            address = Console.ReadLine();

            string customerType;
            while (true)
            {
                Console.WriteLine("Customer Type: ");
                Console.WriteLine(" 1) Individual");
                Console.WriteLine(" 2) Business");
                Console.Write("Choice: ");

                string customerTypeChoice = Console.ReadLine();
                if (customerTypeChoice == "1")
                    customerType = "Individual";
                else if (customerTypeChoice == "2")
                    customerType = "Business";
                else
                {
                    Console.WriteLine("Invalid Choice. Choose 1 or 2 ...");
                    continue;
                }
                break;
            }
            var customer = new Customer()
            {
                FullName = name,
                NationalId = nationalId,
                DateOfBirth = DOB,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType,
            };
            db.Customers.Add(customer);
            db.SaveChanges();

            Console.WriteLine($"Customer Created Successfully. CustomerID = {customer.Id}");
            PauseBeforeMenu();

        }

        static DateTime GetValidDate(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime date))
                {
                    return date.Date;
                }

                Console.WriteLine("Invalid date format! Please use a valid date (e.g., 2000-01-25)");
            }
        }
        
        static void OpenNewAccount (AppDBContext db)
        {
            Console.WriteLine("--- Open New Account ---");
            Console.Write("Account Number : ");
            int.TryParse(Console.ReadLine(), out int accountNumber);
            string accountType;
            while (true)
            {
                Console.WriteLine("Account Type: ");
                Console.WriteLine("     1) Savings");
                Console.WriteLine("     2) Current");
                Console.WriteLine("     3) Business");
                Console.Write("Choice (1-3): ");
                string typeNumber = Console.ReadLine();
                if (typeNumber == "1")
                    accountType = "Savings";
                else if (typeNumber == "2")
                    accountType = "Current";
                else if (typeNumber == "3")
                    accountType = "Business";
                else
                {
                    Console.WriteLine("Invalid input. Enter 1, 2 or 3...");
                    continue;
                }
                break;

            }
            Console.Write("Branch Code: ");
            string branchCode = Console.ReadLine();

            Console.Write("Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid Customer ID format!");
                PauseBeforeMenu();
                return;
            }

            string ownershipRole;
            while (true)
            {
                Console.WriteLine("Ownership Role: ");
                Console.WriteLine("     1) Primary");
                Console.WriteLine("     2) CoHolder");
                Console.Write("Choice (1 or 2): ");
                string role = Console.ReadLine();
                if (role == "1")
                    ownershipRole = "Primary";
                else if (role == "2")
                    ownershipRole = "CoHolder";
                else
                {
                    Console.WriteLine("Invalid input. Enter 1 or 2...");
                    continue;
                }
                break;
            }


            Console.WriteLine("\nValidating Data for Account Creation ... ");
            var branch = db.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch == null)
            {
                Console.WriteLine("Branch does not exist!");
                PauseBeforeMenu();
                return;
            }
            var customer = db.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer does not exist!");
                PauseBeforeMenu();
                return;
            }
            if (db.Accounts.Any(a => a.AccountNumber == accountNumber))
            {
                Console.WriteLine("Account number already exists!");
                PauseBeforeMenu();
                return;
            }
            var account = new Account()
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branchCode,
                OpeningDate = DateTime.Now,
                CurrentBalance = 0,
                
            };
            db.Accounts.Add(account);
            db.SaveChanges();
            var accCust = new AccountCustomer()
            {
                CustomerId = customer.Id,
                OwnershipStartDate = DateTime.Now,
                OwnershipType = ownershipRole,
                AccountStatus = "Active",
                AccountId = accountNumber,
            };
            db.AccountCustomers.Add(accCust);
            db.SaveChanges();


            Console.WriteLine($"\n✓ Account created successfully!");
            Console.WriteLine($"  Account Number: {accountNumber}");
            Console.WriteLine($"  Customer: {customer.FullName}");
            Console.WriteLine($"  Branch: {branch.Name}");
            Console.WriteLine($"  Account Type: {accountType}");
            Console.WriteLine($"  Ownership Role: {ownershipRole}");

            PauseBeforeMenu();
        }
    
        static void UpdateAccountStatus(AppDBContext db)
        {
            Console.WriteLine("--- Update Account Status ---");
            Console.Write("Account Number : ");
            if (!int.TryParse(Console.ReadLine(), out int accountNum))
            {
                Console.WriteLine("Invalid Account Number format!");
                PauseBeforeMenu();
                return;
            }
            Console.Write("Customer ID : ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid Customer ID format!");
                PauseBeforeMenu();
                return;
            }





            if (!db.Accounts.Any(a => a.AccountNumber == accountNum))
            {
                Console.WriteLine("Account number does not exists");
                PauseBeforeMenu();
                return;
            }

            var customer = db.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer does not exist!");
                PauseBeforeMenu();
                return;
            }

            string newStatus;
            while (true)
            {
                Console.WriteLine("New Status:");
                Console.WriteLine("     1) Active");
                Console.WriteLine("     2) Closed");
                Console.Write("Choice (1 or 2): ");
                string status = Console.ReadLine();
                if (status == "1")
                    newStatus = "Active";
                else if (status == "2")
                    newStatus = "Closed";
                else
                {
                    Console.WriteLine("Invalid input. Enter i or 2");
                    continue;
                }
                break;
            }

            var accountCustomer = db.AccountCustomers.Find(accountNum, customerId);
            if (accountCustomer != null)
            {
                if (accountCustomer.AccountStatus == newStatus)
                {
                    Console.WriteLine($"\nAccount is already {newStatus}. No changes made.");
                }
                else
                {
                    accountCustomer.AccountStatus = newStatus;
                    db.SaveChanges();
                    Console.WriteLine($"\n✓ Status updated to: {newStatus}");
                }
            }
            else
            {
                Console.WriteLine($"\nAccount {accountNum} is not linked to Customer ID {customerId}!");
            }

            PauseBeforeMenu() ;
        }
    
        static void RemoveAccount(AppDBContext db)
        {
            Console.WriteLine("--- Remove Account From Customer ---");
            Console.Write("Account Number : ");
            if (!int.TryParse(Console.ReadLine(), out int accountNum))
            {
                Console.WriteLine("\nInvalid Account Number format!\n");
                PauseBeforeMenu();
                return;
            }
            Console.Write("Customer ID : ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("\nInvalid Customer ID format!\n");
                PauseBeforeMenu();
                return;
            }
            var accountCustomer = db.AccountCustomers.Find(accountNum, customerId);
            if (accountCustomer != null)
            {
                Console.WriteLine("\nOwnership link detected...");
                db.AccountCustomers.Remove(accountCustomer);
                db.SaveChanges();
                Console.WriteLine("\nOwnership link deleted successfully!");

            }
            else
            {
                Console.WriteLine("\nNo Ownership was detected. Nothing deleted.");

            }
            PauseBeforeMenu();
        }

        static void ListAllCustomers(AppDBContext db)
        {
            Console.WriteLine("\n--- List All Customers (with Accounts) ---");
            Console.WriteLine("==========================================");

            var customers = db.Customers
                .Select(c => new
                {
                    Customer = c,
                    AccountCustomers = db.AccountCustomers
                        .Where(ac => ac.CustomerId == c.Id)
                        .Select(ac => new
                        {
                            ac.Account,
                            ac.OwnershipType,
                            ac.AccountStatus,
                            ac.OwnershipStartDate
                        })
                        .ToList()
                })
                .ToList();

            if (!customers.Any())
            {
                Console.WriteLine("No customers found in the database.");
                PauseBeforeMenu();
                return;
            }

            foreach (var customerData in customers)
            {
                var customer = customerData.Customer;

                Console.WriteLine($"\n┌─────────────────────────────────────────────────────────────┐");
                Console.WriteLine($"│ Customer ID: {customer.Id,-57} │");
                Console.WriteLine($"│ Name:        {customer.FullName,-57} │");
                Console.WriteLine($"│ National ID: {customer.NationalId,-57} │");
                Console.WriteLine($"│ Email:       {customer.Email,-57} │");
                Console.WriteLine($"│ Phone:       {customer.PhoneNumber,-57} │");
                Console.WriteLine($"│ Address:     {customer.Address,-57} │");
                Console.WriteLine($"│ Type:        {customer.CustomerType,-57} │");

                if (customer.DateOfBirth != DateTime.MinValue)
                    Console.WriteLine($"│ DOB:         {customer.DateOfBirth:yyyy-MM-dd,-57} │");

                Console.WriteLine($"├─────────────────────────────────────────────────────────────┤");

                if (customerData.AccountCustomers.Any())
                {
                    Console.WriteLine($"│ Accounts:                                                    │");
                    foreach (var acc in customerData.AccountCustomers)
                    {
                        Console.WriteLine($"│   ┌─────────────────────────────────────────────────────┐ │");
                        Console.WriteLine($"│   │ Account Number: {acc.Account.AccountNumber,-39} │ │");
                        Console.WriteLine($"│   │ Type:           {acc.Account.AccountType,-39} │ │");
                        Console.WriteLine($"│   │ Balance:        {acc.Account.CurrentBalance:C,-39} │ │");
                        Console.WriteLine($"│   │ Ownership:      {acc.OwnershipType,-39} │ │");
                        Console.WriteLine($"│   │ Status:         {acc.AccountStatus,-39} │ │");
                        Console.WriteLine($"│   │ Since:          {acc.OwnershipStartDate:yyyy-MM-dd,-39} │ │");
                        Console.WriteLine($"│   └─────────────────────────────────────────────────────┘ │");
                    }
                }
                else
                {
                    Console.WriteLine($"│ No accounts found for this customer.                         │");
                }

                Console.WriteLine($"└─────────────────────────────────────────────────────────────┘");
            }

            Console.WriteLine($"\n✓ Total Customers: {customers.Count}");
            Console.WriteLine($"✓ Total Accounts: {db.Accounts.Count()}");

            PauseBeforeMenu();
        }
    }
}
