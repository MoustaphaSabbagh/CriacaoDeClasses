using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revisao06IPOO
{
    public class Emprestimo
    {
        public double Valor { get; set; }
        public double Juros { get; set; }
        public double Parcela { get; set; }
        public string TipoEmprestimo { get; set; }

        public  void ImprimirDados6()
        {
            Console.WriteLine("=========DADOS DO EMPRESTIMO============");
            Console.WriteLine($"Valor do Emprestimo: {Valor}");
            Console.WriteLine($"Juros: {Juros}");
            Console.WriteLine($"Parcelas: {Parcela}");
            Console.WriteLine($"Tipo de Emprestimo: {TipoEmprestimo}");
            Console.WriteLine("=======================================");
            Console.WriteLine("");
        }
    }
}
