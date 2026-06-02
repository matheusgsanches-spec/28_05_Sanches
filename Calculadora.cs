using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class Calculadora
    {
        public int Nome {get; set;}
        public int Dividir(int a,int b)
        {
            return a/b;
        }
        public int Multiplicar(int a,int b)
        {
            return a*b;
        }
        public int Somar(int a,int b)
        {
            return a+b;
        }
        public int Subtrair(int a,int b)
        {
            return a-b;
        }
    }
}