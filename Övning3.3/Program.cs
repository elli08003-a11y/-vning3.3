using System;
namespace Övning3_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många hela timmar kommer du att hyra bil för");
            int x = int.Parse(Console.ReadLine());
            int y = x * 80;
            if (y > 950)
                Console.WriteLine("Du har uppnåt den maximala avgiftnaden. Du kan inte köra så länge");
            else
                Console.WriteLine("Det kommer att bli " + y + "kr");
        }
    }
}
