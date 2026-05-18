internal class Program
{
    private static void Main(string[] args)
    {
        double Pa = 182, G = 1, K, Gm = 1000, kn = 1, r = 999, Sg = 0.0;

        while (Pa < r)
        {
            Console.WriteLine("Agregue una manzana");
            K = Convert.ToDouble(Console.ReadLine());
            Pa = Pa * K;
            Console.WriteLine("Peso total en báscula: " + Pa);
        }
    }
}