using System;
using System.Collections.Specialized;
using System.Runtime.Intrinsics.X86;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

class Exercise2
{
    private static void Main()
    {
        //1. to compute the sum of two given integers. If two values are the same, return the triple of their sum
        
        Console.Write("Enter first integer: ");
        int a1 = int.Parse(Console.ReadLine());
        Console.Write("Enter second integer: ");
        int b1 = int.Parse(Console.ReadLine());
        int result;
        if (a1 == b1)
        {
            result = (a1 + b1) * 3;
        }
        else
        {
            result = a1 + b1;
        }
        Console.WriteLine("Result: " + result);

        //2. to get the absolute value of the difference between two given numbers. Return double the absolute value of the difference if the first number is greater than the second number
        
        Console.Write("Enter first number: ");
        int a2 = int.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        int b2 = int.Parse(Console.ReadLine());
        int diff = Math.Abs(a2 - b2);
        if (a2 > b2)
        {
            diff *= 2;
        }
        Console.WriteLine("Result: " + diff);

        //3. swap two numbers. Test Data: Input the First Number : 5 Input the Second Number : 6 Expected Output: After Swapping : First Number : 6 Second Number : 5

        Console.Write("Input the first number: ");
        int a3 = int.Parse(Console.ReadLine());
        Console.Write("Input the second number: ");
        int b3 = int.Parse(Console.ReadLine());
        (a3, b3) = (b3, a3);
        Console.WriteLine($"a={a3}, b={b3}");

        //4. Sharp program that prints the multiplication table of a number as input. Test Data: Enter the number: 5 Expected Output: 5 * 0 = 0 5 * 1 = 5 5 * 2 = 10 5 * 3 = 15 .... 5 * 10 = 50

        Console.Write("Enter the number: ");
        int n4 = int.Parse(Console.ReadLine());
        for (int i4 = 0; i4 <= 10; i4++)
        { Console.WriteLine($"{n4} * {i4} = {n4 * i4}"); }

        //5. takes three numbers (x,y,z) as input and outputs (x+y).z and x.y + y.z. Test Data: Enter first number - 5 Enter second number - 6 Enter third number - 7 Expected Output: Result of specified numbers 5, 6 and 7, (x+y).z is 77 and x.y + y.z is 72

        Console.Write("Enter first number - ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Enter second number - ");
        int y = int.Parse(Console.ReadLine());
        Console.Write("Enter third number - ");
        int z = int.Parse(Console.ReadLine());
        int result1 = (x + y) * z;
        int result2 = x * y + y * z;
        Console.WriteLine($"Result of specified numbers {x}, {y} and {z}, (x+y).z is {result1} and x.y + y.z is {result2}");

        //6. print Hello and your name in a separate line. Expected Output : Hello: Alexandra Abramov

        Console.WriteLine("Hello:");
        Console.WriteLine("toi dang hoc csdl");

        //7. to print the sum of two numbers

        Console.Write("Enter first number: ");
        int a7 = int.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        int b7 = int.Parse(Console.ReadLine());
        int sum = a7 + b7;
        Console.WriteLine("Sum: " + sum);

        //8. print the result of dividing two numbers

        Console.Write("Enter first number: ");
        double a8 = double.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        double b8 = double.Parse(Console.ReadLine());
        if (b8 == 0)
        {
            Console.WriteLine("Cannot divide by zero!");
        }
        else
        {
            double result8 = a8 / b8;
            Console.WriteLine("Result:  " + result8);
        }

        //9. print the output of the multiplication of three numbers entered by the user. Test Data: Input the first number to multiply: 2 Input the second number to multiply: 3 Input the third number to multiply: 6 Expected Output: 2 x 3 x 6 = 36

        Console.Write("Input the first number to multiply: ");
        int a9 = int.Parse(Console.ReadLine());
        Console.Write("Input the second number to multiply: ");
        int b9 = int.Parse(Console.ReadLine());
        Console.Write("Input the third number to multiply: ");
        int c9 = int.Parse(Console.ReadLine());
        int result9 = a9 * b9 * c9;
        Console.WriteLine($"{a9} x {b9} x {c9} = {result9}");

        //10. print on screen the output of adding, subtracting, multiplying and dividing two numbers entered by the user. Test Data: Input the first number: 25 Input the second number: 4 Expected Output: 25 + 4 = 29 25 - 4 = 21 25 x 4 = 100 25 / 4 = 6 25 mod 4 = 1

        Console.Write("Input the first number: ");
        int a10 = int.Parse(Console.ReadLine());
        Console.Write("Input the second number: ");
        int b10 = int.Parse(Console.ReadLine());
        Console.WriteLine($"{a10} + {b10} = {a10 + b10}");
        Console.WriteLine($"{a10} - {b10} = {a10 - b10}");
        Console.WriteLine($"{a10} * {b10} = {a10 * b10}");
        if (b10 != 0) 
        {
            Console.WriteLine($"{a10} / {b10} = {a10 / b10}");
            Console.WriteLine($"{a10} mod {b10} = {a10 % b10}");
        }
        else
        {
            Console.WriteLine("Cannot divide or mod by zero!");
        }

        //11. takes four numbers as input to calculate and print the average. Test Data: Enter the First number: 10 Enter the Second number: 15 Enter the third number: 20 Enter the four number: 30 3 Expected Output: The average of 10 , 15 , 20 , 30 is: 18

        Console.Write("Enter the First number: ");
        int a11 = int.Parse(Console.ReadLine());
        Console.Write("Enter the Second number: ");
        int b11 = int.Parse(Console.ReadLine());
        Console.Write("Enter the third number: ");
        int c11 = int.Parse(Console.ReadLine());
        Console.Write("Enter the four number: ");
        int d11 = int.Parse(Console.ReadLine());
        int average = (a11 + b11 + c11 + d11) / 4;
        Console.WriteLine($"The average of {a11} , {b11} , {c11} , {d11} is: {average}");

        //12. takes an age (for example 20) as input and prints something like "You look older than 20". Test Data: Enter your age - 25 Expected Output: You look older than 25

        Console.Write("Enter your age - ");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine($"You look older than {age}");

        //13. takes a number as input and displays it four times in a row (separated by blank spaces), and then four times in the next row, with no separation. You should do it twice: Use the console. Write and use {0}. Test Data: Enter a digit: 25 Expected Output: 25 25 25 25 25252525 25 25 25 25 25252525

        Console.Write("Enter the digit");
            int a13 = int.Parse(Console.ReadLine());
        //Lan 1
        Console.WriteLine("{0} {0} {0} {0}",a13);
        Console.WriteLine("{0}{0}{0}{0}",a13);
        //Lan 2
        Console.WriteLine("{0} {0} {0} {0}",a13);
        Console.WriteLine("{0}{0}{0}{0}",a13);

        //14. takes a number as input and displays a rectangle of 3 columns wide and 5 rows tall using that digit. Test Data: Enter a number: 5 Expected Output: 555 4 5 5 5 5 5 5 555

        Console.Write("Enter a number: ");
        int n14 = int.Parse(Console.ReadLine());
        // Dong tren
        Console.WriteLine("{0}{0}{0}", n14);
        // Dong giua
        for (int i14 = 0; i14 < 3; i14++) 
        { 
            Console.WriteLine("{0} {0}", n14);
        }
        // Dong duoi
        Console.WriteLine("{0}{0}{0}", n14);

        //15. convert Celsius degrees to Kelvin and Fahrenheit. Test Data: Enter the amount of celsius: 30 Expected Output: Kelvin = 303 Fahrenheit = 86
        
        Console.Write("Enter the amount of celsius: ");
        double celsius = double.Parse(Console.ReadLine());
        double kelvin = celsius + 273;
        double fahrenheit = celsius * 9 / 5 + 32;
        Console.WriteLine("Kelvin = " + kelvin);
        Console.WriteLine("Fahrenheit = " + fahrenheit);

        //16. check the sum of the two given integers. Return true if one of the integers is 20 or if their sum is 20

        Console.Write("Input the first integer: ");
        int a16 = int.Parse(Console.ReadLine());
        Console.Write("Input the second integer: ");
        int b16 = int.Parse(Console.ReadLine());
        bool result16 = (a16 == 20) && (b16 == 20) && (a16 + b16 == 20);
        Console.WriteLine("Check result: ");
        Console.WriteLine(result16);

        //17. create a string from a given string (length 1 or more) with the first character added at the front and back. Sample Output: Input a string : The quick brown fox jumps over the lazy dog. 5 TThe quick brown fox jumps over the lazy dog.T
        Console.Write("Input a string: ");
        string str = Console.ReadLine();
        if (str.Length > 0)
        {
            char first = str[0];
            string result17 = first + str + first;
            Console.WriteLine(result17);
        }

        //18. check a pair of integers and return true if one is negative and one is positive. Sample Output: Input first integer: -5 Input second integer: 25 Check if one is negative and one is positive: True

        Console.Write("Input first integer: ");
        int a18 = int.Parse(Console.ReadLine());
        Console.Write("Input second integer: ");
        int b18 = int.Parse(Console.ReadLine());
        bool result18 = (a18 < 0 && b18 > 0) || (a18 > 0 && b18 < 0);
        Console.WriteLine("Check if one is negative and one is positive:");
        Console.WriteLine(result18);

        //19. compute the sum of two given integers. If two values are the same, return the triple of their sum

        Console.Write("Input first integer: ");
        int a19 = int.Parse(Console.ReadLine());
        Console.Write("Input second integer: ");
        int b19 = int.Parse(Console.ReadLine());
        int result19;
        if (a19 == b19)
        {
            result19 = (a19 + b19) * 3;
        }
        else
        {
            result19 = a19 + b19;
        }
        Console.WriteLine("Result: " + result19);

        //20. get the absolute value of the difference between two given numbers. Return double the absolute value of the difference if the first number is greater than the second number

        Console.Write("Input first number: ");
        int a20 = int.Parse(Console.ReadLine());
        Console.Write("Input second number: ");
        int b20 = int.Parse(Console.ReadLine());
        int diff20 = Math.Abs(a20 - b20);
        if (a20 > b20)
        {
            diff20 *= 2;
        }

        Console.WriteLine("Result: " + diff20);
    }

}

