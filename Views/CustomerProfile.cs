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
    public partial class CustomerProfile : Form
    {
        Login login;
        string newCartName;
        CustomerController cc = new CustomerController();
        public CustomerProfile(Login l, string ncartName)
        {
            InitializeComponent();
            login = l;
            newCartName = ncartName;
        }

        private void CustomerProfile_Load(object sender, EventArgs e)
        {
            Customer c = cc.SearchCustomer(login.UserId);
            IdText.Text = c.UserId;
            NameText.Text = c.Name;
            EmailText.Text = c.Email;
            PhoneNumberText.Text = c.PhoneNumber;
            OrderAmountText.Text = c.TotalOrderAmount.ToString();
            OrderCountText.Text = c.TotalOrderCount.ToString();
            AddressText.Text = c.Address;
            DateText.Text = c.RegisterDate;
            PasswordText.Text = login.Password;
            


        }

        

        private void OrderHistoryButton_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            AllOrderView ov = new AllOrderView(login, newCartName);
            ov.Show();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditCustomerInfo ec = new EditCustomerInfo(login, newCartName);
            ec.Show();

        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductView pv = new ProductView(login, newCartName);
            pv.Show();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do you want to delete account?", "Delete Account", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
            {
                Methods m = new Methods();
                m.DropCart(newCartName);

                CustomerController cc = new CustomerController();
                cc.DeleteCustomer(login.UserId);

                LoginController lc = new LoginController();
                lc.DeleteLogin(login.UserId);
                
                this.Hide();
                LoginView lv = new LoginView();
                lv.Show();
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            Methods m = new Methods();
            CartController cart = new CartController();
            ProductController pc = new ProductController();
            LoginView lv = new LoginView();

            if(!m.IsEmpty(newCartName))
            {
                List<Product> products = cart.GetAllData(newCartName);

                if (MessageBox.Show("You have products in your cart. Do you want to purchase them?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int amount = 0;
                    
                    foreach(Product p in products)
                    {
                        amount += p.Quantity * p.Price;
                    }
                    this.Hide();
                    CartView cv = new CartView(login, newCartName, amount);
                    cv.Show();
                }
                else
                {
                    foreach(Product p in products)
                    {
                        Product ap = pc.SearchProduct(p.ProductId);
                        Product product = new Product(ap.ProductId, ap.Name, ap.Price, ap.Quantity+p.Quantity, ap.Category);
                        pc.UpdateProduct(product);
                    }
                    
                    
                    m.DropCart(newCartName);
                    this.Hide();
                    lv.Show();
                    
                }
            }
            else
            {
                m.DropCart(newCartName);
                this.Hide();
                lv.Show();
            }

        }
    }
}
