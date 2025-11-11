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
    public partial class AccountView : Form
    {
        Login login;
        AccountController ac = new AccountController();
        public AccountView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void AccountView_Load(object sender, EventArgs e)
        {
            Account account = ac.GetAccount();
            SellText.Text = account.TotalSell.ToString();
            PurchaseText.Text = account.TotalBuy.ToString();
            int revenue = account.TotalSell - account.TotalBuy;
            RevenueText.Text = revenue.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminView av = new AdminView(login);
            av.Show();
        }
    }
}
