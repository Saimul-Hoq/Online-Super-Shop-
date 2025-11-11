using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Manager:User
    {
        private string nidNumber;
        private string gender;
        private string hireDate;
        private string salary;
        private string dateOfBirth;

        public Manager():base()
        {
        }

        public Manager(string userId, string name, string email, string phoneNumber, string nidNumber, string gender, string hireDate, string salary, string dateOfBirth):base(userId, name, email, phoneNumber)
        {
            this.NidNumber = nidNumber;
            this.Gender = gender;
            this.HireDate = hireDate;
            this.Salary = salary;
            this.DateOfBirth = dateOfBirth;
        }

        public string NidNumber { get => nidNumber; set => nidNumber = value; }
        public string Gender { get => gender; set => gender = value; }
        public string HireDate { get => hireDate; set => hireDate = value; }
        public string Salary { get => salary; set => salary = value; }
        public string DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }
    }
}
