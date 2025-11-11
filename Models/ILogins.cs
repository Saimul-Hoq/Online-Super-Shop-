using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public interface ILogins
    {
        void AddLogin(Login login);
        void DeleteLogin(string userId);
        void UpdateLogin(Login login);
        Login SearchLogin(string userId, string password);
        List<Login> GetData(SqlCommand cmd);
        List<Login> GetAllData();
        
        
    }
}
