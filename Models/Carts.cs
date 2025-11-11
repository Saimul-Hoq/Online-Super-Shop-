using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Carts
    {
        SqlDataAccess sda = new SqlDataAccess();

       
        
        
        public void AddCart(string cartName, Product product)
        {
            string str = "INSERT INTO " + cartName + " values(@productId, @name, @price, @quantity, @category);";
            SqlCommand cmd = sda.GetQuery(str);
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

        public void UpdateCart(string cartName, Product product)
        {
            string str = "UPDATE " + cartName + " SET name=@name, price=@price, quantity=@quantity, category=@category WHERE productId=@productId;";
            SqlCommand cmd = sda.GetQuery(str);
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

        public void DeleteCart(string cartName, string productId)
        {
            string str = "DELETE FROM " + cartName + " WHERE productId=@productId;";
            SqlCommand cmd = sda.GetQuery(str);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Product SearchCart(string cartName, string productId)
        {
            string str = "SELECT * FROM " + cartName + " WHERE productId=@productId;";
            SqlCommand cmd = sda.GetQuery(str);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);

            List<Product> productList = GetData(cmd);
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

        public List<Product> GetAllData(string cartName)
        {
            string str = "SELECT * FROM " + cartName + ";";
            SqlCommand cmd = sda.GetQuery(str);
            cmd.CommandType = System.Data.CommandType.Text;
            List<Product> productList = GetData(cmd);

            return productList;
        }

        
    }
}
