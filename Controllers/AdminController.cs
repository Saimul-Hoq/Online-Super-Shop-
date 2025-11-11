using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class AdminController:IAdmins
    {
        Admins a = new Admins();

        public void AddAdmin(Admin admin)
        {
            a.AddAdmin(admin);
        }

        public void UpdateAdmin(Admin admin)
        {
            a.UpdateAdmin(admin);
        }

        public void DeleteAdmin(string adminId)
        {
            a.DeleteAdmin(adminId);
        }

        public Admin SearchAdmin(string adminId)
        {
            return a.SearchAdmin(adminId);
        }

        public List<Admin> GetData(SqlCommand cmd)
        {
            return a.GetData(cmd);
        }

        public List<Admin> GetAllData()
        {
            return a.GetAllData();
        }

        public bool SearchId(string id)
        {
            return a.SearchId(id);
        }

        public string GenerateId()
        {
            return a.GenerateId();
        }
    }
}
