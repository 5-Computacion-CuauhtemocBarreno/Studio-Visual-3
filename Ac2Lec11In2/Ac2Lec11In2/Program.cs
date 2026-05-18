internal class Program
{
    private static void Main(string[] args)
    {
        int i = 1;

        Console.WriteLine("Números impares del 1 al 100:");

        do
        {
            Console.WriteLine(i);
            i = i + 2;
        } while (!(i > 100));
    }
}