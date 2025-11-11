using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Login
    {
        private string userId;
        private string email;
        private string password;
        private int role;

        public Login()
        {
        }

        public Login(string userId, string email, string password, int role)
        {
            this.UserId = userId;
            this.Email = email;
            this.Password = password;
            this.Role = role;
        }

        public string UserId { get => userId; set => userId = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public int Role { get => role; set => role = value; }
    }
}
