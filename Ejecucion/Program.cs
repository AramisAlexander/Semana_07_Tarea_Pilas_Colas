using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MiBibliotecaColaBanco;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cola colaBanco1 = new Cola();
            Cola colaBanco2 = new Cola();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Cola 1");
            colaBanco1.Encolar(new Cliente("juan", 25));
            colaBanco1.Encolar(new Cliente("alex", 10));
            colaBanco1.Encolar(new Cliente("mario", 35));
            colaBanco1.Encolar(new Cliente("juana", 100));
            colaBanco1.Encolar(new Cliente("pedro", 25));

            float total1 = colaBanco1.MostrarClientesTiempos();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Cola 2");
            colaBanco2.Encolar(new Cliente("Maria", 18));
            colaBanco2.Encolar(new Cliente("Isabel", 8));
            colaBanco2.Encolar(new Cliente("Grabiel", 45));
            colaBanco2.Encolar(new Cliente("Andy", 60));
            colaBanco2.Encolar(new Cliente("Patricia", 60));

            float total2 = colaBanco2.MostrarClientesTiempos();
            Console.ForegroundColor = ConsoleColor.Green;


            if (total1 > total2)
            {
                Console.WriteLine("La cola con mas tiempo es la: 1");
                Console.WriteLine("La cola con menor tiempo es la: 2");
            }
            else
            {
                Console.WriteLine("La cola con mas tiempo es la: 2");
                Console.WriteLine("La cola con menor tiempo es la: 1");
            }
            Console.ForegroundColor = ConsoleColor.White;


        }
       
    }
}
