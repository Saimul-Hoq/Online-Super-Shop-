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
    public partial class SupplierRejectedBidView : Form
    {
        Login login;
        BidController bc = new BidController();
        public SupplierRejectedBidView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void SupplierRejectedBidView_Load(object sender, EventArgs e)
        {
            RejectDataGrid.DataSource = bc.GetAllRejectedBidData(login.UserId);
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SupplierProfile sp = new SupplierProfile(login);
            sp.Show();
        }
    }
}
