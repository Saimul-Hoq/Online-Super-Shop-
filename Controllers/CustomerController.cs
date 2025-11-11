using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class CustomerController
    {
        Customers c = new Customers();

        public void AddCustomer(Customer customer)
        {
            c.AddCustomer(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            c.UpdateCustomer(customer);
        }

        public void DeleteCustomer(string userId)
        {
            c.DeleteCustomer(userId);
        }

        public Customer SearchCustomer(string userId)
        {
            return c.SearchCustomer(userId);
        }

        public List<Customer> GetData(SqlCommand cmd)
        {
            return c.GetData(cmd);
        }

        public List<Customer> GetAllData()
        {
            return c.GetAllData();
        }

        public bool SearchId(string id)
        {
            return c.SearchId(id);
        }

        public string GenerateId()
        {
            return c.GenerateId();
        }
    }
}
