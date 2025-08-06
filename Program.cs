using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5._2._3
{
    internal class Program
    {
        static void PrintNumbers(int x)
        {

            if (x < 1)
            {
                return;
            }

            //print the current number 
            Console.Write(x + " ");


            // using recursion 

            PrintNumbers(x - 1);


        }
        static void Main()
        {
            Console.Write("How many numbers to print: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Expected Output:");
            PrintNumbers(n);
        }
    }
}
