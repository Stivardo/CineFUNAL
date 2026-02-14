using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineFUNAL
{
    class Funciones
    {
        public double Operacion1(double b, double c, double t, int cat)
        {
            double to = (b * t * cat) + (c * t * cat);
            return to;
        }
        public double Operacion2(double tol, double pp)
        {
            double toto = tol + pp;
            return toto;
        }
    }
}
