namespace spaceTarea
{
    public class Tarea
    {
        static private int id = 0;
        public int TareaID {get; set;}
        public string Descripcion {get; set;} = string.Empty;
        public int Duracion {get; set;} //entre 10 y 100;
    
        public Tarea(string descripcion, int duracion)
        {
            TareaID = ++id;
            Descripcion = descripcion;
            Duracion = duracion;
        }

        public void mostrarTarea()
        {
            Console.WriteLine($"TareaId: {TareaID}, Descripcion de tarea: {Descripcion}, Duracion de tarea: {Duracion}");
        }

        public bool Buscar(string? n)
        {
            if (string.Equals(Descripcion, n)) return true;
            else return false;
        }
    }

}