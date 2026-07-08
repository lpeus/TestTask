using System;
//using System.Collections.Generic; 
using System.Linq;
//using System.Text; 
//using System.Threading.Tasks; 
//using Library; 


namespace Library
{
    public class ZadanieOne
    {
        public void One()
        {
            Console.Write("Введите число N: ");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n < 1)
            {
                Console.WriteLine("Вы ввели некорректное число.");
                return;
            }
            Console.WriteLine(string.Join(", ", Enumerable.Range(1, n)));
            /* int n = int.Parse(Console.ReadLine());
            string result = string.Join(", ", Enumerable.Range(1, n));
            Console.WriteLine(result); */
        }
    }
    public class ZadanieTwo
    {
        public static void Two()
        {
            Console.Write("Введите нечетное число N: ");
            //int n = int.Parse(Console.ReadLine());
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n < 1)
            {
                Console.WriteLine("Вы ввели некорректное число.");
                return;
            }

            if (n % 2 == 0) // If N is an even number, exit the function.
            {
                Console.WriteLine("Вы ввели четное N.");
                return;
            }

            //double enter = n / 2 + 1;
            int enter = n / 2;
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < n; col++)
                {
                    Console.Write(row == enter && col == enter ? " " : "#");
                
                    /* if (row == enter && col == enter) Console.Write(" ");
                    else
                    {
                        Console.Write("#");
                    }*/         
                }
                Console.WriteLine();
            }
        }
    }

}
class Program
{
    static void Main(string[] args)
    {
        var a = new Library.ZadanieOne();
        a.One();

        Library.ZadanieTwo.Two();
    }
}