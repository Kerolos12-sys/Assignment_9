using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_9
{
    internal class PercentageDiscount : Discount
    {
        public decimal Percentage { get; set; }

 
        public PercentageDiscount(decimal percentage)
        {
            Percentage = percentage;
            Name = "Percentage Discount";
        }

  
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (Percentage / 100);
        }



    }
}
