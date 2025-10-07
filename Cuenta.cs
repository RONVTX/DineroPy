using GestionGastos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionGastos
{
    public class Cuenta
    {
        public Usuario Usuario { get; set; }
        public double Saldo { get; private set; }
        public double Ahorros { get; private set; }
        public List<Ingreso> ListaIngresos { get; private set; }
        public List<Gasto> ListaGastos { get; private set; }
        public List<Deseo> ListaDeseos { get; private set; }

        public Cuenta(Usuario usuario)
        {
            Usuario = usuario;
            Saldo = 0.0;
            Ahorros = 0.0;
            ListaIngresos = new List<Ingreso>();
            ListaGastos = new List<Gasto>();
            ListaDeseos = new List<Deseo>();
        }

        public double AñadirIngreso(Ingreso ingreso)
        {
            ListaIngresos.Add(ingreso);
            Saldo += ingreso.Cantidad;
            return Saldo;
        }

        public double AñadirGasto(Gasto gasto)
        {
            if (Saldo < gasto.Cantidad)
            {
                throw new GastoException("Saldo insuficiente para realizar el gasto");
            }

            ListaGastos.Add(gasto);
            Saldo -= gasto.Cantidad;
            return Saldo;
        }

        // Método para ahorrar dinero
        public double Ahorrar(double cantidad)
        {
            if (Saldo < cantidad)
            {
                throw new GastoException("No tienes suficiente saldo para ahorrar esa cantidad");
            }

            Saldo -= cantidad;
            Ahorros += cantidad;
            return Ahorros;
        }

        // Método para retirar de los ahorros
        public double RetirarAhorros(double cantidad)
        {
            if (Ahorros < cantidad)
            {
                throw new GastoException("No tienes suficientes ahorros");
            }

            Ahorros -= cantidad;
            Saldo += cantidad;
            return Ahorros;
        }

        // Método para añadir un deseo
        public void AñadirDeseo(Deseo deseo)
        {
            ListaDeseos.Add(deseo);
        }

        // Método para comprar un deseo con los ahorros
        public void ComprarDeseo(int indice)
        {
            if (indice < 0 || indice >= ListaDeseos.Count)
            {
                throw new ArgumentException("Índice de deseo no válido");
            }

            Deseo deseo = ListaDeseos[indice];

            if (deseo.Comprado)
            {
                throw new GastoException("Este deseo ya ha sido comprado");
            }

            if (Ahorros < deseo.Precio)
            {
                throw new GastoException($"No tienes suficientes ahorros. Te faltan {deseo.Precio - Ahorros}€");
            }

            Ahorros -= deseo.Precio;
            deseo.Comprado = true;
            Console.WriteLine($"\n¡Felicidades! Has comprado: {deseo.Nombre}");
        }

       
        public double PorcentajeAhorro()
        {
            double ingresosTotal = ListaIngresos.Sum(i => i.Cantidad);
            if (ingresosTotal == 0) return 0;
            return (Ahorros / ingresosTotal) * 100;
        }

        
        public void VerResumenGastos()
        {
            double gastosFijos = ListaGastos.OfType<GastoFijo>().Sum(g => g.Cantidad);
            double gastosVariables = ListaGastos.OfType<GastoVariable>().Sum(g => g.Cantidad);
            double totalGastos = gastosFijos + gastosVariables;

            Console.WriteLine("\n=== RESUMEN DE GASTOS ===");
            Console.WriteLine($"Gastos Fijos: {gastosFijos}€");
            Console.WriteLine($"Gastos Variables: {gastosVariables}€");
            Console.WriteLine($"Total Gastos: {totalGastos}€");

            if (totalGastos > 0)
            {
                Console.WriteLine($"\nPorcentaje Gastos Fijos: {(gastosFijos / totalGastos * 100):F2}%");
                Console.WriteLine($"Porcentaje Gastos Variables: {(gastosVariables / totalGastos * 100):F2}%");
            }
        }

        
        public void CalcularObjetivoAhorro(double objetivo)
        {
            if (Ahorros >= objetivo)
            {
                Console.WriteLine($"\n¡Ya has alcanzado tu objetivo de {objetivo}€!");
            }
            else
            {
                double falta = objetivo - Ahorros;
                Console.WriteLine($"\nTe faltan {falta}€ para alcanzar tu objetivo de {objetivo}€");
                Console.WriteLine($"Progreso: {(Ahorros / objetivo * 100):F2}%");
            }
        }

        public void VerIngresos()
        {
            if (ListaIngresos.Count == 0)
            {
                Console.WriteLine("No hay ingresos registrados");
            }
            else
            {
                Console.WriteLine("\n=== LISTA DE INGRESOS ===");
                foreach (var ingreso in ListaIngresos)
                {
                    Console.WriteLine(ingreso);
                }
                Console.WriteLine($"Total ingresos: {ListaIngresos.Sum(i => i.Cantidad)}€");
            }
        }

        public void VerGastos()
        {
            if (ListaGastos.Count == 0)
            {
                Console.WriteLine("No hay gastos registrados");
            }
            else
            {
                Console.WriteLine("\n=== LISTA DE GASTOS ===");
                foreach (var gasto in ListaGastos)
                {
                    Console.WriteLine(gasto);
                }
                Console.WriteLine($"Total gastos: {ListaGastos.Sum(g => g.Cantidad)}€");
            }
        }

        public void VerGastosFijos()
        {
            var gastosFijos = ListaGastos.OfType<GastoFijo>().ToList();
            if (gastosFijos.Count == 0)
            {
                Console.WriteLine("No hay gastos fijos registrados");
            }
            else
            {
                Console.WriteLine("\n=== GASTOS FIJOS ===");
                foreach (var gasto in gastosFijos)
                {
                    Console.WriteLine(gasto);
                }
                Console.WriteLine($"Total gastos fijos: {gastosFijos.Sum(g => g.Cantidad)}€");
            }
        }

        public void VerGastosVariables()
        {
            var gastosVariables = ListaGastos.OfType<GastoVariable>().ToList();
            if (gastosVariables.Count == 0)
            {
                Console.WriteLine("No hay gastos variables registrados");
            }
            else
            {
                Console.WriteLine("\n=== GASTOS VARIABLES ===");
                foreach (var gasto in gastosVariables)
                {
                    Console.WriteLine(gasto);
                }
                Console.WriteLine($"Total gastos variables: {gastosVariables.Sum(g => g.Cantidad)}€");
            }
        }

        public void VerDeseos()
        {
            if (ListaDeseos.Count == 0)
            {
                Console.WriteLine("No hay deseos registrados");
            }
            else
            {
                Console.WriteLine("\n=== LISTA DE DESEOS ===");
                for (int i = 0; i < ListaDeseos.Count; i++)
                {
                    Console.WriteLine($"{i}. {ListaDeseos[i]}");
                }

                double totalPendiente = ListaDeseos.Where(d => !d.Comprado).Sum(d => d.Precio);
                Console.WriteLine($"\nTotal pendiente de comprar: {totalPendiente}€");
            }
        }

        public override string ToString()
        {
            return $"{Usuario}\nSaldo actual: {Saldo}€\nAhorros: {Ahorros}€\nPorcentaje de ahorro: {PorcentajeAhorro():F2}%";
        }
    }
}