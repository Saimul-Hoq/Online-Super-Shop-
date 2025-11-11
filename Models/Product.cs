using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Product
    {
        private string productId;
        private string name;
        private int price;
        private int quantity;
        private string category;

        public Product()
        {
        }

        public Product(string productId, string name, int price, int quantity, string category)
        {
            this.ProductId = productId;
            this.Name = name;
            this.Price = price;
            this.Quantity = quantity;
            this.Category = category;
        }

        public string ProductId { get => productId; set => productId = value; }
        public string Name { get => name; set => name = value; }
        public int Price { get => price; set => price = value; }
        public int Quantity { get => quantity; set => quantity = value; }
        public string Category { get => category; set => category = value; }
    }
}
