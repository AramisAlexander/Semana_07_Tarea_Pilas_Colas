using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiBiblioteca;

namespace Ejecucion
{
    internal class Program
    {
        static Cola cola = new Cola();
        static Pila pila = new Pila();

        static ListaSimple salidaCola = new ListaSimple();
        static ListaSimple salidaPila = new ListaSimple();

        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa la palabra para verificar si es palindroma: ");
            string palabra = Console.ReadLine();

            foreach (char c in palabra)
            {
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    cola.Encolar(c);
                    pila.Apilar(c);
                }
            }
            if (VerificarResultado())
            {
                Console.WriteLine("La palabra es palindroma.");
            }
            else
            {
                Console.WriteLine("La palabra no es palindroma. ");
            }


        }

        static bool VerificarResultado()
        {
            while (cola.frente != null)
            {
                char salidaPila = pila.Desapilar();
                char salidaCola = cola.Desencolar();
                if (salidaPila != salidaCola)
                {
                    return false;
                }
                
            }
            return true;
        }
    }
}
