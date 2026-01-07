using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DemoNamespace
{
    class Program
    {
        static void Greet()
        {
            Console.WriteLine("Good Morning");
        }
        static int Add(int a, int b)
        {
            return a + b;
        }
        static void Main(string[] args)
        {
            // This is a single-line comment
            /* This is a multi-line comment */
            Console.WriteLine("Hello, World!"); //write line help us to print text on console , leave a line after printing
            Console.Write("Hello Mohit"); //write does not leave a line after printing

            //Data Types in C# : int,float,double,char,string,bool
            //Variables in C#
            int num1 = 0; // Integer variable
            float num2 = 10.5f; // Floating-point variable
            char letter = 'A'; // Character variable
            string message = "Welcome to C# programming!"; // String variable
            bool isActive = true; // Boolean variable

            Console.WriteLine("\nInteger: " + num1);
            Console.WriteLine("Float: " + num2);   

            //Taking user input in string 
            string inp = Console.ReadLine(); //Readline helps us to take input from user
            Console.WriteLine("You entered: " + inp);

            //C# is a typecase language - we need to convert data types explicitly
            //float vs double in C# -  by default decimal values are treated as double
            //implicit typecasting : promation : char to int to float to double
            double num3 = 0;

            //typecasting - converting one data type to another 
            int a = (int)3.5; //explicit typecasting : means forcing one data type to another
            double b = a; //implicit typecasting : automatic conversion

            //typecasting using inbuilt functions
            int c  = Convert.ToInt32(3.7); //c will be 4
            string str = "123.5";
            double d = Convert.ToDouble(str); //d will be 123.5

            //Taking input from user :
            Console.WriteLine("Enter your name");
            string name = Console.ReadLine();
            Console.WriteLine("Hello " + name);

            //Taking integer input from user
            Console.WriteLine("Enter your age");
            int age =  Convert.ToInt32(Console.ReadLine());


            //Operators in C# : Arithmetic , Relational , Logical , Assignment
            //Arithmetic Operators : + , - , * , / , %
            int x = 10;
            int y = 20;
            Console.WriteLine("Sum of x+y : " + (x+y));
            Console.WriteLine("Subtraction of x-y : " + (x-y));
            Console.WriteLine("Multiplication of x*y : " + (x*y));
            Console.WriteLine("Division of y/x : " + (y/x));
            Console.WriteLine("Modulus of y%x : " + (y%x));

            //Relational Operators : > , < , >= , <= , == , !=
            Console.WriteLine("Is x greater than y? " + (x > y));
            Console.WriteLine("Is x less than y? " + (x < y));
            Console.WriteLine("Is x equal to y? " + (x == y));
            Console.WriteLine("");

            //Logical Operators : && , || , !
            bool p = true;
            bool q = false;
            Console.WriteLine("p AND q: " + (p && q));
            Console.WriteLine("p OR q: " + (p || q));   
            Console.WriteLine("NOT p: " + (!p));

            //Assignment Operators : = , += , -= , *= , /=
            int z = 5;
            z += 10; // z = z + 10
            Console.WriteLine("Value of z after += 10: " + z);


            //Maths class in C#
            int maxVal = Math.Max(x, y);
            int minVal = Math.Min(x, y);
            double sqrtVal = Math.Sqrt(16);
            double powVal = Math.Pow(2, 3); //2 raised to the power 3
            Console.WriteLine("Max Value: " + maxVal + ", Min Value: " + minVal + ", Square Root: " + sqrtVal + ", Power: " + powVal);

            //String in C#
            string str1 = "Hello";
            Console.WriteLine("Length of str1: " + str1.Length);
            string str2 = str1.ToUpper();
            Console.WriteLine("Uppercase str1: " + str2);
            string str3 = str1.ToLower();
            Console.WriteLine("Lowercase str1: " + str3);
            string str4 = str1.Replace('H', 'J');
            Console.WriteLine("Replaced str1: " + str4);

            //String Concatenation
            string firstName = "John";
            string lastName = "Doe";
            string fullName = firstName + " " + lastName;
            Console.WriteLine("Full Name: " + fullName);

            //String Interpolation
            string interpolatedString = $"Hello, {firstName} {lastName}!";
            Console.WriteLine(interpolatedString);

            //indexing in string 
            char firstChar = str1[0];
            Console.WriteLine("First character of str1: " + firstChar);

            //Escape sequences in string
            string escapeString = "This is a line.\nThis is another line.\tThis is tabbed.";
            Console.WriteLine("Escape String:\n" + escapeString);

            //indexof in string
            string hello = "hello world my name is mohit";
            int index = hello.IndexOf("mohit");
            Console.WriteLine("Index of 'mohit' in hello string: " + index);

            //substring in string
            string subStr = hello.Substring(6, 5); //world : starting from index 6 , length 5
            Console.WriteLine("Substring of hello string: " + subStr);

            //if else condition in C#
            if(age < 18){
                Console.WriteLine("you are not allowed to vote");
            }
            else
            {
                Console.WriteLine("you are elgible to vote");
            }

            //if else if ladder in C#
            if(age < 13){
                Console.WriteLine("You are a child");
            }
            else if(age >= 13 && age < 20){
                Console.WriteLine("You are a teenager"); 
            }
            else{
                Console.WriteLine("You are an adult");
            }

            //For loop in C#
            Console.WriteLine("For loop from 1 to 5:");
            for(int i = 1; i <= 5; i++)
            {
                Console.WriteLine("" + i);
            }

            //while loop in C# 
            int j = 1;
            Console.WriteLine("While loop from 1 to 5:");
            while(j <= 5)
            {
                Console.WriteLine(" " + j);
                j++;
            }

            //do while loop in C#
            int k = 1;
            Console.WriteLine("Do-While loop from 1 to 5:");
            do
            {
                Console.WriteLine(" " + k);
                k++;    
            } while (k <= 5);

            //Switch case in C#
            Console.WriteLine("Enter a day number");
            int day = Convert.ToInt32(Console.ReadLine());
            switch(day)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday"); 
                    break;
                Default:
                    Console.WriteLine("Invalid day number");
                    break;
            }        

            Greet();
            int sum = Add(5, 10);
            Console.WriteLine("Sum from Add function: " + sum);
            

            //Object Oriented Programming in C#
            DemoApp.Player player1 = new DemoApp.Player();  //Creating an object of Player class
            Console.WriteLine("Player Name: " + player1.Name);
            Console.WriteLine("Player Level: " + player1.Level);
            Console.WriteLine("Player Health: " + player1.Health);

            player1.setHealth(80);
            Console.WriteLine("Player Health after setHealth: " + player1.Health);

            //Access Modifiers in C# - public, private, protected, internal 
            //public - accessible from anywhere
            //private - accessible only within the class
            //protected - accessible within the class and its derived classes
            //internal - accessible within the same assembly (assembly = project)

            //Array in C#
            int[] numbers = new int[5]; //declaration of array
            numbers[0] = 10; //initialization
            //taking input for array
            Console.WriteLine("Enter 5 numbers:");
            for(int i = 0; i < 5; i++)
            {
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            //printing array elements
            Console.WriteLine("You entered:");
            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine(numbers[i]);
            }   

           
             


            Console.ReadLine(); // This line keeps the console window open until we press Enter
        }
    }
}