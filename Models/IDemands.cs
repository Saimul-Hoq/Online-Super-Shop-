using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface IDemands
    {
        void AddDemand(Demand demand);
        void UpdateDemand(string productId, int quantity);
        void DeleteDemand(string productId);
        List<Demand> SearchByName(string productName);
        List<Demand> SearchByCategory(string category);
        List<Demand> GetAllData();
        List<Demand> GetData(SqlCommand cmd);
        bool IsContain(string productId);
    }
}
