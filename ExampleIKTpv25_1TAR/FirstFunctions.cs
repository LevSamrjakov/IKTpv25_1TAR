using System;
using System.Collections.Generic;
using System.Text;

namespace ExampleIKTpv25_1TAR
{
    public class FirstFunctions
    {
        public static string Juku(string Name = "Juku")
        {
            string Response = "";
            string Answer = "";
            int Age = 0;
            string Ticket = "";

            Console.WriteLine(Name);

            if (Name.ToLower() == "Juku")
            {
                Console.WriteLine("How old are you?");
                try 
                {
                    Age = int.Parse(Console.ReadLine());
                    if (Age > 0 && Age < 100)
                    {
                        if (Age < 6)
                        {
                            Ticket = "You get cinema ticket for free!";
                        }
                        else if (Age >= 6 && Age < 14)
                        {
                            Ticket = "You get a child ticket!";
                        }
                        else if (Age >= 14 && Age < 65)
                        {
                            Ticket = "You get a normal ticket!";
                        }
                        else if (Age >= 65)
                        {
                            Ticket = "You get a discount ticket!";
                        }
                        else
                        {
                            Ticket = "You don't get a ticket! Age must be between >0 and <100!";
                        }
                    }
                    else
                    {
                        Console.WriteLine("Age needs positive number and it must be below 100");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                    Response = "Let's go to the cinema";
            }
            else
            {
                Response = "Nothing happens. (Name is does not equals Juku)";
            }

            Console.WriteLine($"Hello {Name}, {Response}");
            return Answer;
        }
    }
}
