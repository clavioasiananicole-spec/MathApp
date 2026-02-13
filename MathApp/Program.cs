namespace MathApp
{
    class MathProgram
    {
        static void Main(string[] args)
        {
            double number = 16.75;
            double angleInRadians = Math.PI / 4; // 45 degrees

            double squareRoot = Math.Sqrt(number);
            double roundedValue = Math.Round(number);
            double absoluteValue = Math.Abs(-25);
            double powerValue = Math.Pow(2, 5);
            double sineValue = Math.Sin(angleInRadians);

            Console.WriteLine("Math Class Demonstration\n");

            Console.WriteLine($"Original number: {number}");
            Console.WriteLine($"Square root: {squareRoot}");
            Console.WriteLine($"Rounded value: {roundedValue}");
            Console.WriteLine($"Absolute value of -25: {absoluteValue}");
            Console.WriteLine($"2 raised to the power of 5: {powerValue}");
            Console.WriteLine($"Sine of 45 degrees: {sineValue}");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}