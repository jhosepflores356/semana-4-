using System;

class Program
{
    static void Main()
    {
        Console.Write("Categoria (A/B): ");
        string categoria = Console.ReadLine();

        Console.Write("Años: ");
        int anios = int.Parse(Console.ReadLine());

        double sueldo = 1000;

        if (categoria == "A")
        {
            if (anios >= 5)
                sueldo += 500;
            else
                sueldo += 200;
        }
        else
        {
            if (anios >= 5)
                sueldo += 300;
            else
                sueldo += 100;
        }

        Console.WriteLine("Sueldo final: " + sueldo);
    }
}