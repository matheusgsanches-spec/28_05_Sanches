using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class Carro : Veiculo, Ibuzina
    {
        public override void Acelerar(int qtd)
        {
            if (qtd < 0 && VelocidadeAtual < 0)
            {
                Console.WriteLine("Carro parado");
            }
            else
            {
                int velocidadeFinal = VelocidadeAtual + qtd;
                Console.WriteLine(velocidadeFinal);
            }


        }
        public override void Freiar(int qtd)
        {
            if (qtd < 0 && VelocidadeAtual < 0)
            {
                Console.WriteLine("Carro parado");
            }
            else
            {
                int velocidadeFinal = VelocidadeAtual - qtd;
                Console.WriteLine(velocidadeFinal);
            }
        }
        public  void Buzinar()
        {
            Console.WriteLine("bibi");
        }
    }
}