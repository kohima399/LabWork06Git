using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите значения параметра x = ");
            double x = Convert.ToDouble(Console.ReadLine());
            double c = (Math.Sin(x) - Math.Cos(x)) / 5;
        }
    }
}
