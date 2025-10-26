namespace Labb_1___Introduktion_till_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapa två cirkelobjekt med olika radier
        Circle circle1 = new Circle(5);
        Circle circle2 = new Circle(6);

        // Beräkna och skriv ut arean för båda cirklarna
        Console.WriteLine("Area för cirkel med radie 5: " + circle1.GetArea());
        Console.WriteLine("Area för cirkel med radie 6: " + circle2.GetArea());

        // Håll konsolen öppen
        Console.ReadLine();
        }
    }
}
