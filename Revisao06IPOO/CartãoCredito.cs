using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revisao06IPOO
{
    public class CartãoCredito
    {
        public string CartaoCredito { get; set; }
        public int Senha { get; set; }
        public double Limite { get; set; }
        public DateTime DataVencimento { get; set; }
        public int DigitoVerificador { get; set; }

        public void ImprimirDados3()
        {
            Console.WriteLine("=========DADOS DO CARTÃO DE CREDITO=======");
            Console.WriteLine($"Cartão de Credito{CartaoCredito}");
            Console.WriteLine($"Senha: {Senha}");
            Console.WriteLine($"Limite: {Limite}");
            Console.WriteLine($"Data de Vencimento: {DataVencimento:dd}");
            Console.WriteLine($"Digito Verificador{DigitoVerificador}");
            Console.WriteLine("==========================================");
            Console.WriteLine("");
        }
    }
}
