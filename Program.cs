using System;

namespace Task1_os
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VirtualDisk disk = new VirtualDisk();

            disk.Initialize("virtualdisk.txt");
            disk.Write("Hello from Fatima!");
            disk.Flush();
            disk.Seek(0);
            disk.Read();
            disk.Close();

            Console.WriteLine("Done!");
        }
    }
}