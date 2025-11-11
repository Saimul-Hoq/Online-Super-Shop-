using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Demands:IDemands
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddDemand(Demand demand)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Demand VALUES (@productId, @name, @quantity, @category);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", demand.ProductId);
            cmd.Parameters.AddWithValue("@name", demand.Name);
            cmd.Parameters.AddWithValue("@quantity", demand.Quantity);
            cmd.Parameters.AddWithValue("@category", demand.Category);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

        public void UpdateDemand(string productId, int quantity)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Demand SET quantity=@quantity WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);
            cmd.Parameters.AddWithValue("@quantity", quantity);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteDemand(string productId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Demand WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public List<Demand> SearchByName(string productName)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Demand WHERE name=@productName;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productName", productName);

            List<Demand> demandList = GetData(cmd);
            return demandList;
        }

        public List<Demand> SearchByCategory(string category)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Demand WHERE category=@category;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@category", category);

            List<Demand> demandList = GetData(cmd);
            return demandList;
        }

        public List<Demand> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Demand;");
            cmd.CommandType = System.Data.CommandType.Text;
            

            List<Demand> demandList = GetData(cmd);
            return demandList;
        }

        public bool IsContain(string productId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Demand WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);

            List<Demand> demandList = GetData(cmd);
            if(demandList.Count > 0)
            {
                return true;
            }
            else
            {
                 return false;
            }
        }

        public List<Demand> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Demand> demandList = new List<Demand>();

            using (reader)
            {
                while (reader.Read())
                {
                    Demand demand = new Demand();
                    demand.ProductId = reader.GetString(0);
                    demand.Name = reader.GetString(1);
                    demand.Quantity = reader.GetInt32(2);
                    demand.Category= reader.GetString(3);

                    demandList.Add(demand);
                }

                reader.Close();
            }

            cmd.Connection.Close();
            return demandList;

        }
    }
}
