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
    public partial class ProductView : Form
    {
        Login login;
        string cartName;
        ProductController pc = new ProductController();
        CartController cart = new CartController();
        static int amount = 0;
        public ProductView(Login l, string cName)
        {
            InitializeComponent();
            login = l;
            cartName = cName;
            amount = 0;
        }

        private void Reset()
        {
            CategoryComboBox.SelectedIndex = 0;
            ProductDataGrid.DataSource = pc.GetAllData();
            SearchNameText.Clear();
            ProductIdText.Clear();
            NameText.Clear();
            PriceText.Clear();
            AvailableText.Clear();
            CategoryText.Clear();
            QuantityText.Clear();
            QuantityText.Enabled = true; ;
            AddCartButton.Enabled = true; ;
            AddCartButton.Text = "Add to Cart";
        }
        private void ProductView_Load(object sender, EventArgs e)
        {
           
            ProductDataGrid.DataSource = pc.GetAllData();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = CategoryComboBox.Text;
            if(category.Equals("All"))
            {
                ProductDataGrid.DataSource = pc.GetAllData();
            }
            else
            {
                ProductDataGrid.DataSource = pc.GetProductbyCategory(category);
            }
                

        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string name = SearchNameText.Text;
            if(name=="")
            {
                MessageBox.Show("Please enter a product name to search");
            }
            else
            {
                ProductDataGrid.DataSource = pc.GetProductbyName(name);
            }
        }

        private void ProductDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = ProductDataGrid.Rows[e.RowIndex];
                ProductIdText.Text = dvr.Cells[0].Value.ToString();
                NameText.Text = dvr.Cells[1].Value.ToString();
                PriceText.Text = dvr.Cells[2].Value.ToString();
                AvailableText.Text = dvr.Cells[3].Value.ToString();
                CategoryText.Text = dvr.Cells[4].Value.ToString();

                int available = Convert.ToInt32(AvailableText.Text);
                if(available == 0)
                {
                    QuantityText.Enabled = false;
                    AddCartButton.Enabled = false;
                    AddCartButton.Text = "Unavailable";
                }
                else
                {
                    QuantityText.Enabled = true; ;
                    AddCartButton.Enabled = true; ;
                    AddCartButton.Text = "Add to Cart";
                }

            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            Reset();
        }

        
        private void AddCartButton_Click(object sender, EventArgs e)
        {
            string productId = ProductIdText.Text;
            string name = NameText.Text;
            int price; 
            int available; 
            string category = CategoryText.Text;
            string squantity = QuantityText.Text;
            int quantity;
            if(productId=="")
            {
                MessageBox.Show("Please first select a product from the product list");
            }
            else if(squantity=="")
            {
                MessageBox.Show("Please enter quantity");

            }
            else
            {
                price = Convert.ToInt32(PriceText.Text);
                available = Convert.ToInt32(AvailableText.Text);
                try
                {
                    quantity = Convert.ToInt32(squantity);

                    if (quantity <= 0)
                    {
                        MessageBox.Show("Quantity must be greater than 0");
                    }
                    else if (quantity > available)
                    {
                        MessageBox.Show("Only " + available.ToString() + " units available");
                    }
                    else
                    {

                        Product temp = cart.SearchCart(cartName, productId);
                        if (temp == null)
                        {
                            Product p = new Product(productId, name, price, quantity, category);
                            cart.AddCart(cartName, p);
                        }
                        else
                        {
                            int total_quantity = temp.Quantity + quantity;
                            Product p = new Product(productId, name, price, total_quantity, category);
                            cart.UpdateCart(cartName, p);
                        }


                        Product product = pc.SearchProduct(productId);
                        int q = product.Quantity;
                        q -= quantity;


                        Product pr = new Product(productId, name, price, q, category);
                        pc.UpdateProduct(pr);




                        Reset();
                        MessageBox.Show("Product added to cart");

                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Quantity must be an Integer value");
                }
                
            }
            
            
        }

        private void GoCartButton_Click(object sender, EventArgs e)
        {

            


            Methods m = new Methods();
            if(m.IsEmpty(cartName))
            {
                MessageBox.Show("Your cart is empty");
            }
            else
            {
                List<Product> products = cart.GetAllData(cartName);

                foreach (Product p in products)
                {
                    amount += p.Price * p.Quantity;
                }

                this.Hide();
                CartView cv = new CartView(login, cartName, amount);
                cv.Show();
            }

                
        }

        private void ProfileButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerProfile cp = new CustomerProfile(login, cartName);
            cp.Show();
        }
    }
}
