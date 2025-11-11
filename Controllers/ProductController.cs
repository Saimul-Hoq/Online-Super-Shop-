using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class ProductController:IProducts
    {
        Products p = new Products();

        public void AddProduct(Product product)
        {
            p.AddProduct(product);
        }

        public void UpdateProduct(Product product)
        {
            p.UpdateProduct(product);
        }

        public void DeleteProduct(string productId)
        {
            p.DeleteProduct(productId);
        }

        public Product SearchProduct(string productId)
        {
            return p.SearchProduct(productId);
        }

        public List<Product> GetData(SqlCommand cmd)
        {
            return p.GetData(cmd);
        }

        public List<Product> GetAllData()
        {
            return p.GetAllData();
        }

        public bool SearchId(string id)
        {
            return p.SearchId(id);
        }

        public string GenerateId()
        {
            return p.GenerateId();
        }

        public List<Product> GetProductbyCategory(string category)
        {
            return p.GetProductbyCategory(category);
        }

        public List<Product> GetProductbyName(string name)
        {
            return p.GetProductbyName(name);
        }
        public bool SearchName(string name)
        {
            return p.SearchName(name);
        }
    }
}
