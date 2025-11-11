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
    public partial class DetailedOrderView : Form
    {
        Login login;
        string cartName;
        string newCartName;
        List<Product> selected_prodcut = new List<Product>();
        CartController cart = new CartController();
        OrderController oc  = new OrderController();
        ProductController pc = new ProductController();
        public DetailedOrderView(Login l, string cName, string nCartName)
        {
            InitializeComponent();
            login = l;
            cartName = cName;
            newCartName = nCartName;
        }

        

        private void DetailedOrderView_Load(object sender, EventArgs e)
        {
            CartDataGrid.DataSource = cart.GetAllData(cartName);
            Order order = oc.SearchOrder(cartName);
            OrderIdText.Text = order.OrderId;
            OrderDateText.Text = order.OrderDate;
            AmountText.Text = order.Amount.ToString();
        }

        private void PlaceOrderButton_Click(object sender, EventArgs e)
        {
            List<Product> products = cart.GetAllData(cartName);
            
            foreach (Product p in products)
            {
               
                Product ap = pc.SearchProduct(p.ProductId);
                Product cp = cart.SearchCart(cartName, p.ProductId);

                if (pc.SearchId(p.ProductId) && pc.SearchProduct(p.ProductId).Quantity!=0)
                {
                    if(ap.Quantity < cp.Quantity)
                    {
                        
                        if (MessageBox.Show(p.Name + " Only "+ ap.Quantity + " units available. Do you want to continue with it?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        {
                            selected_prodcut.Clear();
                            break;
                        }
                        else
                        {
                            selected_prodcut.Add(p);
                            
                        }
                    }
                    else
                    {
                        selected_prodcut.Add(p);
                    }
                    
                    
                }
                else
                {
                    if(MessageBox.Show(p.Name+" is currently unavailable. Do you want to continue without it?","", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.No)
                    {
                        selected_prodcut.Clear();
                        break;
                    }
                }
            }
            int amount = 0;
            if(selected_prodcut.Count == 0)
            {
                MessageBox.Show("No products available");
            }
            else
            {
                foreach (Product p in selected_prodcut)
                {
                    Product ap = pc.SearchProduct(p.ProductId);
                    Product cp = cart.SearchCart(cartName, p.ProductId);
                    int available = ap.Quantity;
                    int quantity = cp.Quantity;
                    if (quantity <= available)
                    {
                        Product app = new Product(ap.ProductId, ap.Name, ap.Price, ap.Quantity - quantity, ap.Category);
                        pc.UpdateProduct(app);

                        Product cpp = new Product(ap.ProductId, ap.Name, ap.Price, quantity, ap.Category);
                        cart.AddCart(newCartName, cpp);

                        amount += (quantity * ap.Price);
                    }
                    else
                    {
                        Product app = new Product(ap.ProductId, ap.Name, ap.Price, 0, ap.Category);
                        pc.UpdateProduct(app);

                        Product cpp = new Product(ap.ProductId, ap.Name, ap.Price, available, ap.Category);
                        cart.AddCart(newCartName, cpp);

                        amount += (available * ap.Price);
                    }

                }

                this.Hide();
                CartView cv = new CartView(login, newCartName, amount);
                cv.Show();
            }
                

            



        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AllOrderView ov = new AllOrderView(login, newCartName);
            ov.Show();
        }
    }
}

