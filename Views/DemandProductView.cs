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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Views
{
    public partial class DemandProductView : Form
    {
        ProductController pc = new ProductController();
        DemandController dc = new DemandController();
        BidController bc = new BidController();
        Login login;
        
        public DemandProductView(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void DemandProductView_Load(object sender, EventArgs e)
        {
            ProductDataGrid.DataSource = pc.GetAllData();
            DemandDataGrid.DataSource = dc.GetAllData();
            NewProductIdText.Text = pc.GenerateId();
        }

        private void reset()
        {
           
            CategoryComboBox.SelectedIndex = 0;
            ProductDataGrid.DataSource = pc.GetAllData();
            DemandDataGrid.DataSource= dc.GetAllData();
            SearchNameText.Clear();
            ProductIdText.Clear();
            NameText.Clear();
            SetQuantityText.Clear();
            NewProductIdText.Clear();
            NewNameText.Clear();
            PriceText.Clear();
            NewSetQuantityText.Clear();
            NewCatagoryComboBox.SelectedIndex = 0;
            DemandCategoryComboBox.SelectedIndex = 0;
            SearchDemandText.Clear();
            IdText.Clear();
            NText.Clear();
            UpdatedQuantityText.Clear();
            NewProductIdText.Text = pc.GenerateId();

        }
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(CategoryComboBox.SelectedIndex == 0)
            {
                ProductDataGrid.DataSource = pc.GetAllData();
            }
            else
            {
                ProductDataGrid.DataSource = pc.GetProductbyCategory(CategoryComboBox.Text);
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string name = SearchNameText.Text;
            if(name=="")
            {
                MessageBox.Show("Please enter a name to search");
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
                

            }

        }

        private void DemandButton_Click(object sender, EventArgs e)
        {
            string productId = ProductIdText.Text;
            string name = NameText.Text;
            string squantity = SetQuantityText.Text;
            int quantity;
            if(productId=="")
            {
                MessageBox.Show("First select a product from the product list");
            }
            else if(squantity=="")
            {
                MessageBox.Show("Enter quantity");
            }
            else
            {
                try
                {
                    quantity = Convert.ToInt32(squantity);
                    if(quantity<=0)
                    {
                        MessageBox.Show("Quantity must be greater than 0");
                    }
                    else
                    {
                        if(bc.IsContain(productId))
                        {
                            MessageBox.Show("This product is already listed by supplier");
                        }
                        else if(dc.IsContain(productId))
                        {
                            
                            List<Demand> dl = dc.SearchByName(name);
                            Demand d = dl[0];                          
                            int aq = d.Quantity + quantity;                           
                            dc.UpdateDemand(productId, aq);
                            reset();
                            MessageBox.Show("Product Demanded");
                        }
                        else
                        {
                            Demand demand = new Demand(productId, name, quantity, pc.SearchProduct(productId).Category);
                            dc.AddDemand(demand);
                            reset();
                            MessageBox.Show("Product Demanded");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Quantity must an integer value");
                }
            }

            
        }

        private void NewDemandButton_Click(object sender, EventArgs e)
        {
            string productId = NewProductIdText.Text;     
            string name = NewNameText.Text;
            string category = NewCatagoryComboBox.Text;
            
            string squantity = NewSetQuantityText.Text;
            int quantity;
            string sprice = PriceText.Text;
            int price;
            
            if(sprice=="")
            {
                MessageBox.Show("Set a price");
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
                        if (name == "")
                        {
                            MessageBox.Show("Enter product name");
                        }
                        else if (category == "")
                        {
                            MessageBox.Show("Select a category");
                        }
                        else if (squantity == "")
                        {
                            MessageBox.Show("Enter quantity");
                        }
                        else
                        {
                            try
                            {
                                quantity = Convert.ToInt32(squantity);
                                if (quantity <= 0)
                                {
                                    MessageBox.Show("Quantity must be greater than 0");
                                }
                                else
                                {
                                    if (pc.SearchName(name))
                                    {
                                        MessageBox.Show("This product is already added in the product list");
                                    }
                                    else
                                    {
                                        Product p = new Product(productId, name, price, 0, category);
                                        pc.AddProduct(p);

                                        Demand demand = new Demand(productId, name, quantity, category);
                                        dc.AddDemand(demand);

                                        MessageBox.Show("Demand Added");
                                        reset();

                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Quantity must be an integer value");
                            }
                        }
                    }

                   
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Price must be an integer value");
                }
            }
           

        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerView mv = new ManagerView(login);
            mv.Show();
        }

        private void DemandCategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(DemandCategoryComboBox.SelectedIndex == 0)
            {
                DemandDataGrid.DataSource = dc.GetAllData();
            }
            else
            {
                DemandDataGrid.DataSource = dc.SearchByCategory(DemandCategoryComboBox.Text);
            }
        }

        private void SearchDemandText_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void DemandDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = DemandDataGrid.Rows[e.RowIndex];
                IdText.Text = dvr.Cells[0].Value.ToString();
                NText.Text = dvr.Cells[1].Value.ToString();
                UpdatedQuantityText.Text = dvr.Cells[2].Value.ToString();


            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            string id = IdText.Text;
            string name = NText.Text;
            string squantity = UpdatedQuantityText.Text;
            int quantity;
            if(id=="")
            {
                MessageBox.Show("First select a product from the demand list");
            }
            else if(squantity=="")
            {
                MessageBox.Show("Set updated quantity");
            }
            else
            {
                try
                {
                    quantity = Convert.ToInt32(squantity);
                    if(quantity<=0)
                    {
                        MessageBox.Show("Quantity must be greater than 0");
                    }
                    else
                    {
                        BidController bc = new BidController();
                        
                        if(bc.IsContain(id))
                        {
                            MessageBox.Show(name + " is already listed by supplier");
                        }
                        else
                        {
                            DemandController dc = new DemandController();
                            dc.UpdateDemand(id, quantity);

                            reset();
                            MessageBox.Show("Quantity updated");
                        }
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Quantity must be an Integer value");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = SearchDemandText.Text;
            if (name == "")
            {
                MessageBox.Show("Enter name to search");
            }
            else
            {
                DemandDataGrid.DataSource = dc.SearchByName(name);
            }
        }
    }
}
