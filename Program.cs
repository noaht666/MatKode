using System;

namespace ConsoleApp4
{
    internal class Program
    {   
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] array = new int[20];
            int v;
            string tekst = "";
            for (int x = 0; x <= 4; x++)
            {
                for (int i = 0; i < 20; i++)
                {
                    v = rnd.Next(0, 11);
                    array[i] += v;
                }
                tekst = string.Join(", ", array);
                Console.WriteLine("{" + string.Join(", ", array) + "}");
                Console.WriteLine();
                array = new int[20];
            }
            Console.ReadKey();
        }
    }
}
