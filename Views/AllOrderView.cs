using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OnlineSuperShop.Controllers;
using OnlineSuperShop.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OnlineSuperShop.Views
{
    public partial class AllOrderView : Form
    {
        Login login;
        string newCartName;
        OrderController oc = new OrderController();
        public AllOrderView(Login l, string ncartName)
        {
            InitializeComponent();
            login = l;
            newCartName = ncartName;
        }

        private void AllOrderView_Load(object sender, EventArgs e)
        {
            OrderHistoryDataGrid.DataSource = oc.GetAllData(login.UserId);
        }

        private void OrderHistoryDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = OrderHistoryDataGrid.Rows[e.RowIndex];
                string cartName = dvr.Cells[0].Value.ToString();

                this.Hide();
                DetailedOrderView dv = new DetailedOrderView(login, cartName, newCartName);
                dv.Show();
            }

        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerProfile cf = new CustomerProfile(login, newCartName);
            cf.Show();
        }
    }
}
