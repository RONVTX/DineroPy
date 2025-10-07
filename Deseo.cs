using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionGastos
{
    public class Deseo
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public bool Comprado { get; set; }

        public Deseo(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
            Comprado = false;
        }

        public override string ToString()
        {
            string estado = Comprado ? "[COMPRADO]" : "[PENDIENTE]";
            return $"{estado} {Nombre} - {Precio}€";
        }
    }

}
