using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Admin:User
    {
        private string nid;
        private string gender;
        private string dateOfBirth;

        public Admin():base()
        {
        }

        public Admin(string userId, string name, string email, string phoneNumber, string nid, string gender, string dateOfBirth):base(userId, name, email, phoneNumber)
        {
            this.Nid = nid;
            this.Gender = gender;
            this.DateOfBirth = dateOfBirth;
        }

        public string Nid { get => nid; set => nid = value; }
        public string Gender { get => gender; set => gender = value; }
        public string DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }
    }
}
