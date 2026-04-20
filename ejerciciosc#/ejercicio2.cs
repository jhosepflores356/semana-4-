using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("1. Saludar\n2. Despedir");
        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                Console.WriteLine("Hola!");
                break;
            case 2:
                Console.WriteLine("Adiós!");
                break;
            default:
                Console.WriteLine("Opción inválida");
                break;
        }
    }
}