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
                // Paso 2: Implementar la captura del nombre
                Console.Write("Ingrese el nombre de la nueva tarea: ");
                string nombreTarea = Console.ReadLine();
                Console.WriteLine("Tarea '" + nombreTarea + "' capturada con éxito.");
            }
        }
    }
}