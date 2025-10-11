namespace MiBibliotecaColaBanco
{
    public class Cliente
    {
        public string nombre;
        public float timpoAtencion;

        public Cliente()
        {


        }

        public Cliente(string nombre, float timpoAtencion)
        {
            this.nombre = nombre;
            this.timpoAtencion = timpoAtencion;
        }
        public override string ToString()
        {
            return $"Nombre: {nombre} Tiempo de atencion:";
        }
    }
}