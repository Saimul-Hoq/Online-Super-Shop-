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
    public partial class SupplierView : Form
    {
        Login login;
        DemandController dc = new DemandController();
        BidController bc = new BidController();
        SupplierController sc = new SupplierController();
        ProductController pc = new ProductController();

        public SupplierView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void reset()
        {
            CatagoryComboBox.SelectedIndex = 0;
            BidCategoryComboBox.SelectedIndex = 0;
            BidNameText.Clear();
            MineCheckBox.Checked = false;
            DemandDataGrid.DataSource = dc.GetAllData();
            BidDataGrid.DataSource = bc.GetAllData();
            ProductIdText.Clear();
            NameText.Clear();
            QuantityText.Clear();
            PriceText.Clear();
            SupplierIdText.Clear();
            SupplierNameText.Clear();
            IdText.Clear();
            ProductNameText.Clear();
            EditBidPriceText.Clear();
            
        }
        private void SupplierView_Load(object sender, EventArgs e)
        {
            DemandDataGrid.DataSource = dc.GetAllData();
            BidDataGrid.DataSource = bc.GetAllData();
        }

        private void CatagoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(CatagoryComboBox.SelectedIndex == 0)
            {
                DemandDataGrid.DataSource = dc.GetAllData();
            }
            else
            {
                DemandDataGrid.DataSource = dc.SearchByCategory(CatagoryComboBox.Text);
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string name = SearchNameText.Text;
            if(name=="")
            {
                MessageBox.Show("Enter a name to search");
            }
            else
            {
                DemandDataGrid.DataSource = dc.SearchByName(name);
            }
        }

        private void BidButton_Click(object sender, EventArgs e)
        {
            string productId = ProductIdText.Text;
            string name = NameText.Text;
            int quantity;
            string sprice = PriceText.Text;
            int price;
            if(productId=="")
            {
                MessageBox.Show("Select a product first");
            }
            else
            {
                quantity = Convert.ToInt32(QuantityText.Text);
                if(sprice=="")
                {
                    MessageBox.Show("Enter a price");
                }
                else
                {
                    try
                    {
                        price = Convert.ToInt32(PriceText.Text);

                        if(price<=0)
                        {
                            MessageBox.Show("Price must be greater than 0");
                        }
                        else
                        {
                            if (bc.IsExist(login.UserId, productId))
                            {
                                MessageBox.Show("You have already bidded for the product");
                            }
                            else
                            {
                                Bid bid = new Bid(login.UserId, sc.SearchSupplier(login.UserId).Name, productId, name, price, quantity, pc.SearchProduct(productId).Category);
                                bc.AddBid(bid);

                                reset();
                                MessageBox.Show("Product added for bidding");
                            }
                        }

                        
                            


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Price must be an Integer value");
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void DemandDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = DemandDataGrid.Rows[e.RowIndex];
                ProductIdText.Text = dvr.Cells[0].Value.ToString();
                NameText.Text = dvr.Cells[1].Value.ToString();
                QuantityText.Text = dvr.Cells[2].Value.ToString();
                
                

            }

        }

        private void MineCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if(MineCheckBox.Checked)
            {
                BidDataGrid.DataSource = bc.SearchBySupplierId(login.UserId);
            }
            else
            {
                BidDataGrid.DataSource = bc.GetAllData();
            }
        }

        private void BidCategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(BidCategoryComboBox.SelectedIndex == 0)
            {
                BidDataGrid.DataSource = bc.GetAllData();
            }
            else
            {
                BidDataGrid.DataSource = bc.SearchByCategory(BidCategoryComboBox.Text);
            }
        }

        private void BidSearchButton_Click(object sender, EventArgs e)
        {
            string name = BidNameText.Text;
            if (name == "")
            {
                MessageBox.Show("Enter a name to search");
            }
            else
            {
                BidDataGrid.DataSource = bc.SearchByName(name);
            }
        }

        private void BidDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = BidDataGrid.Rows[e.RowIndex];
                SupplierIdText.Text = dvr.Cells[0].Value.ToString();
                SupplierNameText.Text = dvr.Cells[1].Value.ToString();
                IdText.Text = dvr.Cells[2].Value.ToString();
                ProductNameText.Text = dvr.Cells[3].Value.ToString();
                EditBidPriceText.Text = dvr.Cells[4].Value.ToString();


            }
        }

        private void EditPriceButton_Click(object sender, EventArgs e)
        {
            string supplierId = SupplierIdText.Text;
            string supplierName = SupplierNameText.Text;
            string productId = IdText.Text;
            string productName = ProductNameText.Text;
            string sprice = EditBidPriceText.Text;
            int price;
            if(supplierId=="")
            {
                MessageBox.Show("First select your bid from the bid list");
            }
            else if(supplierId != login.UserId)
            {
                MessageBox.Show("You cannot edit other's bid. Select your own bid");
            }
            else if(sprice=="")
            {
                MessageBox.Show("Enter a bidding price");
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
                        bc.UpdateBid(supplierId, productId, price);
                        reset();
                        MessageBox.Show("Bidding price updated");
                    }
                        
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Price must be an Integer value");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            SupplierProfile sp = new SupplierProfile(login);
            sp.Show();
        }
    }

}
