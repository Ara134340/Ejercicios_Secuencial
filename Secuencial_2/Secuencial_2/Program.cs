internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese tercer número: ");
        int num3 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese cuarto número: ");
        int num4 = int.Parse(Console.ReadLine());

        int suma = num1 + num2;
        int producto = num3 * num4;

        Console.WriteLine($"Suma de los dos primeros: {suma}");
        Console.WriteLine($"Producto del tercero y cuarto: {producto}");
    }
}