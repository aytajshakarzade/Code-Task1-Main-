namespace Task1__1._2
{
    internal class Program
    {
        static void Withdraw(ref double balance, double amount)
        {
            if (balance>=amount)
            {
                balance -= amount;
                Console.WriteLine("Paid");
            }
            else
            {
                Console.WriteLine("Not enough balance");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your balance");
            double balance = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter the amount");
            double amount = double.Parse(Console.ReadLine()!);
            Withdraw(ref balance, amount);
        }
    }
}
