using System;
using System.Diagnostics.CodeAnalysis;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 задание\n");

            int sum;
            int a = 0;
            int b = 1;

            for (int i = 1; i < 5; i++)
            {
                Console.WriteLine(a);
                Console.WriteLine(b);
                sum = a + b;
                a = sum;
                b = a + b;
            }

            Console.WriteLine("\n2 задание\n");

            int[] array = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 2 == 0)
                {
                    Console.WriteLine(array[i]);
                }
                else
                {
                    continue;
                }
            }

            Console.WriteLine("\n3 задание\n");
            
            for (int i = 1; i <= 5; i++)
            {
                
                for (int j = 1; j <= 5; j++)
                {
                    Console.WriteLine($"{i} * {j} =  {i * j}");
                }
            }

            Console.WriteLine("\n4 задание\n");

            string password = "qwerty";

            Console.WriteLine("Enter the password");

            if (Console.ReadLine() != password)
            {
                do
                {
                    Console.WriteLine("Wrong password");
                }
                while (Console.ReadLine() != password);
            }  
            Console.WriteLine("Correct password");
        }   
    }
}