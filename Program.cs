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
                Console.WriteLine("Funcionalidad: Crear Tarea (En desarrollo...)");
            }
        }
    }
}