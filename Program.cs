using System;

namespace TaskFlow
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- SISTEMA TASKFLOW ---");
            Console.WriteLine("1. Crear Tarea");
            Console.WriteLine("2. Salir");
            Console.Write("Seleccione una opción: ");
            
            string opcion = Console.ReadLine();
            
            if (opcion == "1")
            {
                Console.Write("Ingrese el nombre de la nueva tarea: ");
                string nombreTarea = Console.ReadLine();
                
                // Paso 3: Simular guardado y confirmación final
                Console.WriteLine("Guardando tarea en el sistema...");
                System.Threading.Thread.Sleep(1000); // Simulamos un proceso
                Console.WriteLine("¡Éxito! La tarea '" + nombreTarea + "' ha sido creada correctamente.");
            }
            else
            {
                Console.WriteLine("Saliendo del programa...");
            }
        }
    }
}