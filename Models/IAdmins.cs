using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface IAdmins
    {
        void AddAdmin(Admin admin);
        void UpdateAdmin(Admin admin);
        void DeleteAdmin(string userId);
        Admin SearchAdmin(string userId);
        List<Admin> GetData(SqlCommand cmd);
        List<Admin> GetAllData();
    }
}
