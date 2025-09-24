using System;

class Program
{
    static void Main()
    {
        Console.Write("Nota 1: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.Write("Nota 2: ");
        double n2 = double.Parse(Console.ReadLine());

        Console.Write("Nota 3: ");
        double n3 = double.Parse(Console.ReadLine());

        Console.Write("Nota 4: ");
        double n4 = double.Parse(Console.ReadLine());

        double promedioAntes = Promedio(n1, n2, n3, n4);

        AjustarNota(ref n1);
        AjustarNota(ref n2);
        AjustarNota(ref n3);
        AjustarNota(ref n4);

        double promedioDespues = Promedio(n1, n2, n3, n4);

        Console.WriteLine();
        Console.WriteLine("Promedio antes del ajuste: " + promedioAntes);
        Console.WriteLine("Promedio después del ajuste: " + promedioDespues);
    }

    static void AjustarNota(ref double nota)
    {
        if (nota < 10)
            nota = nota + 1;
    }

    static double Promedio(double a, double b, double c, double d)
    {
        return (a + b + c + d) / 4;
    }
}


