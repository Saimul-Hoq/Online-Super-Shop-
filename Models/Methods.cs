using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Methods
    {
        public bool VerifyName(string name)
        {
            name = name.ToLower();
            bool check = true;
            for (int i = 0; i < name.Length; i++)
            {
                if (!((name[i] >= 'a' && name[i] <= 'z') || name[i] == ' '))
                {
                    check = false;
                    break;
                }
            }
            return check;
        }

        public string FormatName(string name)
        {
            name = name.Trim();

            name = name.ToLower();
            for (int i = 0, j = 1; j < name.Length; i++, j++)
            {
                if (name[i] == ' ' && name[j] == ' ')
                {
                    name = name.Remove(j, 1);
                    j = i;
                    i--;
                }
            }

            string c = name[0].ToString().ToUpper();
            name = name.Remove(0, 1);
            name = c + name;

            string fname = "";

            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] != ' ')
                {
                    fname += name[i].ToString();
                }
                else
                {
                    fname += " ";
                    fname += name[i + 1].ToString().ToUpper();
                    i++;
                }
            }

            return fname;



        }

        public bool VerifyPhoneNumber(string phoneNumber)
        {
            bool check = true;
            for (int i = 0; i < phoneNumber.Length; i++)
            {
                if (!(phoneNumber[i] >= '0' && phoneNumber[i] <= '9'))
                {
                    check = false;
                    break;
                }
            }

            return check;
        }
        //For email validation
        public bool IsValidEmail(string email)
        {
            Regex emailRegex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", RegexOptions.IgnoreCase);

            if(emailRegex.IsMatch(email))
            {
                if (email[email.Length-1]=='m')
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public void CreateCart(string cartName)
        {
            SqlDataAccess sda = new SqlDataAccess();
            string str = "CREATE TABLE " + cartName + " ( productId varchar(50) NOT NULL PRIMARY KEY, name varchar(50) NOT NULL, price int NOT NULL, quantity int NOT NULL, category varchar(50) NOT NULL);";
            SqlCommand cmd = sda.GetQuery(str);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DropCart(string cartName)
        {
            SqlDataAccess sda = new SqlDataAccess();

            string str = "DROP TABLE " + cartName + ";";
            SqlCommand cmd = sda.GetQuery(str);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public bool IsEmpty(string tableName)
        {
            SqlDataAccess sda = new SqlDataAccess();

            string str = "select count(productId) from " + tableName + ";";
            SqlCommand cmd = sda.GetQuery(str);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int i = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();

            if (i == 0)
            {
                return true;
            }
            return false;
        }
    }
}
