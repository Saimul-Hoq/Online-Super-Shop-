using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Order
    {
        private string orderId;
        private string customerId;
        private string orderDate;
        private int amount;

        public Order()
        {
        }

        public Order(string orderId, string customerId, string orderDate, int amount)
        {
            this.OrderId = orderId;
            this.CustomerId = customerId;
            this.OrderDate = orderDate;
            this.Amount = amount;
        }

        public string OrderId { get => orderId; set => orderId = value; }
        public string CustomerId { get => customerId; set => customerId = value; }
        public string OrderDate { get => orderDate; set => orderDate = value; }
        public int Amount { get => amount; set => amount = value; }
    }
}
