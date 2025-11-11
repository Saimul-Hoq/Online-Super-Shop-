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
    public partial class LoginView : Form
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void LoginView_Load(object sender, EventArgs e)
        {

        }

        private void SignUpButton_Click(object sender, EventArgs e)
        {
            string userId = UserIdText.Text;
            string password = PasswordText.Text;

            if(userId == "" || password == "")
            {
                if(userId == "")
                {
                    MessageBox.Show("Please enter your User ID.");
                }
                else
                {
                    MessageBox.Show("Please enter your Password.");

                }
            }
            else
            {
                LoginController lc = new LoginController();
                
                Login login = lc.SearchLogin(userId, password);
                if(login==null)
                {
                    MessageBox.Show("Invalid User ID or Password.");
                }
                else
                {
                    this.Hide();
                    if(login.Role == 3)
                    {
                        OrderController oc = new OrderController();
                        Methods m = new Methods();

                        string cartName = oc.GenerateId();
                        m.CreateCart(cartName);
                        
                        
                        ProductView productView = new ProductView(login, cartName);
                        productView.Show();
                    }
                    else if(login.Role == 2)
                    {
                        ManagerView mv = new ManagerView(login);
                        mv.Show();
                    }
                    else if(login.Role == 4)
                    {
                        SupplierView sv = new SupplierView(login);
                        sv.Show();
                    }
                    else if(login.Role==1)
                    {
                        this.Hide();
                        AdminView av = new AdminView(login);    
                        av.Show();
                    }
                }
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegisterView rv = new RegisterView();
            rv.Show();
        }
    }
}
