using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Members
{
    internal class Program
    {
        static void Main(string[] args)
        {// Call the static methods of the Calculate class
            Console.WriteLine(Calculate.Add(5, 10));
            Console.WriteLine(Calculate.Sub(5, 10));
            Console.WriteLine(Calculate.Moltiply(5, 10));
            Console.WriteLine(Calculate.Div(5, 10));

            // Store the result of the addition in the static variable
            Calculate.result = Calculate.Add(5, 10);
            Console.WriteLine(Calculate.result);
        }       





    }

}