using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Customer:User
    {
        
        private int totalOrderAmount;
        private int totalOrderCount;
        private string address;
        private string registerDate;

        public Customer():base()
        {
        }

        public Customer(string userId, string name, string email, string phoneNumber, int totalOrderAmount, int totalOrderCount, string address, string registerDate):base(userId, name, email, phoneNumber)
        {
            
            this.TotalOrderAmount = totalOrderAmount;
            this.TotalOrderCount = totalOrderCount;
            this.Address = address;
            this.RegisterDate = registerDate;
        }

        
        public int TotalOrderAmount { get => totalOrderAmount; set => totalOrderAmount = value; }
        public int TotalOrderCount { get => totalOrderCount; set => totalOrderCount = value; }
        public string Address { get => address; set => address = value; }
        public string RegisterDate { get => registerDate; set => registerDate = value; }
    }
}
