internal class Program
{
    private static void Main(string[] args)
    {
        double num = 1;

        for (int i = 2; i <= 20; i += 2)
        {
            Console.WriteLine(num * i);
        }
    }
}