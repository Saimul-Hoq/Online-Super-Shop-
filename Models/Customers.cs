using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Customers: ICustomers
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddCustomer(Customer customer)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Customer VALUES (@customerId, @name, @email, @phoneNumber, @totalOrderAmount, @totalOrderCount, @address, @registerDate);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@customerId", customer.UserId);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@email", customer.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", customer.PhoneNumber);
            cmd.Parameters.AddWithValue("@totalOrderAmount", customer.TotalOrderAmount);
            cmd.Parameters.AddWithValue("@totalOrderCount", customer.TotalOrderCount);
            cmd.Parameters.AddWithValue("@address", customer.Address);
            cmd.Parameters.AddWithValue("@registerDate", customer.RegisterDate);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

        public void DeleteCustomer(string userId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Customer WHERE customerId=@customerId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@customerId", userId);
            
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateCustomer(Customer customer)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Customer SET name=@name, email=@email, phoneNumber=@phoneNumber, totalOrderAmount=@totalOrderAmount, totalOrderCount=@totalOrderCount, address=@address, registerDate=@registerDate WHERE customerId=@customerId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@customerId", customer.UserId);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@email", customer.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", customer.PhoneNumber);
            cmd.Parameters.AddWithValue("@totalOrderAmount", customer.TotalOrderAmount);
            cmd.Parameters.AddWithValue("@totalOrderCount", customer.TotalOrderCount);
            cmd.Parameters.AddWithValue("@address", customer.Address);
            cmd.Parameters.AddWithValue("@registerDate", customer.RegisterDate);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Customer SearchCustomer(string userId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Customer WHERE customerId=@customerId;");
            cmd.CommandType= System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@customerId", userId);
            List<Customer> customerList = GetData(cmd);
            if(customerList.Count > 0)
            {
                return customerList[0];
            }
            else
            {
                return null;
            }
        }

        public List<Customer> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Customer;");
            cmd.CommandType= System.Data.CommandType.Text;
            List<Customer> customerList = GetData(cmd);
            return customerList;
        }
        public List<Customer> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Customer> customerList = new List<Customer>();

            using(reader)
            {
                while (reader.Read())
                {
                    Customer customer = new Customer();
                    customer.UserId = reader.GetString(0);
                    customer.Name = reader.GetString(1);
                    customer.Email = reader.GetString(2);
                    customer.PhoneNumber = reader.GetString(3);
                    customer.TotalOrderAmount = reader.GetInt32(4);
                    customer.TotalOrderCount = reader.GetInt32(5);
                    customer.Address = reader.GetString(6);
                    customer.RegisterDate = reader.GetString(7);

                    customerList.Add(customer);
                }

                reader.Close();
            }

            cmd.Connection.Close();
            return customerList;
        }

        public bool SearchId(string id)
        {
            if(SearchCustomer(id)==null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public string GenerateId()
        {
            
            SqlCommand cmd = sda.GetQuery("select count(customerId) from Customer;");
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int i = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            i++;
            string id = "C-" + i.ToString();
            while(SearchId(id))
            {
                i++;
                id = "C-" + i.ToString();
            }
            return id;
        }
    }
}
