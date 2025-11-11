using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OnlineSuperShop.Controllers;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Views
{
    public partial class AddAdminView : Form
    {
        Login login;
        AdminController ac = new AdminController();
        Methods m = new Methods();
        public AddAdminView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddAdminView_Load(object sender, EventArgs e)
        {
            IdText.Text = ac.GenerateId();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string userId = IdText.Text;
            string name = NameText.Text;
            string email = EmailText.Text;
            string phone = PhoneText.Text;
            string password = PasswordText.Text;
            string nid = NidText.Text;
            string dob = dateTimePicker.Text;
            var dateOfBirth = dateTimePicker.Value;
            string gender = "";
            if(MaleButton.Checked)
            {
                gender = "Male";
            }
            else if(FemaleButton.Checked) 
            {
                gender = "Female";
            }

            bool c = false;
            if (userId == "" || name == "" || email == "" || password == "" || phone == "" || nid == "" || dob=="" || gender=="")
            {
                MessageBox.Show("Please fillup all the fields");
                c = true;

            }

            if (!c)
            {
                if (!m.VerifyName(name))
                {
                    MessageBox.Show("Name can only contain alphabets");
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
                else
                {
                    if (phone.Length != 11)
                    {
                        MessageBox.Show("Phone number must contain 11 digits");
                        c = true;
                    }
                    else
                    {
                        if (phone[0] != '0' || phone[1] != '1')
                        {
                            MessageBox.Show("Phone number must start with with 01");
                            c = true;
                        }
                    }
                }

            }

            if(!c)
            {
                string db = dateOfBirth.ToString("dd-MMM-yyyy");
                Login login = new Login(userId, email, password, 1);
                LoginController lc = new LoginController();
                lc.AddLogin(login);


                Admin admin = new Admin(userId, name, email, phone, nid, gender, db);
                ac.AddAdmin(admin);

                MessageBox.Show("Admin added Successfully");
                this.Hide();
                AdminView av = new AdminView(login);
                av.Show();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminView av = new AdminView(login);
            av.Show();
        }
    }
}
