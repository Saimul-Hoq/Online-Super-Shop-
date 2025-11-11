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
    public partial class EditManagerInfo : Form
    {
        Login login;
        ManagerController mc = new ManagerController();
        LoginController lc = new LoginController();
        Methods m = new Methods();
        public EditManagerInfo(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void EditManagerInfo_Load(object sender, EventArgs e)
        {
            Manager manager = mc.SearchManager(login.UserId);

            NameText.Text = manager.Name;
            EmailText.Text = manager.Email;
            PasswordText.Text = login.Password;
            PhoneText.Text = manager.PhoneNumber;
            NidText.Text = manager.NidNumber;


        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void SaveButton_Click(object sender, EventArgs e)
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

                Manager m = mc.SearchManager(login.UserId);
                Manager manager = new Manager(m.UserId, name, email, phone, nid, m.Gender, m.HireDate, m.Salary, m.DateOfBirth);
                mc.UpdateManager(manager);

                MessageBox.Show("Information updated");

                this.Hide();
                ManagerProfile mp = new ManagerProfile(login);
                mp.Show();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerProfile mp = new ManagerProfile(login);
            mp.Show();
        }
    }
}
