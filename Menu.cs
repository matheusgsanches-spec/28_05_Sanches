using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class Menu : EntradaDeVeiculos
    {
        public override void SalvarVeiculo(string modelo, string placa, int horarioDeEntrada)
        {
            Console.WriteLine($"Veiculo de modelo: {modelo} com placa:{placa} estacionou as: {horarioDeEntrada}");
        }
        public void EncontrarVeiculo(string modelo, string placa, int horarioDeEntrada)
        {
            Console.WriteLine($"Veiculo de modelo: {modelo} com placa:{placa} estacionou as: {horarioDeEntrada}");
        }
    }
}