using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_9
{
    internal class o_FlatDiscount : Discount
    {

        public decimal Fixed_amount {  get; set; }
        public o_FlatDiscount(int x) { Fixed_amount = x; Name = "o_FlatDiscount"; }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return Fixed_amount*Math.Min(quantity,1);
        }
    }
}
