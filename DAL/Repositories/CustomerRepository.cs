using DAL.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new();
        private int _nextId = 1;                // There's no database, so we manage IDs in-memory

        public void Add(Customer customer)
        {
            customer.Id = _nextId++;
            _customers.Add(customer);
        }

        public IEnumerable<Customer> GetAll() => _customers;

        public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

        public void Update(Customer customer)
        {
            var existing = GetById(customer.Id);
            if (existing != null)
            {
                existing.Name = customer.Name;
                existing.Email = customer.Email;
            }
        }

        public void Delete(int id) => _customers.RemoveAll(c => c.Id == id);
    }
}
