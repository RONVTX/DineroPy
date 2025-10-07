using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionGastos
{

    public abstract class Dinero
    {
        public string Concepto { get; set; }
        public double Cantidad { get; set; }

        public Dinero(string concepto, double cantidad)
        {
            Concepto = concepto;
            Cantidad = cantidad;
        }

        public abstract override string ToString();
    }
}