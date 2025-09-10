// See https://aka.ms/new-console-template for more information
using Revisao06IPOO;

//CLASSE DO CLIENTE :
Cliente objdados1 = new Cliente();
objdados1.Nome = "Leandro";
objdados1.Sexo = 'M';
objdados1.Cpf = "452.487.987.68";
objdados1.Endereco = "Av Itavuvu 205";
objdados1.Codigo = 458254;

//CLASSE DA CONTA DO CLIENTE:
Conta objdados2 = new Conta();
objdados2.Saldo = 1.548;
objdados2.Tipo = "Corrente";
objdados2.Numero = 25850;
objdados2.Data = new DateTime(2024, 05, 19);
objdados2.Limite = 5.000;

//CLASSE CARTÃO DE CREDITO:
CartãoCredito objdados3 = new CartãoCredito();
objdados3.CartaoCredito = "Cartão Santander";
objdados3.Senha = 134679;
objdados3.Limite = 10.000;
objdados3.DataVencimento = new DateTime(10);
objdados3.DigitoVerificador = 56;

//CLASSE FUNCIONARIO:
Funcionario objdados4 = new Funcionario();
objdados4.Nome = "Roberta";
objdados4.Cargo = "Gerente";
objdados4.DataAdmissao = new DateTime(2019, 05, 28);
objdados4.NumeroRegistro = 489878;
objdados4.Setor = "Contabilidade";

//CLASSE AGENCIA:
Agencia objdados5 = new Agencia();
objdados5.Codigo = 467913;
objdados5.Endereco = "Av VX de Março, N 57";
objdados5.Telefone = "0800-48764";

//CLASSE EMPRESTIMO:
Emprestimo objdados6 = new Emprestimo();
objdados6.Valor = 50.000;
objdados6.Parcela = 38;
objdados6.Juros = 6.5;
objdados6.TipoEmprestimo = "Garantia (Automovel)";

objdados1.ImprimirDados1();
objdados2.ImprimirDados2();
objdados3.ImprimirDados3();
objdados4.ImprimirDados4();
objdados5.ImprimirDados5();
objdados6.ImprimirDados6();