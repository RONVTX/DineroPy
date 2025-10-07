using GestionGastos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionGastos
{
    public abstract class Gasto : Dinero
    {
        public Gasto(string concepto, double cantidad) : base(concepto, cantidad)
        {
        }
    }
}
