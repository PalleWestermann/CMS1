using DAL.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public void CreateCustomer(string name, string email)
        {
            _repository.Add(new Customer { Name = name, Email = email });
            Console.WriteLine("Customer added successfully.");
        }

        public void ShowAllCustomers()
        {
            var customers = _repository.GetAll();
            Console.WriteLine("\n--- Customer List ---");
            foreach (var c in customers)
            {
                Console.WriteLine($"ID: {c.Id} | Name: {c.Name} | Email: {c.Email}");
            }
        }

        public void UpdateCustomer(int id, string newName, string newEmail)
        {
            _repository.Update(new Customer { Id = id, Name = newName, Email = newEmail });
        }

        public void RemoveCustomer(int id) => _repository.Delete(id);
    }
}
