using DAL.Interfaces;
using DAL.Repositories;
using DAL.Services;
using System;

ICustomerRepository repo = new CustomerRepository();    // Dependency Injection: Repository is created and passed to Service. Actual implementation can be swapped easily
                                                        // (e.g., with a database-backed repository) without changing the service or UI code.
ICustomerService service = new CustomerService(repo);  // Dependency Injection: Service depends on Repository

// Go to bottom to see further explanation of the code.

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

    /*      * Explanation:
     * - The program uses a simple console menu to interact with the user.
     * - It demonstrates the use of Dependency Injection by creating the repository and service instances at the start and passing them around.
     * - The service layer abstracts away the details of how customers are stored and managed, allowing for easy changes to the underlying data storage without affecting the UI code.
     * - The repository manages an in-memory list of customers, simulating a database for demonstration purposes.
     */

    /* Key Concepts Applied:
        Encapsulation: The CustomerRepository hides how data is stored.

        Dependency Injection: The CustomerService receives its repository through the constructor, making the code testable.

        Separation of Concerns: The UI handles Console.ReadLine, while the Service handles the logic. */
}