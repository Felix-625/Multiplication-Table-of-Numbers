using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiplication_Table_of_Numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
         Console.WriteLine("Multiplication Table of Numbers");

         int[] num = new int[3]
                ;
         for(int i = 0; i < 3; i++)
         {
             Console.Write("\nEnter a number:");
             num[i] = int.Parse(Console.ReadLine());

                for(int j = 1; j <= 10; j++)
                {
                    Console.WriteLine($"{num[i]} x {j} = {num[i] * j}");
                }
            }
        }
    }
}
