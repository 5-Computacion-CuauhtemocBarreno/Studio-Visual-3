internal class Program
{
    private static void Main(string[] args)
    {
        double suma = 0;

        for (double i = 1; i <= 22; i += 2)
        {
            Console.WriteLine(i);
            suma = suma + 1;
        }
    }
}