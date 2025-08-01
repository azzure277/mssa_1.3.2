
namespace mssa_1._3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            string[] names = new string[3] { "Alice", "Bob", "Charlie" };
            
            Console.WriteLine("\nInitialized 'numbers' array:");
            PrintArray(numbers);
            Console.WriteLine($"Length of 'numbers' array: {numbers.Length}");
            Console.WriteLine($"Rank of 'numbers' array: {numbers.Rank}");

            Console.WriteLine("\nInitialized 'names' array:");
            PrintArray(names);
            Console.WriteLine($"Length of 'names' array: {names.Length}");
        }
         
        private static void PrintArray(string[] names)
        {
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }

        private static void PrintArray(int[] numbers)
        {
            // Check if the array is null or empty
            if (numbers == null || numbers.Length == 0)
            {
                Console.WriteLine("Array is null or empty.");
                return;
            }

            // Print each number in the array
            foreach (var number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
