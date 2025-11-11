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
    public partial class ManagerProfile : Form
    {
        Login login;
        ManagerController mc = new ManagerController();
        public ManagerProfile(Login l)
        {
            InitializeComponent();
            login = l;
        }

        private void ManagerProfile_Load(object sender, EventArgs e)
        {
            Manager manager = mc.SearchManager(login.UserId);

            IdText.Text = manager.UserId;
            NameText.Text = manager.Name;
            EmailText.Text = manager.Email;
            PasswordText.Text = login.Password;
            PhoneText.Text = manager.PhoneNumber;
            GenderText.Text = manager.Gender;
            HiredateText.Text = manager.HireDate;
            SalaryText.Text = manager.Salary;
            NidText.Text = manager.NidNumber;
            DobText.Text = manager.DateOfBirth;

            var dob = Convert.ToDateTime(manager.DateOfBirth);
            int idob = dob.Year;
            int today = DateTime.Today.Year;
            int age = today - idob;
            AgeText.Text = age.ToString();


        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerView mv = new ManagerView(login);
            mv.Show();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditManagerInfo mi = new EditManagerInfo(login);
            mi.Show();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do you want to delete your account?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                mc.DeleteManager(login.UserId);
                LoginController lc = new LoginController();
                lc.DeleteLogin(login.UserId);

                MessageBox.Show("Account Deleted");

                this.Hide();
                LoginView lv = new LoginView();
                lv.Show();
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginView mv = new LoginView();
            mv.Show();
        }
    }
}
