using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revisao06IPOO
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public DateTime DataAdmissao { get; set; }
        public int NumeroRegistro { get; set; }
        public String Setor { get; set; }

        public void ImprimirDados4()
        {
            Console.WriteLine("=========DADOS DO FUNCIONARIO=========");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Cargo: {Cargo}");
            Console.WriteLine($"Data de Admissão: {DataAdmissao:d}");
            Console.WriteLine($"Numero de Registro: {NumeroRegistro}");
            Console.WriteLine($"Setor: {Setor}");
            Console.WriteLine("=======================================");
            Console.WriteLine("");
        }
    }
}
