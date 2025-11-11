using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class ManagerController
    {
        Managers m = new Managers();

        public void AddManager(Manager manager)
        {
            m.AddManager(manager);
        }

        public void UpdateManager(Manager manager)
        {
            m.UpdateManager(manager);
        }

        public void DeleteManager(string userId)
        {
            m.DeleteManager(userId);
        }

        public Manager SearchManager(string userId)
        {
            return m.SearchManager(userId);
        }

        public List<Manager> GetData(SqlCommand cmd)
        {
            return m.GetData(cmd);
        }

        public List<Manager> GetAllData()
        {
            return m.GetAllData();
        }

        public bool SearchId(string id)
        {
            return m.SearchId(id);
        }

        public string GenerateId()
        {
            return m.GenerateId();
        }
    }
}
