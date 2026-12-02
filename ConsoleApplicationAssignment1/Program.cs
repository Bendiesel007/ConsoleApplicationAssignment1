using System;
using System.Net.Security;

namespace ConsoleApplicationAssignment1
{
    class Program
    {

        static void Main(string[] args)
        {

            // Step 1
            // Takes an input from the user, multiplies it by 50,
            // then prints the result to the console.
            // code can take inputs larger than 10,000,000 by
            // using "long num = Convert.ToInt64" which allows 
            // code to hold very large whole numbers.
            Console.Write("Enter a number: ");
            long num = Convert.ToInt64(Console.ReadLine());                                                
            long result = num * 50;
            Console.WriteLine("multiplyResult: " + result);

            // Step 2
            // Takes an input from the user, adds 25 to it,
            // then prints the result to the console.
            // Code utilizes "Convert.ToInt32, which converts 
            // a value such as string, boolean, object,or floating
            // point number into a 32 bit signed integer(int).
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int add = number + 25;
            Console.WriteLine("addResult: " + add);

            // Step 3
            // Takes an input from the user, divides it by 12.5,
            // then prints the result to the console. This code
            //uses "double.Parse method converts that string into
            // a double(a double-precision floating-point number
            // that supports decimals) and stores it in num1.
            Console.Write("Enter a number: ");
            double num1 = double.Parse(Console.ReadLine());
            double divide = num1 / 12.5;
            Console.WriteLine("divisionResult: " + divide);

            // Step 4
            // Takes an input from the user, checks if it is greater
            // than 50, then prints the result to the console. This
            // code contains boolean declaration that checks if the 
            // variable num2 is greater than 50 and stores the result
            // (true or false) in a new boolean variable named ComparisonResult.
            Console.Write("Enter a number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            bool ComparisonResult = num2 > 50;
            Console.WriteLine(ComparisonResult.ToString());

            // Step 5
            // Takes an input from the user, divides it by 7, then prints the result
            // to the console. This code modulus operator(%), unlike regular division 
            // which gives you the quotient. (%) gives you only what is left over
            // after division also called "remainder".
            Console.Write("Enter a number: ");
            int num3 = Convert.ToInt32(Console.ReadLine());
            int RemainderResult = num3 % 7;
            Console.WriteLine("remainderResult: " + RemainderResult);
            
        }      

        
    }

}
