internal class Program
{
    private static void Main(string[] args)
    {
        int n = 300, divisor, divisoresEncontrados;
        int cantidadPrimos = 0, sumaPares = 0;

        do
        {
            if (n % 2 == 0)
            {
                sumaPares = sumaPares + n;
            }
            divisoresEncontrados = 0;
            divisor = 1;

            do
            {
                if (n % divisor == 0)
                {
                    divisoresEncontrados = divisoresEncontrados + 1;
                }
                divisor = divisor + 1;
            } while (!(divisor > n));

            if (divisoresEncontrados == 2)
            {
                cantidadPrimos = cantidadPrimos + 1;
            }
            n = n - 1;

        } while (!(n < 1));

        Console.WriteLine("Resultados del 300 al 1:");
        Console.WriteLine("Total de números primos encontrados: " + cantidadPrimos);
        Console.WriteLine("Suma total de los números pares: " + sumaPares);
    }
}