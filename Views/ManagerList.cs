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
    public partial class ManagerList : Form
    {
        Login login;
        ManagerController mc = new ManagerController();
        public ManagerList(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void ManagerList_Load(object sender, EventArgs e)
        {
            ManagerListDataGrid.DataSource = mc.GetAllData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminView av = new AdminView(login);
            av.Show();
        }
    }
}
