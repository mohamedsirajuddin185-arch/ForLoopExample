using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace ForLoopExample
{
    class Program
    {
        static void Main(String[] args)
        {
            for (int i = 1; i <= 5; i++)
            {
                char ch = 'A';
                for (int j = 1; j <= 6-i; j++)
                {
                    if (j % 2 !=0)
                    Console.WriteLine(ch + " ");
                    else
                    {
                        Console.WriteLine((Char)(ch + 32) + " ");
                        ch++;
                    }
                }
                Console.WriteLine();
            }
        }
    }
}