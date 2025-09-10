using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revisao06IPOO
{
    public class Cliente
    {
        public int Codigo { get; set; }
        public string Nome { get; set; }
        public char Sexo { get; set; }
        public string Cpf { get; set; }
        public string Endereco { get; set; }

        public void ImprimirDados1()
        {
            Console.WriteLine("===========DADOS DO CLIENTE============");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Sexo: {Sexo}");
            Console.WriteLine($"CPF: {Cpf}");
            Console.WriteLine($"Endereço: {Endereco}");
            Console.WriteLine($"Codigo: {Codigo}");
            Console.WriteLine("=======================================");
            Console.WriteLine("");
        }
    }
}
