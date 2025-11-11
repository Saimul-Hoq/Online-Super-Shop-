using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface ISuppliers
    {
        void AddSupplier(Supplier supplier);
        void DeleteSupplier(string userId);
        void UpdateSupplier(Supplier supplier);
        Supplier SearchSupplier(string userId);
        List<Supplier> GetData(SqlCommand cmd);
        List<Supplier> GetAllData();
        bool SearchId(string id);
        string GenerateId();
    }
}
