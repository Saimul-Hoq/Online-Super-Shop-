using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Logins:ILogins
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddLogin(Login login)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Login values(@userId, @email, @password, @role);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@userId", login.UserId);
            cmd.Parameters.AddWithValue("@email", login.Email);
            cmd.Parameters.AddWithValue("@password", login.Password);
            cmd.Parameters.AddWithValue("@role", login.Role);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

        public void UpdateLogin(Login login)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Login SET email=@email, password=@password, role=@role WHERE userId=@userId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@userId", login.UserId);
            cmd.Parameters.AddWithValue("@email", login.Email);
            cmd.Parameters.AddWithValue("@password", login.Password);
            cmd.Parameters.AddWithValue("@role", login.Role);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteLogin(string userId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Login WHERE userId=@userId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Login SearchLogin(string userId, string password)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Login WHERE userId=@userId AND password=@password;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@password", password);
            List<Login> loginList = GetData(cmd);
            if(loginList.Count > 0)
            {
                return loginList[0];
            }
            else
            {
                return null;
            }



               
        }

        public List<Login> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Login> loginList = new List<Login>();

            using(reader)
            {
                while(reader.Read())
                {
                    Login login = new Login();
                    login.UserId = reader.GetString(0);
                    login.Email = reader.GetString(1);
                    login.Password = reader.GetString(2);
                    login.Role = reader.GetInt32(3);

                    loginList.Add(login);
                }

                reader.Close();
            }
            

            cmd.Connection.Close();
            return loginList;
        }

        public List<Login> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Login;");
            cmd.CommandType = System.Data.CommandType.Text;
            List<Login> loginList = GetData(cmd);

            return loginList;
        }

        
    }
}
