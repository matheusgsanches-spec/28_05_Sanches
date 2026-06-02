using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public abstract class Veiculo
    {
        public String Marca { get; set; }
        public String Modelo { get; set; }
        public int VelocidadeAtual { get; set; }

        public virtual void Acelerar(int qtd)
        {
            VelocidadeAtual+=qtd;
        }
        public virtual void Freiar(int qtd)
        {
            VelocidadeAtual-=qtd;
        }
    }
}