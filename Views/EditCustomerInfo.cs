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
    public partial class EditCustomerInfo : Form
    {
        Login login;
        string cartName;
        CustomerController cc = new CustomerController();
        LoginController lc = new LoginController();
        Methods m = new Methods();
        public EditCustomerInfo(Login l, string cName)
        {
            InitializeComponent();
            login = l;
            cartName = cName;
        }

        private void EditCustomerInfo_Load(object sender, EventArgs e)
        {
            Customer c = cc.SearchCustomer(login.UserId);
            NameText.Text = c.Name;
            EmailText.Text = c.Email;
            AddressText.Text = c.Address;
            PhoneText.Text = c.PhoneNumber;
            PasswordText.Text = login.Password;

        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            string name = NameText.Text;
            string email = EmailText.Text;
            string phone = PhoneText.Text;
            string address = AddressText.Text;
            string password = PasswordText.Text;
            bool c = false;
            if (name == "" || email == "" || phone =="" || address=="" || password=="")
            {
                MessageBox.Show("Please fillup all the fields");
                c = true;
            }
            if(!c)
            {
                if(!m.VerifyName(name))
                {
                    MessageBox.Show("Name can contain only alphabets");
                    c = true;
                }
                else
                {
                    name = m.FormatName(name);
                }
            }
            if(!c)
            {
                if(!m.IsValidEmail(email))
                {
                    MessageBox.Show("Email is not valid");
                    c = true;
                }
            }
            if(!c)
            {
                if(!m.VerifyPhoneNumber(phone))
                {
                    MessageBox.Show("Phone number can only contain digits");
                    c = true;
                }
                else if((phone.Length!=11))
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
            if(!c)
            {
                Login l = new Login(login.UserId, email, password, login.Role);
                lc.UpdateLogin(l);

                Customer cus = cc.SearchCustomer(login.UserId);
                Customer customer = new Customer(cus.UserId, name, email, phone, cus.TotalOrderAmount, cus.TotalOrderCount, address, cus.RegisterDate );
                cc.UpdateCustomer(customer);

                MessageBox.Show("Customer information updated");
                this.Hide();
                CustomerProfile cp = new CustomerProfile(login, cartName);
                cp.Show();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerProfile cp = new CustomerProfile(login, cartName);
            cp.Show();

        }
    }
}
