using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Accounts
    {
        SqlDataAccess sda = new SqlDataAccess();

        public void AddSellAmount(int amount)
        {
            Account account = GetAccount();
            int sell = account.TotalSell + amount;

            SqlCommand cmd = sda.GetQuery("UPDATE Account SET totalSell=@totalSell;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@totalSell", sell);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void AddBuyAmmount(int amount)
        {
            Account account = GetAccount();
            int buy = account.TotalBuy + amount;

            SqlCommand cmd = sda.GetQuery("UPDATE Account SET totalBuy=@totalBuy;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@totalBuy", buy);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Account GetAccount()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Account;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            Account account = new Account();
            using (reader)
            {
                while(reader.Read())
                {
                    
                    account.TotalSell = reader.GetInt32(0);
                    account.TotalBuy = reader.GetInt32(1);


                }
                reader.Close();
            }


            cmd.Connection.Close();
            return account;
        }
    }
}
