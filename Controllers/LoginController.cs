using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class LoginController
    {
        Logins l = new Logins();

        public void AddLogin(Login login)
        {
            l.AddLogin (login);
        }

        public void UpdateLogin(Login login)
        {
            l.UpdateLogin (login);
        }

        public void DeleteLogin(string userId)
        {
            l.DeleteLogin (userId);
        }

        public Login SearchLogin(string userId, string password)
        {
            return l.SearchLogin (userId, password);
        }

        public List<Login> GetData(SqlCommand cmd)
        {
            return l.GetData (cmd);
        }

        public List<Login> GetAllData()
        {
            return l.GetAllData();
        }

       
    }
}
