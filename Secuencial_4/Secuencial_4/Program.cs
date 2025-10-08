internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese el precio del artículo: ");
        double precio = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la cantidad que lleva el cliente: ");
        int cantidad = int.Parse(Console.ReadLine());

        double total = precio * cantidad;

        Console.WriteLine($"El cliente debe abonar: ${total}");
    }
}