using System.Diagnostics.Metrics;

namespace Assignment_4_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1 Enums
            //Console.WriteLine("Enter a day number(1 - 7): ");
            //int number = int.Parse(Console.ReadLine());
            //if (number >= 1 && number <= 7)
            //{
            //    DayOfWeek day = (DayOfWeek)number;
            //    Console.WriteLine("Day: " + day);
            //    switch (day)
            //    {
            //        case DayOfWeek.Saturday:
            //        case DayOfWeek.Friday:
            //            Console.WriteLine("It's the Weekend");
            //            break;
            //        default:
            //            Console.WriteLine("It's a Workday");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid day");
            //}
            #endregion

            #region Question 2 Arrays
            #region Part A
            //Console.Write("Enter array size: ");
            //int size = int.Parse(Console.ReadLine());
            //int[] array = new int[size];
            //int sum = 0;
            //int max = int.MinValue;
            //int min = int.MaxValue;

            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write("Enter element [" + i + "]: ");
            //    array[i] = int.Parse(Console.ReadLine());
            //    sum += array[i];

            //    if (array[i] > max)
            //    {
            //        max = array[i];
            //    }
            //    if (array[i] < min)
            //    {
            //        min = array[i];
            //    }
            //}

            //double average = (double)sum / size;
            //Console.WriteLine("Sum     = " + sum);
            //Console.WriteLine("Average = " + average);
            //Console.WriteLine("Max     = " + max);
            //Console.WriteLine("Min     = " + min);
            //Console.Write("Reverse = ");

            //for (int i = size-1 ; i >= 0 ; i--)
            //{
            //    Console.Write(array[i]);
            //    if (i != 0)
            //    {
            //        Console.Write(", ");
            //    }
            //}
            #endregion

            #region Part B
            //int[,] grades = new int[3, 4];
            //int totalGradesSum = 0;
            //for (int i = 0; i < 3; i++)
            //{
            //    int studentGradesSum = 0;
            //    Console.WriteLine("Enter grades for student " + (i + 1) + ":");
            //    for (int j = 0; j < 4; j++)
            //    {
            //        Console.Write("Grade " + (j + 1) + ": ");
            //        grades[i, j] = int.Parse(Console.ReadLine());
            //        studentGradesSum += grades[i, j];
            //        totalGradesSum += grades[i, j];
            //    }
            //    double studentAverage = (double)studentGradesSum / 4;
            //    Console.WriteLine("Average grade for student " + (i + 1) + ": " + studentAverage);
            //}
            //double classAverage = (double)totalGradesSum / (3 * 4);
            //Console.WriteLine("Average grade for the class: " + classAverage);
            #endregion
            #endregion

            #region Question 3 Functions (Methods)
            #region Part A
            //Console.Write("Enter num1 : ");
            //int num1 = int.Parse(Console.ReadLine());
            //Console.Write("Enter num2 : ");
            //int num2 = int.Parse(Console.ReadLine());
            //Console.Write("Enter the operation (+, -, *, /) : ");
            //char op = char.Parse(Console.ReadLine());

            //double result = 0;
            //switch (op)
            //{
            //    case '+':
            //        result = Calculator.Add(num1, num2, op);
            //        break;
            //    case '-':    
            //        result = Calculator.Subtract(num1, num2, op);
            //        break;
            //    case '*':    
            //        result = Calculator.Multiply(num1, num2, op);
            //        break;
            //    case '/':
            //        if (num2 != 0)
            //        {
            //            result = Calculator.Divide(num1, num2, op);
            //            break;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Error: Division by zero is not allowed.");
            //        }
            //        return;
            //    default:
            //        Console.WriteLine("Invalid operation");
            //        return;
            //}
            //Console.WriteLine("Result = " + result);
            #endregion

            #region Part B
            //Console.Write("Enter radius : ");
            //double radius = double.Parse(Console.ReadLine());


            //Circle_Calculator.CircleCalculator(radius, out double area, out double circumference);
            //Console.WriteLine("Area          = " + area);
            //Console.WriteLine("Circumference = " + circumference);
            #endregion
            #endregion

            #region Mini Student Grade Manager
            //int[] array = new int[5];
            //for (int i = 0; i < 5; i++)
            //{
            //    Console.Write("Enter score for Student " + (i + 1) + ": ");
            //    array[i] = int.Parse(Console.ReadLine());
            //}
            //Console.WriteLine("\n--- Report ---");
            //for (int i = 0; i < 5; i++)
            //{
            //    Console.Write("Student "+ (i + 1) +": " + array[i] +" -> Grade: ");
            //    Console.WriteLine(Student_Grades_Functions.GetGrade(array[i])); 
            //}

            //Console.Write("\nAverage: ");
            //Console.WriteLine(Student_Grades_Functions.CalculateAverage(array));
            //Student_Grades_Functions.GetMinMax(array , out int min , out int max);
            //Console.WriteLine("Highest Score: " + max);
            //Console.WriteLine("Lowest Score: " + min);
            #endregion
        }
    }
}
