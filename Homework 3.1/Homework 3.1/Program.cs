namespace CsharpLight
{
    internal class Programm
    {
        static void Main(string[] args)
        {
            float num1;
            float num2;
            Console.WriteLine("Calculator");
            Console.Write("Enter first number: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter operation(+,-,/,*): ");
            switch (Console.ReadLine())
            {
            case "+":
                    Console.WriteLine($"Result: {num1 + num2}");
                break;
            case "-":
                    Console.WriteLine($"Result: {num1 - num2}");
                    break;
            case "*":
                    Console.WriteLine($"Result: {num1 * num2}");
                    break;
            case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error");
                        break;
                    }
                    if (num1 == 0)
                    {
                        Console.WriteLine("Error");
                        break;
                    }
                    Console.WriteLine($"Result: {num1 / num2}");
                    break;
            default:
                                        Console.WriteLine("Invalid operation");
                    break;


            } 

        }

    }
}