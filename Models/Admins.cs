using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Admins:IAdmins
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddAdmin(Admin admin)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Admin VALUES (@adminId, @name, @email, @phoneNumber, @nid, @gender, @dateOfBirth);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@adminId", admin.UserId);
            cmd.Parameters.AddWithValue("@name", admin.Name);
            cmd.Parameters.AddWithValue("@email", admin.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", admin.PhoneNumber);
            cmd.Parameters.AddWithValue("@nid", admin.Nid);
            cmd.Parameters.AddWithValue("@gender", admin.Gender);
            cmd.Parameters.AddWithValue("@dateOfBirth", admin.DateOfBirth);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteAdmin(string adminId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Admin WHERE adminId=@adminId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@adminId", adminId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateAdmin(Admin admin)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Admin SET name=@name, email=@email, phoneNumber=@phoneNumber, nid=@nid, gender=@gender, dateOfBirth=@dateOfBirth WHERE adminId=@adminId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@adminId", admin.UserId);
            cmd.Parameters.AddWithValue("@name", admin.Name);
            cmd.Parameters.AddWithValue("@email", admin.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", admin.PhoneNumber);
            cmd.Parameters.AddWithValue("@nid", admin.Nid);
            cmd.Parameters.AddWithValue("@gender", admin.Gender);
            cmd.Parameters.AddWithValue("@dateOfBirth", admin.DateOfBirth);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Admin SearchAdmin(string adminId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Admin WHERE adminId=@adminId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@adminId", adminId);
            List<Admin> adminList = GetData(cmd);
            if (adminList.Count > 0)
            {
                return adminList[0];
            }
            else
            {
                return null;
            }
        }

        public List<Admin> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Admin;");
            cmd.CommandType = System.Data.CommandType.Text;
            List<Admin> adminList = GetData(cmd);
            return adminList;
        }

        public List<Admin> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Admin> adminList = new List<Admin>();

            using (reader)
            {
                while (reader.Read())
                {
                    Admin admin = new Admin();
                    admin.UserId = reader.GetString(0);
                    admin.Name = reader.GetString(1);
                    admin.Email = reader.GetString(2);
                    admin.PhoneNumber = reader.GetString(3);
                    admin.Nid = reader.GetString(4);
                    admin.Gender = reader.GetString(5);
                    admin.DateOfBirth = reader.GetString(6);

                    adminList.Add(admin);
                }

                reader.Close();
            }

            cmd.Connection.Close();
            return adminList;
        }

        public bool SearchId(string id)
        {
            if (SearchAdmin(id) == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public string GenerateId()
        {
            SqlCommand cmd = sda.GetQuery("select count(adminId) from Admin;");
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int i = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            i++;
            string id = "A-" + i.ToString();
            while (SearchId(id))
            {
                i++;
                id = "A-" + i.ToString();
            }
            return id;
        }
    }
}
