using System;

class Program
{
    static void Main()
    {
        decimal saldo = 0m; 
        int opcion;

        do
        {
            Console.WriteLine("\n=== BANCO ===");
            Console.WriteLine("1) Depositar");
            Console.WriteLine("2) Retirar");
            Console.WriteLine("3) Mostrar saldo");
            Console.WriteLine("4) Salir");
            Console.Write("Elige una opción: ");

            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Console.Write("Monto a depositar: ");
                decimal monto = decimal.Parse(Console.ReadLine());
                Depositar(ref saldo, monto);
            }
            else if (opcion == 2)
            {
                Console.Write("Monto a retirar: ");
                decimal monto = decimal.Parse(Console.ReadLine());
                Retirar(ref saldo, monto); 
            }
            else if (opcion == 3)
            {
                MostrarSaldo(saldo); 
            }
            else if (opcion != 4)
            {
                Console.WriteLine("Opción no válida.");
            }

        } while (opcion != 4);

        Console.WriteLine("¡Gracias por usar el banco!");
    }

    static void Depositar(ref decimal saldo, decimal monto)
    {
        if (monto <= 0)
        {
            Console.WriteLine("El monto debe ser mayor que 0.");
            return;
        }
        saldo = saldo + monto;
        Console.WriteLine("Depósito realizado. Nuevo saldo: " + saldo);
    }

    static void Retirar(ref decimal saldo, decimal monto)
    {
        if (monto <= 0)
        {
            Console.WriteLine("El monto debe ser mayor que 0.");
            return;
        }
        if (monto > saldo)
        {
            Console.WriteLine("Fondos insuficientes. Retiro cancelado.");
            return;
        }
        saldo = saldo - monto;
        Console.WriteLine("Retiro realizado. Nuevo saldo: " + saldo);
    }

    static void MostrarSaldo(decimal saldoActual)
    {
        Console.WriteLine("Saldo actual: " + saldoActual);
    }
}

