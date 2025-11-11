using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Supplier:User
    {
        private string nidNumber;
        private string registerDate;

        public Supplier():base()
        {
        }

        public Supplier(string userId, string name, string email, string phoneNumber, string nidNumber, string registerDate) : base(userId, name, email, phoneNumber)
        {
            this.NidNumber = nidNumber;
            this.RegisterDate = registerDate;
        }

        public string NidNumber { get => nidNumber; set => nidNumber = value; }
        public string RegisterDate { get => registerDate; set => registerDate = value; }
    }
}
