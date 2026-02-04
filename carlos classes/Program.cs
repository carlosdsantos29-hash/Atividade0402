using carlos_classes;
using static System.Net.Mime.MediaTypeNames;

internal class Program
{
    private static void Main(string[] args)
    {
        // Cliente
        Cliente cliente = new Cliente
        {
            Nome = "Maria Silva",
            Email = "maria.silva@email.com",
            DataNasc = new DateTime(1990, 5, 20),
            CPF = "12345678901"
        };

       
        Gerente gerente = new Gerente
        {
            Usuario = "CARLOS",
            DateHora = DateTime.Now,
            ChequeEspecial = 2000.00f
        };

        Emprestimo emprestimo1 = new Emprestimo
        {
            Valor = 10000.00f,
            DataJuros = new DateOnly(2024, 7, 15),
            TaxaJuros = 2.0m,
            Parcelas = 24,
            DataContrato = new DateOnly(2024, 6, 1)

        };

        FaturaCartao faturaCartao = new FaturaCartao
        {
            MesRefeicao = "Junho",
            ValorFatura = 2500.75f,
            DataInicial = new DateOnly(2024, 6, 25),
            ValorPago = 1500.00f,
            Status = "Pendente"

        };

        Extrato extrato = new Extrato
        {
            DataInicio = new DateOnly(2024, 5, 1),
            DataFim = new DateOnly(2024, 5, 31),
            ListaTransacoes = new List<string> { "Depósito: R$1000,00", "Saque: R$200,00", "Transferência: R$300,00" },



        };


        Beneficiario beneficiario = new Beneficiario
        {
            Nome = "Carlos Beneficiário",
            Banco = "Banco Exemplo",
            Agencia = "1234",
            DataSupervisao = new DateOnly(2024, 6, 1)
        };


        Conta conta = new Conta
        {
            Numero = 12345,
            Agencia = "5678",
            Saldo = 1500.50f,
            TipoConta = "Corrente"
        };

        Emprestimo emprestimo = new Emprestimo
        {
            Valor = 5000.00f,
            DataJuros = new DateOnly(2024, 6, 10),
            TaxaJuros = 1.5m,
            Parcelas = 12,
            DataContrato = new DateOnly(2024, 6, 1)
        };

        Console.WriteLine("Todos os objetos das classes do projeto foram instanciados com valores genéricos.");
    }
}

