using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите первое число: ");
                int a = int.Parse(Console.ReadLine());

                Console.WriteLine("Введите второе число: ");
                int b = int.Parse(Console.ReadLine());

                int result = a / b;

                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Делить на ноль нельзя");
            }
            catch (FormatException)
            {
                Console.WriteLine("Неверный формат");
            }
        }

        
    }
}
