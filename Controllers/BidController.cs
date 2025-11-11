using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class BidController:IBids
    {
        Bids b = new Bids();

        public void AddBid(Bid bid)
        {
            b.AddBid(bid);
        }
        public void UpdateBid(string supplierId, string productId, int price)
        {
            b.UpdateBid(supplierId, productId, price);
        }
        public void DeleteBid(string productId)
        {
            b.DeleteBid(productId);
        }
        public List<Bid> SearchByName(string productName)
        {
            return b.SearchByName(productName);
        }
        public List<Bid> SearchByCategory(string category)
        {
            return b.SearchByCategory(category);
        }
        public List<Bid> SearchBySupplierId(string supplierId)
        {
            return b.SearchBySupplierId(supplierId);
        }
        public List<Bid> GetAllData()
        {
            return b.GetAllData();
        }

        public List<Bid> GetData(SqlCommand cmd)
        {
            return b.GetData(cmd);
        }
        public bool IsContain(string productId)
        {
            return b.IsContain(productId);
        }
        public bool IsExist(string supplierId, string productId)
        {
            return b.IsExist(supplierId,productId);
        }
        public void AddAcceptedBid(Bid bid)
        {
            b.AddAcceptedBid(bid);
        }
        public void AddRejectedBid(Bid bid)
        {
            b.AddRejectedBid(bid);
        }
        public List<Bid> GetAllAcceptedBidData()
        {
            return b.GetAllAcceptedBidData();
        }
        public List<Bid> GetAllAcceptedBidData(string supplierId)
        {
            return b.GetAllAcceptedBidData(supplierId);
        }
        public List<Bid> GetAllRejectedBidData()
        {
            return b.GetAllRejectedBidData();
        }
        public List<Bid> GetAllRejectedBidData(string supplierId)
        {
            return b.GetAllRejectedBidData(supplierId);
        }

    }
}
