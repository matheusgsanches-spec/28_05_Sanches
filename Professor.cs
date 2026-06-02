using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public  class Professor : Pessoa
    {
        public double Salario { get; set; }

        public sealed override void Apresentar(string nome, int idade)
        {
            Console.WriteLine($"Meu nome é:" + nome + "idade:" + idade + "salario:" + Salario);
        }
    }
}