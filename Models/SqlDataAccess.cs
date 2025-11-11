using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class SqlDataAccess
    {
        private const string connectionString = @"Data Source=SAIM\SQLEXPRESS; Initial Catalog=OnlineSuperShop_MS; Integrated Security=True;";

        public SqlCommand GetQuery(String query)
        {
            var connection = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query);
            cmd.Connection = connection;
            return cmd;
        }

    }
}
//create table Cart (
//productId varchar(50) NOT NULL,
//name varchar(50) NOT NULL,
//price int NOT NULL,
//quantity int NOT NULL,
//category varchar(50) NOT NULL,
//PRIMARY KEY (productId),
//FOREIGN KEY (productId) REFERENCES Product(productId)
//);