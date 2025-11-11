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
    public partial class ManagerPurchaseHistoryView : Form
    {
        Login login;
        BidController bc = new BidController();
        public ManagerPurchaseHistoryView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void ManagerPurchaseHistoryView_Load(object sender, EventArgs e)
        {
            AcceptedBidDataGrid.DataSource = bc.GetAllAcceptedBidData();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerView mv = new ManagerView(login);
            mv.Show();
        }
    }
}
