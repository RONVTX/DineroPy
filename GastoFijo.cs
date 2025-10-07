using GestionGastos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionGastos
{
    public class GastoFijo : Gasto
    {
        public GastoFijo(string concepto, double cantidad) : base(concepto, cantidad)
        {
        }

        public override string ToString()
        {
            return $"Gasto Fijo - Concepto: {Concepto}, Cantidad: {Cantidad}€";
        }
    }

}
