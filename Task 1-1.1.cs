using System.Globalization;

namespace Task_1_1._1
{
    internal class Program
    {
        static void IncreaseAll(ref int[] arr, int value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] += value;
            }
        }
        static void Main(string[] args)
        {
            int[] arr = [1, 2, 3, 4, 5, 6, 7];
            Console.Write("Before: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            IncreaseAll(ref arr, 10);
            Console.Write("\nAfter: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
        }


    }
}
