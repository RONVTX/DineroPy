using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GestionGastos
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Dni { get; private set; }

        public Usuario(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
            Dni = "";
        }

        public bool SetDni(string dni)
        {
            string patron = @"^[0-9]{8}-?[A-Z]$";
            if (Regex.IsMatch(dni, patron))
            {
                Dni = dni;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"Usuario: {Nombre}, Edad: {Edad}, DNI: {Dni}";
        }
    }
}