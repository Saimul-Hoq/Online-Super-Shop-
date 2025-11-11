using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Views
{
    public partial class ManagerView : Form
    {
        Login login;
        public ManagerView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void ManagerView_Load(object sender, EventArgs e)
        {

        }

        private void DemandButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            DemandProductView dp = new DemandProductView(login);
            dp.Show();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddProductView av = new AddProductView(login);
            av.Show();
        }

        private void PurchaseHistoryButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerPurchaseHistoryView v = new ManagerPurchaseHistoryView(login);
            v.Show();
        }

        private void SellHistoryButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerSellHistoryView v = new ManagerSellHistoryView(login);
            v.Show();
        }

        private void ProfileButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerProfile mp = new ManagerProfile(login);
            mp.Show();
        }
    }
}
