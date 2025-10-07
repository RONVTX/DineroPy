using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace GestionGastos
{

    class Program
    {
        static void MostrarMenu()
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("MENÚ DE GESTIÓN DE GASTOS Y AHORROS");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("1.  Añadir ingreso");
            Console.WriteLine("2.  Añadir gasto fijo");
            Console.WriteLine("3.  Añadir gasto variable");
            Console.WriteLine("4.  Ver todos los ingresos");
            Console.WriteLine("5.  Ver todos los gastos");
            Console.WriteLine("6.  Ver gastos fijos");
            Console.WriteLine("7.  Ver gastos variables");
            Console.WriteLine("8.  Ver resumen de gastos");
            Console.WriteLine("9.  Ahorrar dinero");
            Console.WriteLine("10. Retirar ahorros");
            Console.WriteLine("11. Añadir deseo");
            Console.WriteLine("12. Ver lista de deseos");
            Console.WriteLine("13. Comprar deseo");
            Console.WriteLine("14. Calcular objetivo de ahorro");
            Console.WriteLine("15. Ver saldo y estado");
            Console.WriteLine("16. Salir");
            Console.WriteLine(new string('=', 50));
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== BIENVENIDO AL SISTEMA DE GESTIÓN DE GASTOS Y AHORROS ===\n");

            // Creación del usuario
            Console.WriteLine("Por favor, introduce tus datos:\n");
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Usuario usuario = new Usuario(nombre, edad);

            // Solicitar DNI hasta que sea correcto
            bool dniValido = false;
            while (!dniValido)
            {
                Console.Write("DNI: ");
                string dni = Console.ReadLine().ToUpper();
                if (usuario.SetDni(dni))
                {
                    dniValido = true;
                    Console.WriteLine("DNI válido\n");
                }
                else
                {
                    Console.WriteLine("DNI no válido. Formato: 8 dígitos + letra (opcional guion). Ej: 12345678A o 12345678-A\n");
                }
            }

         
            Cuenta cuenta = new Cuenta(usuario);
            Console.WriteLine($"\nCuenta creada correctamente para {nombre}");

          
            while (true)
            {
                MostrarMenu();
                Console.Write("\nSelecciona una opción: ");
                string opcion = Console.ReadLine();

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            Console.Write("Concepto del ingreso: ");
                            string conceptoIngreso = Console.ReadLine();
                            Console.Write("Cantidad: ");
                            double cantidadIngreso = double.Parse(Console.ReadLine());
                            Ingreso ingreso = new Ingreso(conceptoIngreso, cantidadIngreso);
                            double saldoIngreso = cuenta.AñadirIngreso(ingreso);
                            Console.WriteLine($"\n✓ Ingreso añadido correctamente. Saldo actual: {saldoIngreso}€");
                            break;

                        case "2":
                            Console.Write("Concepto del gasto fijo: ");
                            string conceptoGastoFijo = Console.ReadLine();
                            Console.Write("Cantidad: ");
                            double cantidadGastoFijo = double.Parse(Console.ReadLine());
                            GastoFijo gastoFijo = new GastoFijo(conceptoGastoFijo, cantidadGastoFijo);
                            double saldoGastoFijo = cuenta.AñadirGasto(gastoFijo);
                            Console.WriteLine($"\n✓ Gasto fijo añadido correctamente. Saldo actual: {saldoGastoFijo}€");
                            break;

                        case "3":
                            Console.Write("Concepto del gasto variable: ");
                            string conceptoGastoVariable = Console.ReadLine();
                            Console.Write("Cantidad: ");
                            double cantidadGastoVariable = double.Parse(Console.ReadLine());
                            GastoVariable gastoVariable = new GastoVariable(conceptoGastoVariable, cantidadGastoVariable);
                            double saldoGastoVariable = cuenta.AñadirGasto(gastoVariable);
                            Console.WriteLine($"\n✓ Gasto variable añadido correctamente. Saldo actual: {saldoGastoVariable}€");
                            break;

                        case "4":
                            cuenta.VerIngresos();
                            break;

                        case "5":
                            cuenta.VerGastos();
                            break;

                        case "6":
                            cuenta.VerGastosFijos();
                            break;

                        case "7":
                            cuenta.VerGastosVariables();
                            break;

                        case "8":
                            cuenta.VerResumenGastos();
                            break;

                        case "9":
                            Console.Write("Cantidad a ahorrar: ");
                            double cantidadAhorrar = double.Parse(Console.ReadLine());
                            double ahorrosActuales = cuenta.Ahorrar(cantidadAhorrar);
                            Console.WriteLine($"\n✓ Has ahorrado {cantidadAhorrar}€. Ahorros totales: {ahorrosActuales}€");
                            break;

                        case "10":
                            Console.Write("Cantidad a retirar de ahorros: ");
                            double cantidadRetirar = double.Parse(Console.ReadLine());
                            double ahorrosDespues = cuenta.RetirarAhorros(cantidadRetirar);
                            Console.WriteLine($"\n✓ Has retirado {cantidadRetirar}€ de tus ahorros. Ahorros restantes: {ahorrosDespues}€");
                            break;

                        case "11":
                            Console.Write("Nombre del producto deseado: ");
                            string nombreDeseo = Console.ReadLine();
                            Console.Write("Precio: ");
                            double precioDeseo = double.Parse(Console.ReadLine());
                            Deseo deseo = new Deseo(nombreDeseo, precioDeseo);
                            cuenta.AñadirDeseo(deseo);
                            Console.WriteLine("\n✓ Deseo añadido a tu lista");
                            break;

                        case "12":
                            cuenta.VerDeseos();
                            break;

                        case "13":
                            cuenta.VerDeseos();
                            Console.Write("\nNúmero del deseo a comprar: ");
                            int indiceDeseo = int.Parse(Console.ReadLine());
                            cuenta.ComprarDeseo(indiceDeseo);
                            Console.WriteLine($"Ahorros restantes: {cuenta.Ahorros}€");
                            break;

                        case "14":
                            Console.Write("Objetivo de ahorro (€): ");
                            double objetivo = double.Parse(Console.ReadLine());
                            cuenta.CalcularObjetivoAhorro(objetivo);
                            break;

                        case "15":
                            Console.WriteLine($"\n{cuenta}");
                            break;

                        case "16":
                            Console.WriteLine("\n¡Gracias por usar la aplicación de gestión de gastos y ahorros!");
                            Console.WriteLine("¡Sigue ahorrando y cumpliendo tus metas financieras!");
                            return;

                        default:
                            Console.WriteLine("\n✗ Opción no válida. Por favor, selecciona una opción del 1 al 16");
                            break;
                    }
                }
                catch (GastoException e)
                {
                    Console.WriteLine($"\n✗ Error: {e.Message}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\n✗ Error inesperado: {e.Message}");
                }
            }
        }
    }
}