using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Multithreading_NumbersAlphabets
{
    class Program
    {
        static void PrintNumbers()
        {
            for(int i =1; i<=5; i++)
            {
                Console.WriteLine("[Thread 1] Number: " + i);
                Thread.Sleep(500);
            }
        }

        static void PrintAlphabets()
        {
            for(char z='A'; z<='E'; z++)
            {
                Console.WriteLine("[Thread 2] Alphabet: " + z);
                Thread.Sleep(500);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Main thread started!");

            //creating thread objects
            Thread t1 = new Thread(PrintNumbers);
            Thread t2 = new Thread(PrintAlphabets);

            //starting the threads
            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("\nMain thread ended here!");
            Console.ReadLine();

        }
    }
}
