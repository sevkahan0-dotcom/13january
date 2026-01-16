using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13january
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            try
            {
                Console.WriteLine("Введите целое число: ");
                int a = int.Parse(Console.ReadLine());
                
            }
            catch(FormatException) 
            {
             Console.WriteLine("Ошибка: нужно вводить только числа!");
            }
        }
    }
}
