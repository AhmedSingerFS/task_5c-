using System;
using System.Linq;
using System.Transactions;

namespace day_5
{
    internal class Program
    {
        #region  Problem 2
        //public static void TestDefensiveCode()
        //{
        //    int X, Y, Z;

        //    do
        //    {
        //        Console.WriteLine("Enter first Number : ");
        //    }
        //    while (!int.TryParse(Console.ReadLine(), out X) || X <= 0);
        //    do
        //    {
        //        Console.WriteLine("Enter Second Number : ");
        //    }
        //    while (!int.TryParse(Console.ReadLine(), out Y) || Y <= 1);

        //    Z = X / Y;

        //    Console.WriteLine(Z);

        //} 
        #endregion

        //static void SumAndMultiply(int x, int y, out int sum, out int product)
        //{
        //    sum = x + y;
        //    product = x * y;
        //}
        static void Main()
        {

            // Ahmed Tarek Singer 


            #region  Problem 1
            //int x, y;
            //Console.WriteLine("Enter two number: ");
            //try
            //{
            //    if (!int.TryParse(Console.ReadLine(), out x) || !int.TryParse(Console.ReadLine(), out y))              
            //        Console.WriteLine("Invalid input. Please enter integers only.");  
            //    else
            //        Console.WriteLine("Result = " + (x / y));                
            //}
            //catch (DivideByZeroException)
            //{
            //    Console.WriteLine("Error: Cannot divide by zero.");
            //}
            //finally
            //{
            //    Console.WriteLine("Operation complete");
            //} 
            #endregion

            //TestDefensiveCode(); 



            #region  Problem 3
            //int? number = null;
            //int result = number ?? 10;
            //Console.WriteLine(result);
            //if (number.HasValue)
            //{
            //    Console.WriteLine(number.Value);
            //}
            //else
            //{
            //    Console.WriteLine("Number is null");
            //}
            //Console.WriteLine(number.Value); 
            #endregion

            #region  problem 4
            //int[] arr = new int[5] { 1, 2, 3, 4, 5 };

            //try
            //{
            //    Console.WriteLine(arr[10]);
            //}
            //catch (IndexOutOfRangeException)
            //{
            //    Console.WriteLine(" Index is out of array bounds.");
            //} 
            #endregion

            #region  Problem 5
            //int[,] matrix = new int[3, 3];
            //int rSum, cSum;

            //for (int i = 0; i < matrix.GetLength(0); i++)
            //{
            //    for (int j = 0; j < matrix.GetLength(1); j++)
            //    {
            //        Console.Write($"Enter value for [{i},{j}]: ");
            //        matrix[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //for (int i = 0; i < matrix.GetLength(0); i++)
            //{
            //    rSum = 0;
            //    for (int j = 0; j < matrix.GetLength(1); j++)
            //    {
            //        rSum += matrix[i, j];
            //    }
            //    Console.WriteLine($"Sum of row {i} = {rSum}");
            //}
            //for (int j = 0; j < matrix.GetLength(1); j++)
            //{
            //    cSum = 0;
            //    for (int i = 0; i < matrix.GetLength(0); i++)
            //    {
            //        cSum += matrix[i, j];
            //    }
            //    Console.WriteLine($"Sum of column {j} = {cSum}");
            //} 
            #endregion

            #region  problem 6
            //int[][] jaggedArray = new int[3][];
            //jaggedArray[0] = new int[2];
            //jaggedArray[1] = new int[4];
            //jaggedArray[2] = new int[3];
            //for (int i = 0; i < jaggedArray.Length; i++)
            //{
            //    for (int j = 0; j < jaggedArray[i].Length; j++)
            //    {
            //        Console.Write($"Enter value for row {i}, column {j}: ");
            //        jaggedArray[i][j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //Console.WriteLine("\nJagged Array Contents:");
            //for (int i = 0; i < jaggedArray.Length; i++)
            //{
            //    Console.Write("Row " + i + ": ");
            //    for (int j = 0; j < jaggedArray[i].Length; j++)
            //    {
            //        Console.Write(jaggedArray[i][j] + " ");
            //    }
            //    Console.WriteLine();
            //} 
            #endregion



            #region  problem 7
            //Console.Write("Enter your name ");
            //string? userInput = null;
            //string input = Console.ReadLine();
            //if (!string.IsNullOrEmpty(input))
            //{
            //    userInput = input;
            //}

            //Console.WriteLine("Hello " + userInput!); 
            #endregion


            #region  problem 8
            //int num = 2;
            //object obj = num;
            //Console.WriteLine( obj);
            //try
            //{
            //    int unboxedNum = (int)obj; 
            //    Console.WriteLine( unboxedNum);
            //}
            //catch (InvalidCastException ex)
            //{
            //    Console.WriteLine( ex.Message);
            //} 
            #endregion

            #region  problem 9
            //int a = 5, b = 3;
            //int sum, product;
            //SumAndMultiply(a, b, out sum, out product);
            //Console.WriteLine(sum);
            //Console.WriteLine(product);
            #endregion



            #region  problem 10
            //    PrintString("Hello");
            //    Console.WriteLine("--------------");
            //    PrintString(message: "Ahmed", times: 3);
            //    Console.WriteLine("---------------");
            //    PrintString(times: 2, message: "Singer");
            //}
            //static void PrintString(string message, int times = 5)
            //{
            //    for (int i = 0; i < times; i++)
            //    {
            //        Console.WriteLine(message);
            //    } 
            #endregion

            #region  problem 11
            //int[]? numbers = null;
            //int? length = numbers?.Length;
            //Console.WriteLine(  (length.HasValue ? length.ToString() : "Array is null"));

            //numbers = new int[] { 1, 2, 3 };
            //Console.WriteLine(  numbers?.Length); 
            #endregion

            #region  Problem 12
            //Console.Write("Enter a day ");
            //string day = Console.ReadLine() ?? "";

            //int dayNumber = day.ToLower() switch
            //{
            //    "monday" => 1,
            //    "tuesday" => 2,
            //    "wednesday" => 3,
            //    "thursday" => 4,
            //    "friday" => 5,
            //    "saturday" => 6,
            //    "sunday" => 7,
            //    _ => 0   
            //};

            //if (dayNumber == 0)
            //    Console.WriteLine("Invalid day entered.");
            //else
            //    Console.WriteLine($"{day} is day number {dayNumber}"); 
            #endregion


            #region  problem 13
            //    int sum1 = SumArray(1, 2, 3, 4);
            //    Console.WriteLine(  sum1);
            //    int[] numbers = { 5, 6, 7 };
            //    int sum2 = SumArray(numbers);
            //    Console.WriteLine(  sum2);
            // }
            //static int SumArray(params int[] nums)
            //{
            //    int sum = 0;
            //    foreach (int n in nums)
            //    {
            //        sum += n;
            //    }
            //    return sum;
            //} 
            #endregion
            //*********************************************************************************************************

            // part 2 

            #region  problem 1 
            //Console.WriteLine("enter a positive number");
            //string input = Console.ReadLine();

            //if (int.TryParse(input, out int x)&& x>0)
            //{
            //    for (int i=1; i <= x; i++ )
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("please enter a positive number");
            //} 
            #endregion

            #region  problem 2
            //Console.WriteLine("enter number");
            //string input = Console.ReadLine();

            //if(int.TryParse(input, out int x)  )     {
            //    for (int i = 1; i <= 12; i++)
            //    {
            //        Console.WriteLine(i*x);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("please enter number");
            //} 
            #endregion

            #region problem 3
            //Console.WriteLine("enter number");
            //string input = Console.ReadLine();

            //if (int.TryParse(input, out int x))
            //{
            //    for (int i = 1; i <= x; i++)
            //    { 
            //        if(i % 2 == 0)
            //        Console.WriteLine(i);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("please enter number");
            //} 
            #endregion

            #region  problem 4
            //Console.WriteLine("enter base number");
            //string input = Console.ReadLine();


            //Console.WriteLine("enter expontial number");
            //string input2 = Console.ReadLine();

            //if (int.TryParse(input, out int x)&& int.TryParse(input2, out int y))
            //{
            //    int result = 1;
            //    for (int i = 1; i <= y; i++)
            //    {
            //        result *= x;  
            //    }
            //    Console.WriteLine(result);
            //}
            //else
            //{
            //    Console.WriteLine("please enter number");
            //} 
            #endregion

            #region  problem 5
            //Console.WriteLine("enter string ");
            //string input = Console.ReadLine();
            //for (int i = input.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(input[i]);
            //}
            #endregion

            #region  problem 6
            //Console.WriteLine("enter number");
            //string input = Console.ReadLine();

            //if (int.TryParse(input, out int number))
            //{
            //    int reversed = 0;

            //    while (number != 0)
            //    {
            //        int digit = number % 10;
            //        reversed = reversed * 10 + digit;
            //        number /= 10;
            //    }

            //    Console.WriteLine(reversed);
            //}
            //else
            //{
            //    Console.WriteLine("Please enter valid number ");
            //} 
            #endregion

            #region problem 7
            //Console.WriteLine("enter  size of");
            //int n = int.Parse(Console.ReadLine());
            //int[] arr = new int[n];
            //Console.WriteLine("Enter  the elements");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //int max = 0;

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = i + 1; j < n; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            int distance = j - i - 1;

            //            if (distance > max)
            //            {
            //                max = distance;
            //            }
            //        }
            //    }
            //}

            //Console.WriteLine(  max);

            #endregion


            #region  problem 8
            //Console.WriteLine("Enter the string");
            //string input = Console.ReadLine();

            //string[] words = input.Split(' ');

            //for (int i = words.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(words[i]);
            //    if (i > 0)
            //        Console.Write(" ");
            //} 
            #endregion
             
        }
    }
}
