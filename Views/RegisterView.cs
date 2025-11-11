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
    public partial class RegisterView : Form
    {
        LoginController lc = new LoginController();
        CustomerController cc = new CustomerController();
        SupplierController sc = new SupplierController();
        Methods m = new Methods();
        public RegisterView()
        {
            InitializeComponent();
        }

        private void RegisterView_Load(object sender, EventArgs e)
        {
            NameText.Enabled = false;
            EmailText.Enabled = false;
            PasswordText.Enabled = false;
            PhoneNumberText.Enabled = false;
            AddressText.Enabled = false;
        }

        private void UserComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (UserComboBox.Text == "Customer")
            {
                string id = cc.GenerateId();
                UserIdText.Text = id;
                NameText.Enabled = true;
                EmailText.Enabled = true;
                PasswordText.Enabled = true;
                PhoneNumberText.Enabled = true;
                AddressText.Enabled = true;
                AddressLabel.Text = "Address :";


            }
            else
            {
                string id = sc.GenerateId();
                UserIdText.Text = id;
                NameText.Enabled = true;
                EmailText.Enabled = true;
                PasswordText.Enabled = true;
                PhoneNumberText.Enabled = true;
                AddressText.Enabled = true;
                AddressLabel.Text = "NID Number :";
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            string userId = UserIdText.Text;
            string name = NameText.Text;
            string email = EmailText.Text;
            string password = PasswordText.Text;
            string phoneNumber = PhoneNumberText.Text;
            string address = AddressText.Text;

            bool c = false;
            if (userId=="" || name=="" || email=="" || password=="" ||  phoneNumber=="" ||  address=="")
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

            if(!c)
            {
                if(!m.IsValidEmail(email))
                {
                    MessageBox.Show("Email is not valid");
                    c = true;
                }
            }

            if (!c)
            {
                if (!m.VerifyPhoneNumber(phoneNumber))
                {
                    MessageBox.Show("Phone number can only contain digits");
                    c = true;
                }
                else
                {
                    if (phoneNumber.Length != 11)
                    {
                        MessageBox.Show("Phone number must contain 11 digits");
                        c = true;
                    }
                    else
                    {
                        if (phoneNumber[0] != '0' || phoneNumber[1] != '1')
                        {
                            MessageBox.Show("Phone number must start with with 01");
                            c = true;
                        }
                    }
                }
                
            }
            if(!c)
            {
                if (userId[0].ToString().Equals("C"))
                {
                    Login login = new Login(userId, email, password, 3);
                    DateTime td = DateTime.Today;
                    string today = td.ToString("dd-MMM-yyyy");
                    Customer customer = new Customer(userId, name, email, phoneNumber, 0, 0, address, today);
                    lc.AddLogin(login);
                    cc.AddCustomer(customer);
                    MessageBox.Show("Customer added successfully");
                }
                else
                {
                    Login login = new Login(userId, email, password, 4);
                    DateTime td = DateTime.Today;
                    string today = td.ToString("dd-MMM-yyyy");
                    Supplier supplier = new Supplier(userId, name, email, phoneNumber, address, today);
                    lc.AddLogin(login);
                    sc.AddSupplier(supplier);
                    MessageBox.Show("Supplier added successfully");
                }
                
                this.Hide();
                LoginView lv = new LoginView();
                lv.Show();
                
            }


            
            
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginView lv = new LoginView();
            lv.Show();
        }
    }
}
