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
    public partial class EditSupplierView : Form
    {
        Login login;
        LoginController lc = new LoginController();
        SupplierController sc = new SupplierController();
        Methods m = new Methods();
        
        public EditSupplierView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void EditSupplierView_Load(object sender, EventArgs e)
        {
            Supplier supplier = sc.SearchSupplier(login.UserId);

            NameText.Text = supplier.Name;
            EmailText.Text = supplier.Email;
            PhoneText.Text = supplier.PhoneNumber;
            PasswordText.Text = login.Password;
            NidText.Text = supplier.NidNumber;
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SupplierProfile sp = new SupplierProfile(login);
            sp.Show();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            string name = NameText.Text;
            string email = EmailText.Text;
            string phone = PhoneText.Text;
            string nid = NidText.Text;
            string password = PasswordText.Text;
            bool c = false;
            if (name == "" || email == "" || phone == "" || nid == "" || password == "")
            {
                MessageBox.Show("Please fillup all the fields");
                c = true;
            }
            if (!c)
            {
                if (!m.VerifyName(name))
                {
                    MessageBox.Show("Name can contain only alphabets");
                    c = true;
                }
                else
                {
                    name = m.FormatName(name);
                }
            }
            if (!c)
            {
                if (!m.IsValidEmail(email))
                {
                    MessageBox.Show("Email is not valid");
                    c = true;
                }
            }
            if (!c)
            {
                if (!m.VerifyPhoneNumber(phone))
                {
                    MessageBox.Show("Phone number can only contain digits");
                    c = true;
                }
                else if ((phone.Length != 11))
                {
                    MessageBox.Show("Phone number must have 11 digits");
                    c = true;
                }
                else if (!phone[0].ToString().Equals("0") || !phone[1].ToString().Equals("1"))
                {
                    MessageBox.Show("Phone number must start with 01");
                    c = true;
                }

            }
            if (!c)
            {
                Login l = new Login(login.UserId, email, password, login.Role);
                lc.UpdateLogin(l);

                Supplier supplier = new Supplier(login.UserId, name, email, phone, nid, sc.SearchSupplier(login.UserId).RegisterDate);
                sc.UpdateSupplier(supplier);

                MessageBox.Show("Information updated");

                this.Hide();
                SupplierProfile sp = new SupplierProfile(login);
                sp.Show();
            }
        }
    }
}
