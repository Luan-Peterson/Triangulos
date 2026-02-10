using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ex_polimorfismo
{
    public class Cachorro : Animal
    {
        public override void Rugido()
        {
            Console.WriteLine("au-au");
        }
    }
}