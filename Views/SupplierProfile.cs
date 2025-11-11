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
    public partial class SupplierProfile : Form
    {
        Login login;
        SupplierController sc = new SupplierController();
        LoginController lc = new LoginController();
        public SupplierProfile(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void SupplierProfile_Load(object sender, EventArgs e)
        {
            Supplier supplier = sc.SearchSupplier(login.UserId);

            IdText.Text = supplier.UserId;
            NameText.Text = supplier.Name;
            EmailText.Text = supplier.Email;
            PasswordText.Text = login.Password;
            PhoneText.Text = supplier.PhoneNumber;
            NidText.Text = supplier.NidNumber;
            RegisterDateText.Text = supplier.RegisterDate;
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SupplierView sv = new SupplierView(login);
            sv.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            SupplierAcceptedBidView s = new SupplierAcceptedBidView(login);
            s.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            SupplierRejectedBidView q = new SupplierRejectedBidView(login);
            q.Show();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditSupplierView sv = new EditSupplierView(login);
            sv.Show();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do you want to delete your account?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                
                
                sc.DeleteSupplier(login.UserId);
                lc.DeleteLogin(login.UserId);
                MessageBox.Show("Account Deleted");
                this.Hide();
                LoginView lv = new LoginView();
                lv.Show();
                

            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginView lv = new LoginView();
            lv.Show();
        }
    }
}
