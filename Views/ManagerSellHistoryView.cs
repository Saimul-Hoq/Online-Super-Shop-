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

namespace OnlineSuperShop.Views
{
    public partial class ManagerSellHistoryView : Form
    {
        Login login;
        OrderController oc = new OrderController();
        public ManagerSellHistoryView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void ManagerSellHistoryView_Load(object sender, EventArgs e)
        {
            OrderHistoryDataGrid.DataSource = oc.GetAllData();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerView mv = new ManagerView(login);
            mv.Show();
        }
    }
}
