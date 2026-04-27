namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 4:

            #region Question 1:

            //int[] numbers = { 10, 20, 30, 40, 50 };

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}


            #endregion

            #region Question 2:

            //int[] numbers = { 10, 20, 30, 40, 50 };

            //foreach (int num in numbers)
            //{
            //    Console.WriteLine(num);
            //}
            #endregion

            #region Question 3:

            //int[] numbers = new int[5];

            //// Input 5 numbers
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write("Enter number " + (i + 1) + ": ");
            //    numbers[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("\nYou entered:");

            //// Print numbers
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);

            //}
            #endregion

            #region Question 4 :

            //int sum = 0;

            //for (int i = 0; i < 5; i++)
            //{
            //    Console.Write("Enter number " + (i + 1) + ": ");
            //    int number = Convert.ToInt32(Console.ReadLine());

            //    sum += number;
            //}

            //Console.WriteLine("Sum = " + sum);
            #endregion

            #region Question 5 :

            //int max;

            //Console.Write("Enter number 1: ");
            //max = Convert.ToInt32(Console.ReadLine());

            //for (int i = 2; i <= 5; i++)
            //{
            //    Console.Write("Enter number " + i + ": ");
            //    int number = Convert.ToInt32(Console.ReadLine());

            //    if (number > max)
            //    {
            //        max = number;
            //    }
            //}

            //Console.WriteLine("Largest number = " + max);
            #endregion

            #region Question 6 :

            //int min;

            //Console.Write("Enter number 1: ");
            //min = Convert.ToInt32(Console.ReadLine());

            //for (int i = 2; i <= 5; i++)
            //{
            //    Console.Write("Enter number " + i + ": ");
            //    int number = Convert.ToInt32(Console.ReadLine());

            //    if (number < min)
            //    {
            //        min = number;
            //    }
            //}

            //Console.WriteLine("Smallest number = " + min);
            #endregion

            #region Question 7 :

            //int[] numbers = new int[10];

            //// Input 10 numbers
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.Write("Enter number " + (i + 1) + ": ");
            //    numbers[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("\nEven numbers:");

            //// Print even numbers only
            //for (int i = 0; i < 10; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}
            #endregion

            #region Question 8 :

            //int sum = 0;

            //for (int i = 0; i < 5; i++)
            //{
            //    Console.Write("Enter number " + (i + 1) + ": ");
            //    int number = Convert.ToInt32(Console.ReadLine());

            //    sum += number;
            //}

            //double average = sum / 5.0;

            //Console.WriteLine("Average = " + average);

            #endregion

            #region Question 9 :

            //int[] numbers = { 10, 20, 30, 40, 50 };

            //Console.WriteLine("Original array:");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}

            //Console.WriteLine("\nReversed array:");

            //for (int i = numbers.Length - 1; i >= 0; i--)
            //{
            //    Console.WriteLine(numbers[i]);
            //}

            #endregion

            #region Question 10 :

            int[] numbers = { 10, 20, 30, 40, 50 };

            Console.Write("Enter number to search: ");
            int search = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == search)
                {
                    Console.WriteLine("Number found at index " + i);
                    found = true;
                    break;
                }
            }

            if (found == false)
            {
                Console.WriteLine("Number not found");
            }
            #endregion

        }
    }
}
