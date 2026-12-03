using System;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;


public class Program
{

    static void MainThread(object? _obj)
    {
        Console.WriteLine("Hellow Thread");
    }


    static void Main()
    {

        ThreadPool.SetMinThreads(1,1);
        ThreadPool.SetMaxThreads(5, 5);

        for(int i = 0; i < 5; ++i)
        ThreadPool.QueueUserWorkItem((obj) => { while (true) { } });

     
        ThreadPool.QueueUserWorkItem(MainThread);

        Console.WriteLine("Server Core");

        Console.ReadLine(); // 엔터를 누를 때까지 Main()을 유지


    }




}