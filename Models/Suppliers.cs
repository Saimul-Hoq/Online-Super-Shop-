using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Suppliers:ISuppliers
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddSupplier(Supplier supplier)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Supplier VALUES (@supplierId, @name, @email, @phoneNumber, @nidNumber, @registerDate);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", supplier.UserId);
            cmd.Parameters.AddWithValue("@name", supplier.Name);
            cmd.Parameters.AddWithValue("@email", supplier.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", supplier.PhoneNumber);
            cmd.Parameters.AddWithValue("@nidNumber", supplier.NidNumber);
            cmd.Parameters.AddWithValue("@registerDate", supplier.RegisterDate);
            
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteSupplier(string userId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Supplier WHERE supplierId=@supplierId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", userId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateSupplier(Supplier supplier)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Supplier SET name=@name, email=@email, phoneNumber=@phoneNumber, nidNumber=@nidNumber, registerDate=@registerDate WHERE supplierId=@supplierId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", supplier.UserId);
            cmd.Parameters.AddWithValue("@name", supplier.Name);
            cmd.Parameters.AddWithValue("@email", supplier.Email);
            cmd.Parameters.AddWithValue("@phoneNumber", supplier.PhoneNumber);
            cmd.Parameters.AddWithValue("@nidNumber", supplier.NidNumber);
            cmd.Parameters.AddWithValue("@registerDate", supplier.RegisterDate);
            
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Supplier SearchSupplier(string userId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Supplier WHERE supplierId=@supplierId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@supplierId", userId);
            List<Supplier> supplierList = GetData(cmd);
            if (supplierList.Count > 0)
            {
                return supplierList[0];
            }
            else
            {
                return null;
            }
        }

        public List<Supplier> GetAllData()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Supplier;");
            cmd.CommandType = System.Data.CommandType.Text;
            List<Supplier> supplierList = GetData(cmd);
            return supplierList;
        }

        public List<Supplier> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Supplier> supplierList = new List<Supplier>();

            using (reader)
            {
                while (reader.Read())
                {
                    Supplier supplier = new Supplier();
                    supplier.UserId = reader.GetString(0);
                    supplier.Name = reader.GetString(1);
                    supplier.Email = reader.GetString(2);
                    supplier.PhoneNumber = reader.GetString(3);
                    supplier.NidNumber = reader.GetString(4);
                    supplier.RegisterDate = reader.GetString(5);
                    

                    supplierList.Add(supplier);
                }

                reader.Close();
            }
            cmd.Connection.Close();
            return supplierList;
        }

        public bool SearchId(string id)
        {
            if (SearchSupplier(id) == null)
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

            SqlCommand cmd = sda.GetQuery("select count(supplierId) from Supplier;");
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int i = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            i++;
            string id = "S-" + i.ToString();
            while (SearchId(id))
            {
                i++;
                id = "S-" + i.ToString();
            }
            return id;
        }
    }
}
