using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите x1: "); double x1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите y1: "); double y1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите x2: "); double x2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите y2: "); double y2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите x3: "); double x3 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите y3: "); double y3 = Convert.ToDouble(Console.ReadLine());

        double area = (x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1);

        if (area == 0)
            Console.WriteLine("Точки лежат на одной прямой.");
        else
            Console.WriteLine("Точки НЕ лежат на одной прямой.");
    }
}