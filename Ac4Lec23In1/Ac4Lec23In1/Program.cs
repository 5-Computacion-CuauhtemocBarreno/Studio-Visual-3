internal class Program
{
    private static void Main(string[] args)
    {
        int numero, i, resultado;

        Console.WriteLine("Ingresa el número de la tabla que deseas:");
        numero = Convert.ToInt32(Console.ReadLine());

        i = 1;

        Console.WriteLine("Tabla del " + numero + ":");

        do
        {
            resultado = numero * i;
            Console.WriteLine(numero + " X " + i + " = " + resultado);
            i = i + 1;
        } while (!(i > 10));
    }
}