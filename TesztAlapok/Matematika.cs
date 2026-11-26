using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesztAlapok
{
    public class Matematika
    {
        public int Dupla(int x)
        {
            if (x >= int.MaxValue / 2 || x <= int.MinValue)
            {
                throw new OverflowException("Túl nagy számérték");
            }

            return 2 * x;
        }

        public double Szamolas(double x)
        {
            return Math.Sqrt(x * 3);
        }

    }
}
