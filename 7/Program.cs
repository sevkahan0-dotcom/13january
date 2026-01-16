using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int n = int.Parse(Console.ReadLine());
                int[] miy = new int[n];
                int[] miy1 = new int[n];
                for (int i = 0; i < miy.Length; i++)
                {
                    miy[i] = int.Parse(Console.ReadLine());
                }
                for (int i = 0; i < miy.Length; i++)
                {
                    miy1[i] = int.Parse(Console.ReadLine());
                }
                int[] miy2 = new int[n];
                for (int i = 0; i < miy2.Length; i++)
                {
                    miy2[i] = miy[i] / miy1[i];
                    Console.WriteLine(miy2[i]);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Неверный формат вводимых данных");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Делить на ноль нельзя");
            }
        }
    }
}
