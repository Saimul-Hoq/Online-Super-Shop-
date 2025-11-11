using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Orders:IOrders
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddOrder(Order order)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO OrderHistory values (@orderId, @customerId, @orderDate, @amount);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@orderId", order.OrderId);
            cmd.Parameters.AddWithValue("@customerId", order.CustomerId);
            cmd.Parameters.AddWithValue("@orderDate", order.OrderDate);
            cmd.Parameters.AddWithValue("@amount", order.Amount);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

        public Order SearchOrder(string orderId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM OrderHistory WHERE orderId=@orderId;");
            cmd.CommandType = System.Data.CommandType.Text ;
            cmd.Parameters.AddWithValue("@orderId", orderId);
            List<Order> orderList = GetData(cmd);
            if(orderList.Count > 0)
            {
                return orderList[0];
            }
            else
            {
                return null;
            }
        }

        public bool SearchId(string id)
        {
            if(SearchOrder(id)==null)
            {
                return false;
            }
            else
            {
                return true; 
            }
        }

        public List<Order> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Order> orderList = new List<Order>();
            using(reader)
            {
                while (reader.Read())
                {
                    Order order = new Order();
                    order.OrderId = reader.GetString(0);
                    order.CustomerId = reader.GetString(1);
                    order.OrderDate = reader.GetString(2);
                    order.Amount = reader.GetInt32(3);

                    orderList.Add(order);
                }

                reader.Close();
            }

            cmd.Connection.Close();
            return orderList;
        }

        public List<Order> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM OrderHistory;");
            cmd.CommandType = System.Data.CommandType.Text;
            List<Order> orderList = GetData(cmd);
            return orderList;
        }

        public List<Order> GetAllData(string customerId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM OrderHistory where customerId=@customerId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@customerId", customerId);
            List<Order> orderList = GetData(cmd);
            return orderList;
        }
        public string GenerateId()
        {

            SqlCommand cmd = sda.GetQuery("select count(orderId) from OrderHistory;");
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int i = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            i++;
            string id = "O" + i.ToString();
            while (SearchId(id))
            {
                i++;
                id = "O" + i.ToString();
            }
            return id;
        }
    }
}
