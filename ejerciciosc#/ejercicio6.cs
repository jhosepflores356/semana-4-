using System;

class Program
{
    static void Main()
    {
        Console.Write("Nota: ");
        int nota = int.Parse(Console.ReadLine());

        if (nota < 0 || nota > 20)
            Console.WriteLine("Valor inválido");
        else if (nota < 10)
            Console.WriteLine("Malo");
        else if (nota < 14)
            Console.WriteLine("Regular");
        else if (nota < 15)
            Console.WriteLine("Bueno");
        else
            Console.WriteLine("Excelente");
    }
}