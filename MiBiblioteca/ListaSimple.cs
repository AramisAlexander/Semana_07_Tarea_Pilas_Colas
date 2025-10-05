using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiBiblioteca
{
    public class ListaSimple
    {
        public Nodo primero = null;
        public void InsertarDatos(char c)
        {
            Nodo nuevoDato = new Nodo();
            nuevoDato.dato = c;

            if (primero == null)
            {
                primero = nuevoDato;
            }
            else
            {
                Nodo temp = primero;

                while (temp.siguiente != null)
                {
                    temp = temp.siguiente;
                }
                temp.siguiente = nuevoDato;
            }
        }

      
    }
   
}
