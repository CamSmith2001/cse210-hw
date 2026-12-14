using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
    //     Console.Write("3...");

    //     Thread.Sleep(1000);

    //     Console.Write("\b \b \b \b \b \b \b \b \b \b");
    //     Console.Write("2...");

    //     Thread.Sleep(1000);

    //     Console.Write("\b \b \b \b \b \b \b \b");
    //     Console.Write("1...");

    //     Thread.Sleep(1000);
    
        int duration = 10;
        int stop = 0;
        while (stop != duration)
        {
            stop += 1;

            Console.Write("|");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("/");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("-");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("\\");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("|");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("/");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("-");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("\\");
            Thread.Sleep(250);
            Console.Write("\b \b");

            Console.Write("|");
            Thread.Sleep(250);
            Console.Write("\b \b");
        }
        
    }

    
}