using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface IOrders
    {
        void AddOrder(Order order);

        Order SearchOrder(string orderId);
        List<Order> GetData(SqlCommand cmd);
        List<Order> GetAllData();
        List<Order> GetAllData(string customerId);
        bool SearchId(string id);
        string GenerateId();

    }
}
