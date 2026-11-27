namespace lab8
{
    using System;

    public class Leb8
    {
        [NonSerialized] int[] numbers = { 12, 7, 30, 4, 19, 25, 9, 18 };

        int sum;
        float average;

        int maximum;
        int minimum;

        public void Run()
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine("Number " + (i + 1) + ": " + numbers[i]);
            }

            sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }

            average = (float)sum / numbers.Length;
            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Average: " + average);

            maximum = numbers[0];
            minimum = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > maximum)
                {
                    maximum = numbers[i];
                }
                if (numbers[i] < minimum)
                {
                    minimum = numbers[i];
                }
            }

            System.Array.Sort(numbers);
            foreach (int n in numbers)
            {
                Console.WriteLine("Sorted: " + n);
            }

            Console.WriteLine("Maximum: " + maximum);
            Console.WriteLine("Minimum: " + minimum);
        }

        public static void Main()
        {
            new Leb8().Run();
        }
    }
}