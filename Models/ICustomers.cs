using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface ICustomers
    {
        void AddCustomer(Customer customer);
        void DeleteCustomer(string userId);
        void UpdateCustomer(Customer customer);
        Customer SearchCustomer(string userId);
        List<Customer> GetData(SqlCommand cmd);
        List<Customer> GetAllData();
        bool SearchId(string id);
        string GenerateId();

    }
}
