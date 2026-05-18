internal class Program
{
    private static void Main(string[] args)
    {
        int limite, i;

        Console.WriteLine("Ingresa el número límite (mayor a 2):");
        limite = Convert.ToInt32(Console.ReadLine());

        if (limite < 2)
        {
            Console.WriteLine("El número debe ser mayor o igual a 2.");
        }
        else
        {
            i = 2;
            Console.WriteLine("Números pares entre 2 y " + limite + ":");

            do
            {
                Console.WriteLine(i);
                i = i + 2;
            } while (!(i > limite));
        }
    }
}