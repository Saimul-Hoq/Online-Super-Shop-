using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface IManagers
    {
        void AddManager(Manager manager);
        void DeleteManager(string userId);
        void UpdateManager(Manager manager);
        Manager SearchManager(string userId);
        List<Manager> GetData(SqlCommand cmd);
        List<Manager> GetAllData();
        bool SearchId(string id);
        string GenerateId();

    }
}
