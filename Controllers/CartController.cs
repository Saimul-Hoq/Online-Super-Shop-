using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class CartController
    {
        Carts cart = new Carts();

        public void AddCart(string cartName, Product product)
        {
            cart.AddCart(cartName, product);
        }

        public void DeleteCart(string cartName, string productId)
        {
            cart.DeleteCart(cartName, productId);
        }

        public void UpdateCart(string cartName, Product product)
        {
            cart.UpdateCart(cartName, product);
        }

        public Product SearchCart(string cartName, string productId) 
        {
            return cart.SearchCart(cartName, productId);
        }

        public List<Product> GetData(SqlCommand cmd)
        {
            return cart.GetData(cmd);
        }

        public List<Product> GetAllData(string cartName)
        {
            return cart.GetAllData(cartName);
        }
    }
}
