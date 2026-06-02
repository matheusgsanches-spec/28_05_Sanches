using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class Alunos
    {
        public Double Nota1 { get; set; }
        public Double Nota2 { get; set; }
        public Double Nota3 { get; set; }
        public void Media(int a, int b, int c)
        {
            int media = a + b + c / 3;

        }

        public void Media(double nota1, double nota2, double nota3)
        {
            Console.WriteLine(" " + (nota1 + nota2 + nota3) / 3);
        }
    }
}