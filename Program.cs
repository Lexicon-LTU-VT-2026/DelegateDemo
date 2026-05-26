
using System;

namespace DelegateDemo
{
    /// <summary>
    /// Skapa en metod som tar ett heltal och en delegat som bestämmer hur 
    /// talet ska behandlas. Testa metoden med minst två olika beräkningar. 
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Apply(10, x => x * 2));   // 20
            Console.WriteLine(Apply(10, x => x + 5));   // 15
            Console.WriteLine(Apply(10, x => x * x));   // 100

            // Generisk version
            Console.WriteLine($"\nGenerisk version");
            Console.WriteLine(ApplyGen(5, x => x * 2));      // 10
            Console.WriteLine(ApplyGen(10, x => x + 3));     // 13
            Console.WriteLine(ApplyGen("hej", s => s + "!")); // hej!
        }

        // Func<int, int> är en delegat som tar ett int och returnerar ett int
        // x ==> x * 2, är en lambda som passar in i delegaten
        // Samma metod kan nu användas för flera olika beteenden.
        //static int Apply(int value, Func<int, int> Calculation)
        static int Apply(int value, Func<int, int> Calculation)
        {
            // Kör delegaten och returnera resultatet.
            return Calculation.Invoke(value);
        }

        // Generisk version
        static T ApplyGen<T>(T value, Func<T, T> calculation)
        {
            return calculation.Invoke(value);
        }
    }
}