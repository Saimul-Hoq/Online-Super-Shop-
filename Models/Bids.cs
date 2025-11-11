using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Bids:IBids
    {
        SqlDataAccess sda = new SqlDataAccess();
        public void AddBid(Bid bid)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Bid VALUES (@supplierId, @supplierName, @productId, @productName, @price, @quantity, @category);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", bid.SupplierId);
            cmd.Parameters.AddWithValue("@supplierName", bid.SupplierName);
            cmd.Parameters.AddWithValue("@productId", bid.ProductId);
            cmd.Parameters.AddWithValue("@productName", bid.ProductName);
            cmd.Parameters.AddWithValue("@price", bid.Price);
            cmd.Parameters.AddWithValue("@quantity", bid.Quantity);
            cmd.Parameters.AddWithValue("@category", bid.Category);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

        public void AddAcceptedBid(Bid bid)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO AcceptedBid VALUES (@supplierId, @supplierName, @productId, @productName, @price, @quantity, @category);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", bid.SupplierId);
            cmd.Parameters.AddWithValue("@supplierName", bid.SupplierName);
            cmd.Parameters.AddWithValue("@productId", bid.ProductId);
            cmd.Parameters.AddWithValue("@productName", bid.ProductName);
            cmd.Parameters.AddWithValue("@price", bid.Price);
            cmd.Parameters.AddWithValue("@quantity", bid.Quantity);
            cmd.Parameters.AddWithValue("@category", bid.Category);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void AddRejectedBid(Bid bid)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO RejectedBid VALUES (@supplierId, @supplierName, @productId, @productName, @price, @quantity, @category);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", bid.SupplierId);
            cmd.Parameters.AddWithValue("@supplierName", bid.SupplierName);
            cmd.Parameters.AddWithValue("@productId", bid.ProductId);
            cmd.Parameters.AddWithValue("@productName", bid.ProductName);
            cmd.Parameters.AddWithValue("@price", bid.Price);
            cmd.Parameters.AddWithValue("@quantity", bid.Quantity);
            cmd.Parameters.AddWithValue("@category", bid.Category);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateBid(string supplierId, string productId, int price)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Bid SET price=@price WHERE supplierId=@supplierId AND productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", supplierId);
            cmd.Parameters.AddWithValue("@productId", productId);          
            cmd.Parameters.AddWithValue("@price", price);
            

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteBid(string productId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Bid WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public List<Bid> SearchByName(string productName)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Bid WHERE productName=@productName ORDER BY price;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productName", productName);

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }

        public List<Bid> SearchByCategory(string category)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Bid WHERE category=@category ORDER BY price;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@category", category);

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }

        public List<Bid> SearchBySupplierId(string supplierId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Bid WHERE supplierId=@supplierId ORDER BY price;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", supplierId);

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }

        public List<Bid> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Bid ORDER BY price;");
            cmd.CommandType = System.Data.CommandType.Text;

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }

        public List<Bid> GetAllAcceptedBidData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM AcceptedBid;");
            cmd.CommandType = System.Data.CommandType.Text;

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }

        public List<Bid> GetAllAcceptedBidData(string supplierId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM AcceptedBid WHERE supplierId=@supplierId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", supplierId);

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }

        public List<Bid> GetAllRejectedBidData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM RejectedBid;");
            cmd.CommandType = System.Data.CommandType.Text;

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }

        public List<Bid> GetAllRejectedBidData(string supplierId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM RejectedBid WHERE supplierId=@supplierId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", supplierId);

            List<Bid> bidList = GetData(cmd);
            return bidList;
        }


        public bool IsContain(string productId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Bid WHERE productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@productId", productId);

            List<Bid> bidList = GetData(cmd);
            if(bidList.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsExist(string supplierId, string productId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Bid WHERE supplierId=@supplierId AND productId=@productId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", supplierId);
            cmd.Parameters.AddWithValue("@productId", productId);

            List<Bid> bids = GetData(cmd);
            if(bids.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        

        public List<Bid> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Bid> BidList = new List<Bid>();

            using(reader)
            {
                while (reader.Read())
                {
                    Bid bid = new Bid();
                    bid.SupplierId = reader.GetString(0);
                    bid.SupplierName = reader.GetString(1);
                    bid.ProductId = reader.GetString(2);
                    bid.ProductName = reader.GetString(3);
                    bid.Price = reader.GetInt32(4);
                    bid.Quantity = reader.GetInt32(5);
                    bid.Category = reader.GetString(6);

                    BidList.Add(bid);
                }

                reader.Close();
            }

            cmd.Connection.Close();
            return BidList;
        }

       
    }
}
