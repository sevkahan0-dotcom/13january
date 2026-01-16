using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int n = int.Parse(Console.ReadLine());
                int[] mii = new int[n];
                int sum = 0;

                for (int i = 0; i < n; i++)
                {
                    mii[i] = int.Parse(Console.ReadLine());
                    sum += mii[i];
                }
                Console.WriteLine(sum);
            }
            catch (FormatException)
            {
                Console.WriteLine("Неверный формат вводимых данных");
            }
        }
    }
}
