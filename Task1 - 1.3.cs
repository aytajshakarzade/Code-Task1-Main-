namespace Task1___1._3
{
    internal class Program
    {
        static void GetMinMax(int[] arr, out int min, out int max)
        {
            min = arr[0];
            max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]<min)
                {
                    min = arr[i];
                }
                if (arr[i]>max)
                {
                    max = arr[i];
                }
            }

        }
        static void Main(string[] args)
        {
            int[] arr = [1, 2, 3, 6, 7, 8];
            GetMinMax(arr, out int min, out int max);
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Max: {max}");

        }
    }
}
