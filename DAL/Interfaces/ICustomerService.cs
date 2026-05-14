using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ICustomerService
    {
        void CreateCustomer(string name, string email);
        void ShowAllCustomers();
        void UpdateCustomer(int id, string newName, string newEmail);
        void RemoveCustomer(int id);
    }
}
