using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revisao06IPOO
{
    public class Conta
    {
        public double Saldo { get; set; }
        public string Tipo { get; set; }
        public int Numero { get; set; }
        public DateTime Data { get; set; }
        public double Limite { get; set; }

        public void ImprimirDados2()
        {
            Console.WriteLine("============DADOS DA CONTA=============");
            Console.WriteLine($"Saldo: {Saldo}");
            Console.WriteLine($"Conta Corrente: {Tipo}");
            Console.WriteLine($"Numero: {Numero}");
            Console.WriteLine($"Data: {Data}");
            Console.WriteLine($"Limite da conta: {Limite}");
            Console.WriteLine("=======================================");
            Console.WriteLine("");
        }
    
}
}
