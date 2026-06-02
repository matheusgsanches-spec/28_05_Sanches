using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public abstract class Smartphone
    {
        public string Numero { get; set; }
        private string Modelo { get; set; }
        private string Imei { get; set; }
        private int Memoria { get; set; }
        public abstract void InstalarAplicativo(string nome);
        public virtual void Ligar()
        {
            Console.WriteLine("Ligando...");
        }
        public virtual void ReceberLicacao()
        {
            Console.WriteLine("Recebendo ligação...");
        }

    }
}