using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Demand
    {
        private string productId;
        private string name;
        private int quantity;
        private string category;

        public Demand()
        {
        }

        public Demand(string productId, string name, int quantity, string category)
        {
            this.ProductId = productId;
            this.Name = name;
            this.Quantity = quantity;
            this.Category = category;
        }

        public string ProductId { get => productId; set => productId = value; }
        public string Name { get => name; set => name = value; }
        public int Quantity { get => quantity; set => quantity = value; }
        public string Category { get => category; set => category = value; }
    }
}
