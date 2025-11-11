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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OnlineSuperShop.Views
{
    public partial class AddProductView : Form
    {
        Login login;
        ProductController pc = new ProductController();
        BidController bc = new BidController();
        DemandController dc = new DemandController();
        public AddProductView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void Reset()
        {
            BidCatagoryComboBox.SelectedIndex = 0;
            ProductCategoryComboBox.SelectedIndex = 0;
            SearchNameText.Clear();
            PNameText.Clear();
            BidDataGrid.DataSource = bc.GetAllData();
            ProductDataGrid.DataSource = pc.GetAllData();
            SupplierIdText.Clear();
            SupplierNameText.Clear();
            ProductIdText.Clear();
            ProductNameText.Clear();
            PriceText.Clear();
            QuantityText.Clear();
            IdText.Clear();
            NameText.Clear();
            SetPriceText.Clear();
            TotalPriceText.Clear();
        }

        private void AddProductView_Load(object sender, EventArgs e)
        {
            BidDataGrid.DataSource = bc.GetAllData();
            ProductDataGrid.DataSource = pc.GetAllData();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void BidCatagoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(BidCatagoryComboBox.SelectedIndex == 0)
            {
                BidDataGrid.DataSource = bc.GetAllData();
            }
            else
            {
                BidDataGrid.DataSource = bc.SearchByCategory(BidCatagoryComboBox.Text);
            }
        }

        private void SearchNameText_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void ProductCategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ProductCategoryComboBox.SelectedIndex == 0)
            {
                ProductDataGrid.DataSource = pc.GetAllData();
            }
            else
            {
                ProductDataGrid.DataSource = pc.GetProductbyCategory(ProductCategoryComboBox.Text);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = PNameText.Text;
            if(name == "")
            {
                MessageBox.Show("Enter a product name to search");
            }
            else
            {
                ProductDataGrid.DataSource = pc.GetProductbyName(name);
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerView mv = new ManagerView(login);
            mv.Show();
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string name = SearchNameText.Text;
            if (name == "")
            {
                MessageBox.Show("Enter a name to search");
            }
            else
            {
                BidDataGrid.DataSource = bc.SearchByName(name);
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void BidDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = BidDataGrid.Rows[e.RowIndex];
                SupplierIdText.Text = dvr.Cells[0].Value.ToString();
                SupplierNameText.Text = dvr.Cells[1].Value.ToString();
                ProductIdText.Text = dvr.Cells[2].Value.ToString();
                ProductNameText.Text = dvr.Cells[3].Value.ToString();
                PriceText.Text = dvr.Cells[4].Value.ToString();
                QuantityText.Text = dvr.Cells[5].Value.ToString();

                int price = Convert.ToInt32(PriceText.Text);
                int quantity = Convert.ToInt32(QuantityText.Text);
                int totalPrice = price * quantity;
                string tprice = totalPrice.ToString();

                TotalPriceText.Text = tprice;

            }

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string supplierId = SupplierIdText.Text;
            string supplierName = SupplierNameText.Text;
            string productId = ProductIdText.Text;
            string productName = ProductNameText.Text;
            int price;
            int quantity;
            if(supplierId=="")
            {
                MessageBox.Show("First select a product from the bidding list");
            }
            else
            {
                price = Convert.ToInt32(PriceText.Text);
                quantity = Convert.ToInt32(QuantityText.Text);

                Product p = pc.SearchProduct(productId);
                Product product = new Product(productId, p.Name, p.Price, p.Quantity+quantity, p.Category);
                pc.UpdateProduct(product);

                Bid bid = new Bid(supplierId, supplierName, productId, productName, price, quantity, p.Category);
                bc.AddAcceptedBid(bid);

                

               

                List<Bid> rejectedBid = bc.SearchByName(productName);
                foreach(Bid b in rejectedBid)
                {
                    if(b!=bid)
                    {
                        bc.AddRejectedBid(b);
                    }
                }

                bc.DeleteBid(productId);
                dc.DeleteDemand(productId);

                int totalPrice = price * quantity;
                AccountController ac = new AccountController();
                ac.AddBuyAmount(totalPrice);

                Reset();
                MessageBox.Show("Product added successfully");

            }
        }

        private void ProductDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex != -1)
            {
                DataGridViewRow dvr = ProductDataGrid.Rows[e.RowIndex];
                IdText.Text = dvr.Cells[0].Value.ToString();
                NameText.Text = dvr.Cells[1].Value.ToString();
                SetPriceText.Text = dvr.Cells[2].Value.ToString();
                
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            string productId = IdText.Text;
            string productName = NameText.Text;
            string sprice = SetPriceText.Text;
            int price;
            if(productId=="")
            {
                MessageBox.Show("First select a product from the product list to update");
            }
            else if(sprice=="")
            {
                MessageBox.Show("Enter amount");
            }
            else
            {
                try
                {
                    price = Convert.ToInt32(sprice);

                    if(price<=0)
                    {
                        MessageBox.Show("Price must be greater than 0");
                    }
                    else
                    {
                        Product p = pc.SearchProduct(productId);
                        Product product = new Product(p.ProductId, p.Name, price, p.Quantity, p.Category);
                        pc.UpdateProduct(product);

                        Reset();

                        MessageBox.Show("Product price updated");
                    }
                        
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Price must be an Integer value");
                }
            }
        }
    }
}
