using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class OrderController
    {
        Orders o = new Orders();

        public void AddOrder(Order order)
        {
            o.AddOrder(order);
        }

        public Order SearchOrder(string orderId)
        {
            return o.SearchOrder(orderId);
        }

        public List<Order> GetData(SqlCommand cmd)
        {
            return o.GetData(cmd);
        }

        public List<Order> GetAllData()
        {
            return o.GetAllData();
        }

        public List<Order> GetAllData(string customerId)
        {
            return o.GetAllData(customerId);
        }

        public bool SerchId(string id)
        {
            return o.SearchId(id);
        }

        public string GenerateId()
        {
            return o.GenerateId();
        }
    }
}
