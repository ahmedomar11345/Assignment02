using System.Security.Cryptography.X509Certificates;

namespace Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Console.Write("Please Enter The Number: ");
            //int.TryParse(Console.ReadLine(), out int number);

            //if (number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}
            #endregion

            #region Question 2
            //Console.Write("Please Enter Integer Number: ");
            //int.TryParse(Console.ReadLine(), out int number);
            //if (number < 0)
            //{
            //    Console.WriteLine("Negative.");
            //}
            //else
            //{
            //    Console.WriteLine("Positive.");
            //}
            #endregion

            #region Question 3
            //int[] numbers= new int[3];
            //for (int i = 0; i<numbers.Length; i++)
            //{
            //    Console.Write($"Please Enter Number {i+1} : ");
            //    int.TryParse(Console.ReadLine(), out numbers[i]);
            //}
            //Console.WriteLine("#------------------------------#");
            //Console.WriteLine($"Max Element Is: {numbers.Max()}");
            //Console.WriteLine($"Min Element Is: {numbers.Min()}");
            #endregion

            #region Question 4
            //Console.Write("Enter The Number: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //if (num % 2 == 0)
            //{
            //    Console.WriteLine($"The Number {num} Is: Even ");
            //}
            //else
            //{
            //    Console.WriteLine($"The Number {num} Is: Odd ");
            //}
            #endregion

            #region Question 5
            //Console.Write("Enter The Character: ");
            //char.TryParse(Console.ReadLine(), out char c);
            //string? message;
            //message = c switch
            //{
            //    ('a' or 'e' or 'i' or 'o' or 'u') => "Vowel",
            //    ('A' or 'E' or 'I' or 'O' or 'U') => "Vowel",
            //    _ => "Consonant"
            //};
            //Console.WriteLine(message);
            #endregion

            #region Question 6
            //Console.Write("Enter The Number: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //Console.Write($"The Number Between 1 to {num} Is: ");
            //for (int i = 1; i<=num; i++)
            //{
            //    Console.Write(i);
            //    if (i != num)
            //    {
            //        Console.Write(", ");
            //    }
            //}
            #endregion

            #region Question 7
            //Console.Write("Enter The Number: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //Console.WriteLine();
            //Console.Write($"The Multiplication Taple Of Number {num} Up To 12 Is: ");
            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.Write($"{i * num} ");

            //}
            //Console.WriteLine();
            #endregion

            #region Question 8
            //Console.Write("Enter The Number: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //Console.WriteLine();
            //for (int i = 1; i<=num; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.Write($"{i} ");
            //    }
            //}
            #endregion

            #region Question 9
            //Console.Write("Enter The Number 1 : ");
            //int.TryParse(Console.ReadLine(), out int num1);
            //Console.Write("Enter The Number 2 : ");
            //int.TryParse(Console.ReadLine(), out int num2);
            //Console.WriteLine();
            //int power = num1;
            //for (int i = 1; i < num2; i++)
            //{
            //    power = power * num1;
            //}
            //Console.WriteLine($"The Power Of ({num1}^{num2}) Is : {power}");
            #endregion

            #region Question 10
            //double[] marks = new double[5];
            //for (int i =0; i< marks.Length; i++)
            //{
            //    Console.Write($"Enter The Mark Of Subject {i+1} : ");
            //    double.TryParse(Console.ReadLine(), out marks[i]);
            //}
            //double sum = marks.Sum();
            //Console.WriteLine($"Total Marks: {sum}");
            //Console.WriteLine($"Average Marks: {marks.Average()}");
            //Console.WriteLine($"Percentage: {sum /500 *100}");

            #endregion

            #region Question 11
            //Console.Write("Enter The Month Number: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //int result = num switch
            //{
            //    1 => 31,
            //    2 => 28,
            //    3 => 31,
            //    4=> 30,
            //    5 => 31,
            //    6 => 30,
            //    7 => 31,
            //    8 => 31,
            //    9 => 30,
            //    10 => 31,
            //    11 => 30,
            //    12 => 31,
            //    _ => 0
            //};
            //Console.WriteLine($"Days In Month {num} Is: {result}");
            #endregion

            #region Question 12
            //static void operations()
            //{
            //    Console.Write("Chose One: + , - , * , / , % : ");
            //}

            //Console.WriteLine("##### Simple Calculator. #####");
            //Console.WriteLine("------------------------------");
            //while (true)
            //{
            //    Console.Write("Enter The Number One: ");
            //    double.TryParse(Console.ReadLine(), out double num1);
            //    operations();
            //    char.TryParse(Console.ReadLine(), out char operatore);
            //    Console.Write("Enter The Number Two: ");
            //    double.TryParse(Console.ReadLine(), out double num2);

            //    double result = operatore switch
            //    {
            //        '+' => num1 + num2,
            //        '-' => num1 - num2,
            //        '*' => num1 * num2,
            //        '/' => num1 / num2,
            //        '%' => num1 % num2,
            //        _ => throw new Exception("Chose valid operator")
            //    };
            //    Console.WriteLine($"The Result Of {num1} {operatore} {num2} = {result}");
            //}

            #endregion

            #region Question 13
            //Console.Write("Enter The String: ");
            //string? s = Console.ReadLine();
            //int i = s.Length - 1;
            //while (i >= 0)
            //{
            //    Console.Write(s[i]);
            //    i--;
            //}

            #endregion

            #region Question 14
            //Console.Write("Enter The Number: ");
            //bool isparsed = int.TryParse(Console.ReadLine(), out int num);
            //int revers = 0;
            //if (isparsed)
            //{
            //    while (num != 0 )
            //    {
            //        revers = revers * 10 + (num % 10);
            //        num = num / 10;
            //    }
            //    Console.WriteLine($"Reversed Number Is: {revers}");
            //}

            #endregion

            #region Question 15
            //Console.Write("Enter starting number of range: ");
            //int.TryParse(Console.ReadLine(), out int start);
            //Console.Write("Enter ending number of range: ");
            //int.TryParse(Console.ReadLine(), out int end);
            //Console.Write($"The Prime Number Between {start} And {end} Is : ");

            //for (int i = start; i <= end; i++)
            //{
            //    if (i < 2)
            //        continue;
            //    bool isprime = true;
            //    for (int j = 2; j < i; j++) { 
            //        if(i % j == 0)
            //        {
            //            isprime = false;
            //            break;
            //        }
            //    }
            //    if (isprime)
            //    {
            //        Console.Write($"{i} ");
            //    }
            //}

            #endregion

            #region Question 16
            //Console.Write("Enter a Number To Convert To Binary: ");
            //bool isparced =  int.TryParse(Console.ReadLine(), out int num);

            //string temp = "";
            //if (isparced) {
            //    while (num > 0) { 
            //        temp = (num % 2) + temp;
            //        num /= 2;

            //    }
            //    Console.WriteLine(temp);
            //}

            #endregion

            #region Question 17
            //Console.Write("Enter  Point (x1) : ");
            //int.TryParse(Console.ReadLine(), out int x1);
            //Console.Write("Enter  Point (y1) : ");
            //int.TryParse(Console.ReadLine(), out int y1);
            //Console.Write("Enter  Point (x2) : ");
            //int.TryParse(Console.ReadLine(), out int x2);
            //Console.Write("Enter  Point (y2) : ");
            //int.TryParse(Console.ReadLine(), out int y2);
            //Console.Write("Enter  Point (x3) : ");
            //int.TryParse(Console.ReadLine(), out int x3);
            //Console.Write("Enter  Point (y3) : ");
            //int.TryParse(Console.ReadLine(), out int y3);

            //// Calculate the area of triangle if area == 0 The Points lie on a single straight line.
            //int area= x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2); 

            //if (area == 0)
            //{
            //    Console.WriteLine("These points lie on a single straight line.");
            //}
            //else
            //    Console.WriteLine("These points not lie on a single straight line.");

            #endregion

            #region Question 18
            //Console.Write("Enter The Time Taken For The Task: ");
            //bool isparsed =  double.TryParse(Console.ReadLine(), out double time);
            //if (isparsed)
            //{
            //    string? message = time switch
            //    {
            //        > 0 and < 3 => "Highly efficient. ",
            //        > 0 and < 4 => "Increase their speed. ",
            //        > 0 and < 5 => "Provided with training to enhance their speed. ",
            //        > 5 => "Leave the company. "
            //    };
            //    Console.WriteLine(message);
            //}
            //else
            //{
            //    Console.WriteLine("Valid Number Of Time!");
            //}


            #endregion

            #region Question 19
            //Console.Write("Enter The Number: ");
            //int.TryParse(Console.ReadLine(),out int num);

            //for (int i=0; i < num; i++)
            //{
            //    for (int j=0; j < num; j++)
            //    {
            //        Console.Write(" * ");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region Question 20
            //int[] arr = { 1, 3, 4, 6, 7, 8, 9, 7, 6, 56, 54, 4 };
            //int sum = 0;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    sum += arr[i];
            //}
            //Console.WriteLine($"The Sum Of array is: {sum}");
            #endregion

            #region Question 21
            //Console.Write("Enter The Size Of Array: ");
            //int.TryParse(Console.ReadLine(), out int size);
            //int[] arr1 = new int[size];
            //int[] arr2 = new int[size];
            //int[] arr3 = new int[size*2];
            //Console.WriteLine("Enter the element of array 1 : ");
            //for (int i =0; i< size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr1[i]);
            //}
            //Console.WriteLine("Enter the element of array 2 : ");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr2[i]);
            //}

            //for(int i = 0; i < size; i++)
            //{
            //    arr3[i] = arr1[i];
            //    ;
            //}
            //for (int i = 0; i < size; i++)
            //{
            //    arr3[size+i]=arr2[i];
            //}
            //Array.Sort(arr3);
            //Console.Write($"Sorted Array : ");
            //foreach (int i in arr3) {
            //    Console.Write($"{i} ");
            //}

            #endregion

            #region Question 22
            //int[] arr1 = { 1,2,3,4,5,6,2,4,5,6,8,1};
            //bool[] print = new bool[arr1.Length];
            //for (int i = 0; i < arr1.Length; i++) {
            //    int count = 0;
            //    if (print[i])
            //        continue;
            //    for (int j = arr1.Length-1; j >= 0; j--)
            //    {
            //        if(arr1[i] == arr1[j])
            //        {
            //            count++;
            //            print[j] = true;
            //        }
            //    }
            //    Console.WriteLine($"Number : {arr1[i]} Count : {count}");
            //}
            #endregion

            #region Question 23
            //int[] arr = { 3,4,5,6,10,12,32,7};
            //int max = arr[0];
            //int min = arr[1];
            //for (int i = 0; i < arr.Length; i++) {
            //    if (arr[i] > max) { 
            //        max = arr[i];
            //    }
            //    if (arr[i] < min) { 
            //        min = arr[i];
            //    }
            //}
            //Console.WriteLine($"Max Element is {max}");
            //Console.WriteLine($"Min Element is {min}");
            #endregion

            #region Question 24
            //int[] arr = { 3, 4, 5, 6, 10, 12, 32, 7 };
            //int max;
            //int large = arr[0];
            //int secondlarge = arr[1];
            //for(int i=0; i<arr.Length; i++)
            //{
            //    if(arr[i] > large) {
            //        secondlarge = large;
            //        large = arr[i];
            //    }
            //}
            //Console.WriteLine($"The second largest is {secondlarge}");
            #endregion

            #region Question 25
            //Console.Write("Enter The Size Of Array: ");
            //int.TryParse(Console.ReadLine(),out int size);

            //int[] arr = new int[size];

            //Console.Write("Enter The Elements Of Array: ");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(),out arr[i]);
            //}
            //int longdis = -1;

            //for (int i = 0; i < size; i++)
            //{
            //    for (int j = size - 1; j > i; j--)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            int distance = j - i - 1;
            //            if (distance > longdis)
            //            {
            //                longdis = distance;
            //            }
            //            break;
            //        }
            //    }
            //}
            //if (longdis == -1)
            //{
            //    Console.WriteLine("No repeating elements found.");
            //}
            //else
            //{
            //    Console.WriteLine($"The Longest distance is: {longdis}");
            //}
            #endregion

            #region Question 26
            //Console.Write("Enter your string: ");
            //string s = Console.ReadLine();
            //Console.WriteLine(string.Join(" ",s.Split(' ').Reverse()));
            #endregion

            #region Question 27
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, };

            //for(int i=arr.Length-1; i>=0; i--)
            //{
            //    Console.Write($"{arr[i]} ");
            //}
            #endregion
        }
    }
}
