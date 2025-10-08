internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese el lado del cuadrado: ");
        double lado = double.Parse(Console.ReadLine());

        double perimetro = lado * 4;

        Console.WriteLine($"El perímetro del cuadrado es: {perimetro}");
    }
}