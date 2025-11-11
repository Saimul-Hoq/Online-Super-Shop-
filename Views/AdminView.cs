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
    public partial class AdminView : Form
    {
        Login login;
        public AdminView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void AdminView_Load(object sender, EventArgs e)
        {

        }

        private void ViewAccountButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AccountView a = new AccountView(login);
            a.Show();
        }

        private void ViewManagerButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerList ml = new ManagerList(login);
            ml.Show();
        }

        private void ViewCustomerButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerList cl = new CustomerList(login); 
            cl.Show();
        }

        private void AddAdminButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddAdminView add = new AddAdminView(login);
            add.Show();
        }

        private void AddManagerButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddManagerView mv = new AddManagerView(login);
            mv.Show();
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginView lv = new LoginView();
            lv.Show();
        }
    }
}
