using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revisao06IPOO
{
    public class Agencia
    {
        public int Codigo { get; set; }
        public string Endereco { get; set; }
        public string Telefone { get; set; }

        public void ImprimirDados5()
        {
            Console.WriteLine("==========DADOS DA AGENCIA============");
            Console.WriteLine($"Codigo: {Codigo}");
            Console.WriteLine($"Endereço: {Endereco}");
            Console.WriteLine($"Telefone: {Telefone}");
            Console.WriteLine("=======================================");
            Console.WriteLine("");
        }
    }
}
