using System.Security.Principal;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharp_Fundamentals_Assignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1- Write a program that allows the user to enter a number then print it.

            Console.Write("Please Enter Your Number: ");
            bool IsParse = int.TryParse(Console.ReadLine(), out int Num);
            Console.WriteLine(IsParse);
            Console.WriteLine(Num);

            #endregion

            #region 2- Write C# program that converts a string to an integer, but the string contains non-numeric characters. And mention what will happen 

           // Convert a string that contains non-numeric characters to an integer

            string Str = "123abc";

            int X = Convert.ToInt32(Str);

            Console.WriteLine(X);
            // This will throw a System.FormatException because the string contains non - numeric characters and cannot be converted to an integer.
            #endregion

            #region 3- Write C# program that Perform a simple arithmetic operation with floating-point numbers And mention what will happen

            double A = 10.2, B = 5.3;

            double Result = A + B;
            // This will perform the addition of two floating-point numbers and store the result in the variable "Result". The output will be:
            Console.WriteLine($"Result: {A} + {B} = {A + B}");
            //// The output will be: Result: 10.2 + 5.3 = 15.5

            #endregion

            #region 4- Write C# program that Extract a substring from a given string.

            string Str = "ElSaYed ChelseA";

            Console.WriteLine(Str.Substring(2));

            #endregion

            #region 5- Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen

            int x = 5;

            int y = x; // Assigning the value of x to y

            x++;

            Console.WriteLine(x); // This will print 6
            Console.WriteLine(y); // This will print 5

            #endregion

            #region 6- Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen

            Point P1 = new Point();

            P1.X = 10;

            Point P2 = P1; // Assigning the reference of P1 to P2

            P2.Y = 5; // Modifying the object through P2


            Console.WriteLine($"P1.X = {P1.X}"); // 10
            Console.WriteLine($"P1.Y = {P1.Y}"); // 5

            Console.WriteLine("======="); // This will print a separator line

            Console.WriteLine($"P2.X = {P2.X}"); // 10
            Console.WriteLine($"P2.Y = {P2.Y}"); // 5

            #endregion

            #region 7- Write C# program that take two string variables and print them as one variable 

            string FirstName = "ElSayed", LastName = " ChelseA";

            Console.WriteLine(FirstName + LastName);

            Console.WriteLine($"FullName: {FirstName} {LastName}");


            #endregion

            #region 8 - Write a program that calculates the simple interest given the principal amount, rate of interest, and time. The formula for simple interest is 

            //Interest = (principal * rate * time) / 100

            int Principal = 1000, Time = 2;
            double Rate = 0.5;

            double Interest = (Principal * Rate * Time) / 100;

            Console.WriteLine($"Interest: ({Principal} * {Rate} * {Time}) / 100  = {(Principal * Rate * Time) / 100}");

            #endregion

            #region 9- Write a program that calculates the Body Mass Index (BMI) given a person's weight in kilograms and height in meters. The formula for BMI is
            // BMI = (Weight) / (Height * Height)

            Console.Write("Please Enter Your Weight: ");
            double.TryParse(Console.ReadLine(), out double Weight);

            Console.Write("Please Enter Your Height: ");
            double.TryParse(Console.ReadLine(), out double Height);

            Console.Clear();

            double BMI = Weight / (Height * Height);

            Console.WriteLine($"BMI: {Weight} / ({Height} * {Height}) = {Weight / (Height * Height)}");


            #endregion

            #region 10 - Write a program that uses the ternary operator to check if the temperature is too hot, too cold, or just good. Assign the result in a variable then display the result. Assume that below 10 degrees is "Just Cold", above 30 degrees is "Just Hot", and anything else is "Just Good".

            int Temperature = 25;

            string Massage = Temperature < 10 ? "Just Cold" : Temperature > 30 ? "Just Hot" : "Jut Good";

            Console.WriteLine(Massage);

            #endregion

            #region 11 - Write a program that takes the date from the user and displays it in various formats using string interpolation.
            // Ex:
            // Today’s date : 20 , 11 , 2001
            // Today's date : 20 / 11 / 2001
            // Today's date : 20 – 11 – 2001


            Console.Write("Please Enter Day: ");
            int.TryParse(Console.ReadLine(), out int Day);

            Console.Write("Please Enter Month: ");
            int.TryParse(Console.ReadLine(), out int Month);

            Console.Write("Please Enter Year: ");
            int.TryParse(Console.ReadLine(), out int Year);

            Console.Clear();

            Console.WriteLine($"Today’s date : {Day} , {Month} , {Year}");

            Console.WriteLine($"Today’s date : {Day} / {Month} / {Year}");

            Console.WriteLine($"Today’s date : {Day} - {Month} - {Year}");


            #endregion

            #region 12 - What is the output of the following C# code?

             DateTime date = new DateTime(2024, 6, 14); Console.WriteLine($"The event is on {date:MM/dd/yyyy}");
            // 
            // a)	 The event is on 14/06/2024
            // b)	 The event is on 2024-06-14
            // c)	 The event is on 06/14/2024 
            // d)	 The event is on June 14, 2024



            // c) The event is on 06/14/2024 // True because the format specifier "MM/dd/yyyy" indicates that the month should be displayed as a two-digit number, followed by the day as a two-digit number, and then the year as a four-digit number. Therefore, the output will be "The event is on 06/14/2024".

            #endregion

            #region 13 - Which of the following statements is correct about the C#.NET code snippet given below?

            int d;
            d = Convert.ToInt32(!(30 < 20));
            // 
            // e)	A value 0 will be assigned to d.
            // f)	A value 1 will be assigned to d.
            // g)	A value -1 will be assigned to d.
            // h)	The code reports an error.
            // i)	The code snippet will work correctly if ! is replaced by Not.



            // f)	A value 1 will be assigned to d // True because the expression (30 < 20) evaluates to false, and the negation of false is true. When true is converted to an integer using Convert.ToInt32, it results in 1. Therefore, d will be assigned the value 1.

            #endregion

            #region 14-	Which of the following is the correct output for the C# code given below?

            Console.WriteLine(13 / 2 + " " + 13 % 2);

            // a)	6.5 1
            // b)	6.5 0
            // c)	6 0
            // d)	6 1 
            // e)	6.5 6.5

            // d)	6 1  // True because the expression 13 / 2 performs integer division, which results in 6. The expression 13 % 2 calculates the remainder of the division, which is 1. When concatenated with a space, the output will be "6 1".


            #endregion

            #region 15-What will be the output of the C# code given below?

            int num = 1, z = 5;

            if (!(num <= 0))
                //                 2       5          7
                Console.WriteLine(++num + z++ + " " + ++z);
            else
                Console.WriteLine(--num + z-- + " " + --z);


            //a)  5 6
            //b)  6 5
            //c)  6 6
            //d)  7 7


            //d)  7 7 // True because the expression !(num <= 0) evaluates to true since num is 1, which is greater than 0. Therefore, the first block of code will be executed.



            #endregion




        }
    }
}
