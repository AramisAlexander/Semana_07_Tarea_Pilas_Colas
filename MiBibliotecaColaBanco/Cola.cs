using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MiBibliotecaColaBanco
{
    public class Cola
    {
        public Nodo frente = null;
        public Nodo final = null;

        public void Encolar(Cliente c)
        {
            Nodo nuevoDato = new Nodo();
            nuevoDato.dato = c;

            if (frente == null)
            {
                frente = nuevoDato;
                final = nuevoDato;
            }
            else
            {
                final.siguiente = nuevoDato;
                final = nuevoDato;
            }
        }
        public Cliente Desencolar()
        {
            if (frente != null)
            {
                Cliente dato = frente.dato;
                frente = frente.siguiente;
                return dato;
            }
            return null;
        }
        public float TiempoTotal()
        {
            Nodo temp = frente;
            float suma = 0;

            while (temp != null)
            {
                suma += temp.dato.timpoAtencion;
                temp = temp.siguiente;
            }
            return suma;
        }
        public float MenosTiempo()
        {
            Nodo temp = frente;
            float min = temp.dato.timpoAtencion;

            while (temp != null)
            {
                if (temp.dato.timpoAtencion < min)
                {
                    min = temp.dato.timpoAtencion;
                }
                temp= temp.siguiente;
            }
            return min;
        }
        public float MasTiempo()
        {
            Nodo temp = frente;
            float max = temp.dato.timpoAtencion;

            while (temp != null)
            {
                if (temp.dato.timpoAtencion > max)
                {
                    max = temp.dato.timpoAtencion;
                }
                temp= temp.siguiente;
            }
            return max;
        }
        public float MostrarClientesTiempos()
        {
            float total = TiempoTotal();
            float min = MenosTiempo();
            float max = MasTiempo();

            Nodo temp = frente;
            Console.WriteLine("=============== CLIENTES ATENDIDOS ================");
            while (frente != null)
            {
                Cliente actual = Desencolar();
                Console.WriteLine($"Atendido a: {actual.nombre} tiempo de atencion es: {actual.timpoAtencion}");
                Console.WriteLine("===================================================");
                temp = temp.siguiente;

            }
            

            Console.WriteLine("===================================================");
            Console.WriteLine($"El tiempo total de atencion de la cola es: {total}");
            Console.WriteLine($"El tiempo minimo de atencion es: {min} minutos.");
            Console.WriteLine($"El tiempo maximo de atencion es: {max} minutos.");
            Console.WriteLine("===================================================");

            return total;

        }
    }
}
