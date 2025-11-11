using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class DemandController:IDemands
    {
        Demands d = new Demands();

        public void AddDemand(Demand demand)
        {
            d.AddDemand(demand);
        }
        public void UpdateDemand(string productId, int quantity)
        {
            d.UpdateDemand(productId, quantity);
        }
        public void DeleteDemand(string productId)
        {
            d.DeleteDemand(productId);
        }
        public List<Demand> SearchByName(string productName)
        {
            return d.SearchByName(productName);
        }
        public List<Demand> SearchByCategory(string category)
        {
            return d.SearchByCategory(category);
        }
        public List<Demand> GetAllData()
        {
            return d.GetAllData();
        }
        public List<Demand> GetData(SqlCommand cmd)
        {
            return d.GetData(cmd);
        }
        public bool IsContain(string productId)
        {
            return d.IsContain(productId);
        }

    }
}
