using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ex_polimorfismo
{
    public class Animal
    {
        public string Nome { get; set; }
          public double Peso { get; set; }

          public virtual void Rugido()
        {
            Console.WriteLine("Arghhh");
        }
    }
}