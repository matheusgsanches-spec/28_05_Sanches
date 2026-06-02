using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class Iphone : Smartphone
    {
        public override void InstalarAplicativo(string nome)
        {
            Console.WriteLine($"O aplicativo instalando é:{nome}");
        }
    }
}