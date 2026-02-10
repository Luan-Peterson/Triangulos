using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ex_polimorfismo
{
    public class TrianguloX
    {
        public double A{ get; set; }
         public double B{ get; set; }
          public double C{ get; set; }

        public double Area()
        {
           double P = (A+B+C)/2;
            return Math.Sqrt(P*(P-A)*(P-B)*(P-C));
        }

    }
}


