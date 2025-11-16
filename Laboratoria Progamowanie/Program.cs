class Program
{
    static void Main()
    {
        Console.WriteLine("Zadanie 1: obliczanie delty i pierwiastków trójmianu ax^2 + bx + c");
        Console.Write("Podaj a (nie 0): ");
        double a = double.Parse(Console.ReadLine());
        if (a == 0)
        {
            Console.WriteLine("a nie może być 0. Program kończy działanie.");
            return;
        }
        Console.Write("Podaj b: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Podaj c: ");
        double c = double.Parse(Console.ReadLine());

        double delta = b * b - 4 * a * c;
        Console.WriteLine("Delta = " + delta);

        if (delta > 0)
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            Console.WriteLine("Dwa pierwiastki: x1 = " + x1 + ", x2 = " + x2);
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine("Jeden pierwiastek podwójny: x = " + x);
        }
        else
        {
            Console.WriteLine("Brak pierwiastków rzeczywistych.");
        }
    }
}
