using spaceTarea;
Random rnd = new Random();
int N = rnd.Next(1,11);
List<Tarea> tareasPendientes = new List<Tarea>();
List<Tarea> tareasRealizadas = new List<Tarea>();
string[] descripciones = ["cosa 1", "cosa 2, cosa 3"];
for (int i = 0; i < N; i++)
{
    tareasPendientes.Add(new Tarea(descripciones[0], rnd.Next(10,101)));
}



int opcion = 0;

do
{
    Console.WriteLine("Ingrese la opcion a realizar\n0-Salir\n1-Mover tarea pendiente\n2-Listar todas las tareas\n3-Buscar tarea por descripcion");
    if (!int.TryParse(Console.ReadLine(), out opcion) && opcion>3 && opcion<1)
    {
        Console.WriteLine("Valor ingresado no valido");
        continue;
    }
    if (opcion == 0) break;
    if (opcion == 1)
    {
        Console.WriteLine("Tareas pendientes: ");
        foreach (var tar in tareasPendientes)
        {
            tar.mostrarTarea();
        }
        Console.WriteLine("Ingrese la Id de la tarea a realizar: ");
        int completada;
        if (int.TryParse(Console.ReadLine(), out completada))
        {
            var tareaCompletada = tareasPendientes.Find(p => p.TareaID == completada);
            if (tareaCompletada != null)
            {
                tareasRealizadas.Add(tareaCompletada);
                tareasPendientes.Remove(tareaCompletada);
            }
            else
            {
                Console.WriteLine("Tarea no encontrada");
            }
        }        
    }
    if (opcion == 2)
    {
        Console.WriteLine("Tareas pendientes: ");
        foreach (var tar in tareasPendientes)
        {
            tar.mostrarTarea();
        }
        Console.WriteLine("Tareas Realizadas: ");
        foreach (var tar in tareasRealizadas)
        {
            tar.mostrarTarea();
        }
    }
    if (opcion == 3)
    {
        string? buscador;
        bool encontrado = false;
        Console.WriteLine("Ingrese la descripcion a buscar: ");
        buscador = Console.ReadLine();
        foreach (var tar in tareasPendientes)
        {
            if (tar.Buscar(buscador))
            {
                tar.mostrarTarea();
                encontrado = true;
                break;
            }
        }
        if (!encontrado) Console.WriteLine("Tarea no encontrada");
    }
} while (opcion != 0);





