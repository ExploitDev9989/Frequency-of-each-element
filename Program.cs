namespace Frequency_of_each_element
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            int[] freq = new int[10];
            int i = 0;
            int j = 0;


            for (i = 0; i < 10; i++)
            {
                Console.WriteLine("Enter a number: ");
                int num = int.Parse(Console.ReadLine());
                numbers[i] = num;
            }
            for (i = 0; i < numbers.Length; i++)
            {
                int count = 1;
                if (freq[i] == -1) continue;

                for (j = i + 1; j < numbers.Length; j++)
                {
                    if (freq[j] == -1) continue;

                    if (numbers[i] == numbers[j])
                    {
                        count++;
                        freq[j] = -1;   // marks the  duplicate
                    }
                }
                freq[i] = count;
            }
            Console.WriteLine($"The frequency of the givin numbers : ");
            for (i=0;i<numbers.Length;i++)
            {
                if (freq[i] != -1)
                {
                    Console.WriteLine($"{numbers[i]} occurs {freq[i]} times in the given numbers.");
                    Console.ReadKey();
                }
            }
        }
    }
}
            