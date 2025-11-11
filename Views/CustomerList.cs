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
    public partial class CustomerList : Form
    {
        Login login;
        public CustomerList(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void CustomerList_Load(object sender, EventArgs e)
        {
            CustomerController cc = new CustomerController();
            dataGridView1.DataSource = cc.GetAllData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminView av = new AdminView(login);
            av.Show();
        }
    }
}
