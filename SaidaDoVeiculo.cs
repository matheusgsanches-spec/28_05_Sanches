using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class SaidaDoVeiculo 
    {
        public string Placa { get; set; }

        public void EncontrarVeiculo(string modelo, string placa, int horarioDeEntrada)
        {
            Console.WriteLine($"Veiculo de modelo: {modelo} com placa:{placa} estacionou as: {horarioDeEntrada}");
        }
        public void CalcularValorTotal(int horarioDeEntrada)
        {
            int taxaEstacionamento1 = 10;
            int taxaEstacionamento2 = 20;
            int taxaEstacionamento3 = 30;
            if (horarioDeEntrada > 0 && horarioDeEntrada < 60)
            {
                Console.WriteLine($"Valor total a pagar:{taxaEstacionamento1}");
            }
            else if(horarioDeEntrada >60 && horarioDeEntrada > 180){
                Console.WriteLine($"Valor total a pagar:{taxaEstacionamento2}");
            }
            else
            {
                Console.WriteLine($"Valor total a pagar:{taxaEstacionamento3}");
            }
        }
        public void LiberarVaga(int placa)
        {
            Console.WriteLine($"Carro de placa:{placa} liberadao!");
        }
    }
}