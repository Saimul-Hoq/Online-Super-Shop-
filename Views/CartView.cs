using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OnlineSuperShop.Controllers;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Views
{
    public partial class CartView : Form
    {
        Login login;
        string cartName;
        int totalAmount;
        CartController cart = new CartController();
        ProductController pc = new ProductController();
        Methods m = new Methods();
        public CartView(Login l, string cName, int amount)
        {
            InitializeComponent();
            login = l;
            cartName = cName;
            totalAmount = amount;
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void CartView_Load(object sender, EventArgs e)
        {
            CartDataGrid.DataSource = cart.GetAllData(cartName);
            AmountText.Text = totalAmount.ToString();
        }

        private void CartDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = CartDataGrid.Rows[e.RowIndex];
                ProductIdText.Text = dvr.Cells[0].Value.ToString();
                NameText.Text = dvr.Cells[1].Value.ToString();
                QuantityText.Text = dvr.Cells[3].Value.ToString();
                

            }
        }

        private void ChangeQuantityButton_Click(object sender, EventArgs e)
        {
            string productId = ProductIdText.Text;
            string name = NameText.Text;
            string squantity = QuantityText.Text;
            int quantity;
            if (squantity == "")
            {
                MessageBox.Show("Please enter a quantity");
            }
            else if(productId=="")
            {
                MessageBox.Show("Please select a product");
            }
            else
            {
                Product product = pc.SearchProduct(productId);
                Product cartProduct = cart.SearchCart(cartName, productId);
                
                try
                {
                    quantity = Convert.ToInt32(QuantityText.Text);

                    if (quantity <= 0)
                    {
                        MessageBox.Show("Quantity must be greater than 0");
                    }
                    else if (quantity > (product.Quantity + cartProduct.Quantity))
                    {
                        int q = product.Quantity + cartProduct.Quantity;
                        MessageBox.Show("Only " + q.ToString() + " units available");
                    }
                    else
                    {
                        if (quantity > cartProduct.Quantity)
                        {
                            int extra_quantity = quantity - cartProduct.Quantity;
                            int extra_amount = extra_quantity * cartProduct.Price;
                            totalAmount = totalAmount + extra_amount;
                            AmountText.Text = totalAmount.ToString();

                            int p_quantity = product.Quantity - extra_quantity;
                            Product p = new Product(productId, name, product.Price, p_quantity, product.Category);
                            pc.UpdateProduct(p);

                            int c_quantity = cartProduct.Quantity + extra_quantity;
                            Product cp = new Product(productId, name, cartProduct.Price, c_quantity, cartProduct.Category);
                            cart.UpdateCart(cartName, cp);

                        }
                        else if (quantity < cartProduct.Quantity)
                        {
                            int extra_quantity = cartProduct.Quantity - quantity;
                            int extra_amount = extra_quantity * cartProduct.Price;
                            totalAmount = totalAmount - extra_amount;
                            AmountText.Text = totalAmount.ToString();

                            int p_quantity = product.Quantity + extra_quantity;
                            Product p = new Product(productId, name, product.Price, p_quantity, product.Category);
                            pc.UpdateProduct(p);

                            int c_quantity = cartProduct.Quantity - extra_quantity;
                            Product cp = new Product(productId, name, cartProduct.Price, c_quantity, cartProduct.Category);
                            cart.UpdateCart(cartName, cp);
                        }

                        CartDataGrid.DataSource = cart.GetAllData(cartName);

                        MessageBox.Show("Quantity Changed");
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Quantity must contain Integer value");
                }
                
               


            }
        }

        private void QuantityText_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void GoToProductListButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductView pv = new ProductView(login, cartName);
            pv.Show();

        }

        private void RemoveFromCartButton_Click(object sender, EventArgs e)
        {
            string productId = ProductIdText.Text;
            if(productId=="")
            {
                MessageBox.Show("Please first select a product");
            }
            else
            {
                int quantity = cart.SearchCart(cartName, productId).Quantity;
                totalAmount = totalAmount - quantity * cart.SearchCart(cartName, productId).Price;
                cart.DeleteCart(cartName, productId);

                Product p = pc.SearchProduct(productId);
                int q = quantity + p.Quantity;
                Product product = new Product(productId, p.Name, p.Price, q, p.Category);
                pc.UpdateProduct(product);

                CartDataGrid.DataSource = cart.GetAllData(cartName);
                AmountText.Text = totalAmount.ToString();

                ProductIdText.Clear();
                NameText.Clear();
                QuantityText.Clear();

                if (m.IsEmpty(cartName))
                {
                    this.Hide();
                    ProductView pv = new ProductView(login, cartName);
                    pv.Show();
                }
            }
                
        }

        private void PurchaseButton_Click(object sender, EventArgs e)
        {
            string samount = GivenAmountText.Text;
            int amount;
            if(samount=="")
            {
                MessageBox.Show("Please enter amount");
            }
            else
            {
                try
                {
                    amount = Convert.ToInt32(samount);

                    if (amount != Convert.ToInt32(AmountText.Text))
                    {
                        MessageBox.Show("Enter amount " + AmountText.Text);
                    }
                    else
                    {
                        DateTime today = DateTime.Today;
                        string orderDate = today.ToString("dd-MMM-yyyy");
                        Order order = new Order(cartName, login.UserId, orderDate, amount);
                        OrderController oc = new OrderController();
                        oc.AddOrder(order);



                        CustomerController cc = new CustomerController();
                        Customer c = cc.SearchCustomer(login.UserId);
                        int totalOrderCount = c.TotalOrderCount + 1;
                        int totalOrderAmount = c.TotalOrderAmount + amount;
                        Customer customer = new Customer(c.UserId, c.Name, c.Email, c.PhoneNumber, totalOrderAmount, totalOrderCount, c.Address, c.RegisterDate);
                        cc.UpdateCustomer(customer);

                        //List<Product> products = pc.GetAllData();
                        //List<string> ids = new List<string>();
                        //foreach (Product p in products)
                        //{
                        //    if (p.Quantity == 0)
                        //    {
                        //        ids.Add(p.ProductId);
                        //    }
                        //}
                        //foreach (string id in ids)
                        //{
                        //    pc.DeleteProduct(id);
                        //}

                        Accounts a  = new Accounts();
                        a.AddSellAmount(amount);

                        MessageBox.Show("Product Purchased");

                        OrderController oc2 = new OrderController();
                        string new_cartName = oc2.GenerateId();
                        m.CreateCart(new_cartName);
                        this.Hide();
                        ProductView pv = new ProductView(login, new_cartName);
                        pv.Show();


                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Amount must be Integer");
                }
                
                
            }
        }
    }
}
