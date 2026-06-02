using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_28._05._2026
{
    public interface Icalculadora
    {
        public string Nome{ get; set; }
        int Somar (int a,int b);
        int Subtrair (int a,int b);
        int Multiplicar (int a,int b);
        int Dividir (int a,int b);
    }
}