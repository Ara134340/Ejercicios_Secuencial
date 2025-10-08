internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese primer valor: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese segundo valor: ");
        double num2 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese tercer valor: ");
        double num3 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese cuarto valor: ");
        double num4 = double.Parse(Console.ReadLine());

        double suma = num1 + num2 + num3 + num4;
        double promedio = suma / 4;

        Console.WriteLine($"Suma: {suma}");
        Console.WriteLine($"Promedio: {promedio}");
    }
}