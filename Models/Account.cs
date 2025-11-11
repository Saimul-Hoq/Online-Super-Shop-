using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineSuperShop.Models
{
    public class Account
    {
        private int totalSell;
        private int totalBuy;

        public Account()
        {
        }

        public Account(int totalSell, int totalBuy)
        {
            TotalSell = totalSell;
            TotalBuy = totalBuy;
            
        }

        public int TotalSell { get => totalSell; set => totalSell = value; }
        public int TotalBuy { get => totalBuy; set => totalBuy = value; }
    }
}
