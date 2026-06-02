using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class LerValores
    {
        public void LerCemValores()
        {
            int[] valores = new int[100];

            for (int i = 0; i < valores.Length; i++)
            {

                Console.WriteLine($"Digite o {i+1} valor: ");
                valores[i]=int.Parse(Console.ReadLine());  
            }
            int maiorNumero=valores.Max();
            int numeroProcurado = maiorNumero;
            int posicao = Array.IndexOf(valores, numeroProcurado);
            Console.WriteLine($"Maior:{maiorNumero} posição: {posicao}");
            
        }
    }

}