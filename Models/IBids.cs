using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface IBids
    {
        void AddBid(Bid bid);
        void UpdateBid(string supplierId, string productId, int price);
        void DeleteBid(string productId);
        List<Bid> SearchByName(string productName);
        List<Bid> SearchByCategory(string category);
        List<Bid> SearchBySupplierId(string supplierId);
        List<Bid> GetData(SqlCommand cmd);
        List<Bid> GetAllData();
        bool IsContain(string productId);
        bool IsExist(string supplierId, string productId);
        void AddAcceptedBid(Bid bid);
        void AddRejectedBid(Bid bid);        
        List<Bid> GetAllAcceptedBidData();
        List<Bid> GetAllAcceptedBidData(string supplierId);
        
        List<Bid> GetAllRejectedBidData();
        List<Bid> GetAllRejectedBidData(string supplierId);




    }
}
