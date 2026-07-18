namespace UniversalCalculator;

class Program
{
    static void Main()
    {
        Console.Write("Введите число:");
        double result = double.Parse(Console.ReadLine()!);
        while(true)
        {
            Console.WriteLine("Введите оператор (+, -, *, /) или q для выхода: ");
            string operation = Console.ReadLine()!;
            if (operation == "q")
            {
                break;
            }
            Console.Write("Введите число:");
            double number = double.Parse(Console.ReadLine()!);

            if (operation == "+")
            {
                Console.WriteLine($"Результат сложения: {result += number}");
            }
            else if (operation == "-")
            {
                Console.WriteLine($"Результат вычитания: {result -= number}");
            }
            else if (operation == "*")
            {
                Console.WriteLine($"Результат умножения: {result *= number}");
            }
            else if (operation == "/")
            {
                Console.WriteLine($"Результат деления: {result /= number}");
            }
            else
            {
                Console.WriteLine("Invalid operation");
                continue;
            }



        }

    }
}