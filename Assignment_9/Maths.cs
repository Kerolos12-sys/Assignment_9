using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_9
{
    internal  class Maths
    {

        public  static int add(int x, int y) 
            { return x + y; }
        public  static int subtract(int x, int y) { return x - y; }
        public static  int multiply(int x, int y) {return x * y; }
        public static int divide(int x, int y) {
            if (y != 0) { return x / y; }
            else { return 0; }
          }      
    }  
    
}

