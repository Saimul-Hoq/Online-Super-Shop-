using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineSuperShop.Models;

namespace OnlineSuperShop.Controllers
{
    public class AccountController
    {
        Accounts a = new Accounts();

        public void AddSellAmount(int  amount)
        {
            a.AddSellAmount(amount);
        }

        public void AddBuyAmount(int amount)
        {
            a.AddBuyAmmount(amount);
        }

        public Account GetAccount()
        {
            return a.GetAccount();
        }

        
    }
}
