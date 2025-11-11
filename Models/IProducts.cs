using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface IProducts
    {
        void AddProduct(Product product);
        void DeleteProduct(string productId);
        void UpdateProduct(Product product);
        Product SearchProduct(string productId);
        List<Product> GetData(SqlCommand cmd);
        List<Product> GetAllData();
        bool SearchId(string id);
        bool SearchName(string name);
        string GenerateId();
        List<Product> GetProductbyCategory(string category);
        List<Product> GetProductbyName(string name);


    }
}
