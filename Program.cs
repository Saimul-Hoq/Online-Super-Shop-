using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OnlineSuperShop.Controllers;
using OnlineSuperShop.Models;
using OnlineSuperShop.Views;

namespace OnlineSuperShop
{
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Methods m = new Methods();
            OrderController oc = new OrderController();
            string cartName = oc.GenerateId();

            try
            {
                m.DropCart(cartName);
            }
            catch(Exception ex) 
            {

            }

            Application.Run(new LoginView());
        }
    }
}
