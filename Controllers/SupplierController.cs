using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class SupplierController
    {
        Suppliers s = new Suppliers();

        public void AddSupplier(Supplier supplier)
        {
            s.AddSupplier(supplier);
        }

        public void UpdateSupplier(Supplier supplier)
        {
            s.UpdateSupplier(supplier);
        }

        public void DeleteSupplier(string userId)
        {
            s.DeleteSupplier(userId);
        }

        public Supplier SearchSupplier(string userId)
        {
            return s.SearchSupplier(userId);
        }

        public List<Supplier> GetData(SqlCommand cmd)
        {
            return s.GetData(cmd);
        }

        public List<Supplier> GetAllData()
        {
            return s.GetAllData();
        }

        public bool SearchId(string id)
        {
            return s.SearchId(id);
        }

        public string GenerateId()
        {
            return s.GenerateId();
        }
    }
}
