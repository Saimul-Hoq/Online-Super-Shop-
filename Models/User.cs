using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public abstract class User
    {
        protected string userId;
        protected string name;
        protected string email;
        protected string phoneNumber;

        public string UserId { get => userId; set => userId = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }

        public User()
        {
        }

        public User(string userId, string name, string email, string phoneNumber)
        {
            this.UserId = userId;
            this.Name = name;
            this.Email = email;
            this.PhoneNumber = phoneNumber;
        }


    }
}
