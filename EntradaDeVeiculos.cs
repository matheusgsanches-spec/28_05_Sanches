using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public class EntradaDeVeiculos
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public int HoraDeEntrada { get; set; }
        public EntradaDeVeiculos(string placa, string modelo, int horaDeEntrada)
        {
            Placa = placa.ToUpper(); 
            Modelo = modelo;
            HoraDeEntrada = horaDeEntrada;
        }
    }

}