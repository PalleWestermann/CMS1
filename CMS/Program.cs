using DAL.Interfaces;
using DAL.Repositories;
using DAL.Services;
using System;

ICustomerRepository repo = new CustomerRepository();
ICustomerService service = new CustomerService(repo);

bool running = true;

while (running)
{
    Console.WriteLine("\n--- CRM Menu ---");
    Console.WriteLine("1. Add Customer");
    Console.WriteLine("2. List Customers");
    Console.WriteLine("3. Update Customer");
    Console.WriteLine("4. Delete Customer");
    Console.WriteLine("5. Exit");
    Console.Write("Select an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Enter Email: ");
            string email = Console.ReadLine() ?? "";
            service.CreateCustomer(name, email);
            break;

        case "2":
            service.ShowAllCustomers();
            break;

        case "3":
            Console.Write("Enter ID to update: ");
            int uId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Enter New Name: ");
            string uName = Console.ReadLine() ?? "";
            Console.Write("Enter New Email: ");
            string uEmail = Console.ReadLine() ?? "";
            service.UpdateCustomer(uId, uName, uEmail);
            break;

        case "4":
            Console.Write("Enter ID to delete: ");
            int dId = int.Parse(Console.ReadLine() ?? "0");
            service.RemoveCustomer(dId);
            break;

        case "5":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}