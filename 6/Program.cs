using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] mii = new int[5];
            int i = 0;

            while (i < 5)
            {
                try
                {
                    mii[i] = int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Неверный формат вводимых данных");
                    Console.WriteLine("Введите элеменет снова");
                    i--;
                }
                i++;
            }
        }
    }
}