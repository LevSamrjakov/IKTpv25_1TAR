using System;
using System.Collections.Generic;
using System.Text;

namespace ExampleIKTpv25_1TAR
{
    public class ExampleClass
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; //Allows usage of special symbols like Ö, Ä, Ü, Õ, Ž, Š.

            Console.WriteLine("New example!"); //Writes a new line

            //Console.BackgroundColor = ConsoleColor.Green; //Makes background the color of your choice
            //Console.ForegroundColor = ConsoleColor.Blue; //Makes letters the color of your choice

            string Text = "Welcome to the land of C#!";
            Console.WriteLine($"The text says: {Text}");
            Console.WriteLine("The text says: {0}", Text);

            Console.WriteLine("What's your name?");
            string Name = Console.ReadLine();
            Console.WriteLine("How old are you?");

            try //Runs the following commands until meets an error.
            {
                int Age = int.Parse(Console.ReadLine()); //Converts to int
                Console.WriteLine($"Hello {Name}. You are {Age} years old.");
            }
            catch (Exception e) //When it meets an error, shows what's wrong in Console and goes to complete the rest of code outside of try catch.
            {
                Console.WriteLine(e);
            }

            try
            {
                Console.WriteLine("Number 1:");
                float a = float.Parse(Console.ReadLine());
                Console.WriteLine("Number 2:");
                float b = float.Parse(Console.ReadLine());
                float Answer = ExampleFunctions.Sum(a, b); //Uses another class
                Console.WriteLine($"The sum of {a} and {b} equals {Answer}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            Random Rnd = new Random();
            int RandomNum = Rnd.Next(1, 24);

            Console.WriteLine(ExampleFunctions.MonthName(RandomNum));
            RandomNum = Rnd.Next(1, 24);

            Text = ExampleFunctions.MonthName(RandomNum);
            Console.WriteLine(Text);

            //Juku and Cinema
            Console.WriteLine(FirstFunctions.Juku());
            Console.WriteLine(FirstFunctions.Juku(Name));
            Console.WriteLine(FirstFunctions.Juku("Python"));
        }
    }
}
