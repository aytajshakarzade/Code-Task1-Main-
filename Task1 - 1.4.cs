namespace Task1___1._4
{
    internal class Program
    {
        static bool ProcessNumber(ref int number, out bool isEven)
        {
            number *= 2;
            if (number % 2 == 0)
            {
                isEven = true;
            }
            else
            {
                isEven = false;
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter the number:  ");
            int number = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Before processing: {number}");
            bool result = ProcessNumber(ref number, out bool isEven);
            Console.WriteLine($"After processing: {number}");
            Console.WriteLine($"Is the number even? {isEven}");
            Console.WriteLine($"Result: {result}");

        }
    }
}
