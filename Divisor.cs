using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class Divisor
    {
        public Double Nota1 { get; set; }
        public Double Nota2 { get; set; }
        public void Dividir(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Conta nao é possivel");
            }
            else
            {
                double resultado = a / b;

                Console.WriteLine($"{resultado:F1}");
            }
        }
    }


}