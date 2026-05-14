using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    /// <summary>
    /// The repository handles the storage logic.By using an interface, you can easily 
    /// swap this "In-Memory" version for a SQL Server implementation later.
    /// </summary>
    public interface ICustomerRepository
    {
        void Add(Customer customer);
        IEnumerable<Customer> GetAll();
        Customer? GetById(int id);
        void Update(Customer customer);
        void Delete(int id);
    }
}
