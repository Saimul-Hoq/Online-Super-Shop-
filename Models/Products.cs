using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Products:IProducts
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddProduct(Product product)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Product values(@productId, @name, @price, @quantity, @category);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", product.ProductId);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@price", product.Price);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@category", product.Category);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

        public void UpdateProduct(Product product)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Product SET name=@name, price=@price, quantity=@quantity, category=@category WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", product.ProductId);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@price", product.Price);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@category", product.Category);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteProduct(string productId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Product WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Product SearchProduct(string productId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Product WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);
            
            List<Product>  productList = GetData(cmd);
            if (productList.Count > 0)
            {
                return productList[0];
            }
            else
            {
                return null;
            }




        }

        public List<Product> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Product> productList = new List<Product>();

            using (reader)
            {
                while (reader.Read())
                {
                    Product product = new Product();
                    product.ProductId = reader.GetString(0);
                    product.Name = reader.GetString(1);
                    product.Price = reader.GetInt32(2);
                    product.Quantity = reader.GetInt32(3);
                    product.Category = reader.GetString(4);

                    productList.Add(product);
                }

                reader.Close();
            }


            cmd.Connection.Close();
            return productList;
        }

        public List<Product> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Product;");
            cmd.CommandType = System.Data.CommandType.Text;
            List<Product> productList = GetData(cmd);

            return productList;
        }

        public bool SearchId(string id)
        {
            if(SearchProduct(id)==null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public string GenerateId()
        {

            SqlCommand cmd = sda.GetQuery("select count(productId) from Product;");
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int i = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            i++;
            string id = "P-" + i.ToString();
            while (SearchId(id))
            {
                i++;
                id = "P-" + i.ToString();
            }
            return id;
        }

        public List<Product> GetProductbyCategory(string category)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Product WHERE category=@category;");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@category", category);
            List<Product> products = GetData(cmd);
            return products;
        }

        public List<Product> GetProductbyName(string name)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Product WHERE name=@name;");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@name", name);
            List<Product> products = GetData(cmd);
            return products;
        }

        public bool SearchName(string name)
        {
            List<Product> p = GetProductbyName(name);
            if(p.Count > 0)
            {
                return true;
            }
            return false;
        }
    }
}
