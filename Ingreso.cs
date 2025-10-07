using GestionGastos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionGastos
{
    public class Ingreso : Dinero
    {
        public Ingreso(string concepto, double cantidad) : base(concepto, cantidad)
        {
        }

        public override string ToString()
        {
            return $"Ingreso - Concepto: {Concepto}, Cantidad: {Cantidad}€";
        }
    }
}
