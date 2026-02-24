using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tabla_de_Multiplicar__Bucle_for_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un número (1-15) para generar su tabla de multiplicar: ");
            int numeroBase = int.Parse(Console.ReadLine());

            Console.WriteLine("\n=== Iniciando la tabla del " + numeroBase + " ===");

            for (int i = 1; i <= 15; i++)
            {
                int resultado = numeroBase * i;
                Console.WriteLine(numeroBase + " x " + i + " = " + resultado);
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
