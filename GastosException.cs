using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionGastos
{
    public class GastoException : Exception
    {
        public GastoException(string mensaje) : base(mensaje)
        {
        }
    }
}
