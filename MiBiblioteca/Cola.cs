using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MiBiblioteca
{
    public class Cola
    {
        public Nodo frente = null;
        public Nodo final = null;

        public void Encolar(char c)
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

        public char Desencolar()
        {
            if (frente != null)
            {
                char dato = frente.dato;
                frente = frente.siguiente;

                return dato;
            }
            return ' ';
        }
        

    }


}
