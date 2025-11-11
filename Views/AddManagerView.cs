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
    public partial class AddManagerView : Form
    {
        Login login;
        LoginController lc = new LoginController();
        ManagerController mc = new ManagerController();
        Methods m = new Methods();
        public AddManagerView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void AddManagerView_Load(object sender, EventArgs e)
        {
            IdText.Text = mc.GenerateId();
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
            string ssalary = SalaryText.Text;
            string gender = "";
            if (MaleButton.Checked)
            {
                gender = "Male";
            }
            else if (FemaleButton.Checked)
            {
                gender = "Female";
            }

            bool c = false;
            if (userId == "" || name == "" || email == "" || password == "" || phone == "" || nid == "" || dob == "" || gender == "" || ssalary=="")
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

            if (!c)
            {
                try
                {
                    int salary = Convert.ToInt32(ssalary);
                    if(salary<=0)
                    {
                        MessageBox.Show("Salary must be greater than 0");
                    }
                    else
                    {
                        
                        Login login = new Login(userId, email, password, 2);
                        LoginController lc = new LoginController();
                        lc.AddLogin(login);

                        string db = dateOfBirth.ToString("dd-MMM-yyyy");
                        string hireDate = DateTime.Today.ToString("dd-MMM-yyyy");
                        Manager manager = new Manager(userId, name, email, phone, nid, gender, hireDate, salary.ToString(), db);
                        mc.AddManager(manager);


                        MessageBox.Show("Manager added Successfully");
                        this.Hide();
                        AdminView av = new AdminView(login);
                        av.Show();
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Salary must be an Integer value"); 
                }
                
                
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
