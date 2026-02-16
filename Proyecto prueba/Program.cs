using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_prueba
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ciclo for que imprime los números del 0 al 9
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }

            // Ejemplo de ciclo while que imprime los números del 0 al 9
            int j = 0;
            while (j < 10)
            {
                Console.WriteLine(j);
                j++;
            }

            // Evita que la consola se cierre inmediatamente
            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
