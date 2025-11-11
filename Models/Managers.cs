using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Managers:IManagers
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddManager(Manager manager)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Manager VALUES (@managerId, @name, @email, @phoneNumber, @nidNumber, @gender, @hireDate, @salary, @dateOfBirth);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@managerId", manager.UserId);
            cmd.Parameters.AddWithValue("@name", manager.Name);
            cmd.Parameters.AddWithValue("@email", manager.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", manager.PhoneNumber);
            cmd.Parameters.AddWithValue("@nidNumber", manager.NidNumber);
            cmd.Parameters.AddWithValue("@gender", manager.Gender);
            cmd.Parameters.AddWithValue("@hireDate", manager.HireDate);
            cmd.Parameters.AddWithValue("@salary", manager.Salary);
            cmd.Parameters.AddWithValue("@dateOfBirth", manager.DateOfBirth);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteManager(string userId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Manager WHERE managerId=@managerId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@managerId", userId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateManager(Manager manager)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Manager SET name=@name, email=@email, phoneNumber=@phoneNumber, nidNumber=@nidNumber, gender=@gender, hireDate=@hireDate, salary=@salary, dateOfBirth=@dateOfBirth WHERE managerId=@managerId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@managerId", manager.UserId);
            cmd.Parameters.AddWithValue("@name", manager.Name);
            cmd.Parameters.AddWithValue("@email", manager.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", manager.PhoneNumber);
            cmd.Parameters.AddWithValue("@nidNumber", manager.NidNumber);
            cmd.Parameters.AddWithValue("@gender", manager.Gender);
            cmd.Parameters.AddWithValue("@hireDate", manager.HireDate);
            cmd.Parameters.AddWithValue("@salary", manager.Salary);
            cmd.Parameters.AddWithValue("@dateOfBirth", manager.DateOfBirth);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Manager SearchManager(string userId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Manager WHERE managerId=@managerId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@managerId", userId);
            List<Manager> managerList = GetData(cmd);
            if (managerList.Count > 0)
            {
                return managerList[0];
            }
            else
            {
                return null;
            }
        }

        public List<Manager> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Manager;");
            cmd.CommandType = System.Data.CommandType.Text;
            List<Manager> managerList = GetData(cmd);
            return managerList;
        }

        public List<Manager> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Manager> managerList = new List<Manager>();

            using (reader)
            {
                while (reader.Read())
                {
                    Manager manager = new Manager();
                    manager.UserId = reader.GetString(0);
                    manager.Name = reader.GetString(1);
                    manager.Email = reader.GetString(2);
                    manager.PhoneNumber = reader.GetString(3);
                    manager.NidNumber = reader.GetString(4);
                    manager.Gender = reader.GetString(5);
                    manager.HireDate = reader.GetString(6);
                    manager.Salary = reader.GetString(7);
                    manager.DateOfBirth = reader.GetString(8);

                    managerList.Add(manager);
                }

                reader.Close();
            }

            cmd.Connection.Close();
            return managerList;
        }

        public bool SearchId(string id)
        {
            if (SearchManager(id) == null)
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
            SqlCommand cmd = sda.GetQuery("select count(managerId) from Manager;");
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int i = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            i++;
            string id = "M-" + i.ToString();
            while (SearchId(id))
            {
                i++;
                id = "M-" + i.ToString();
            }
            return id;
        }
    }
}
