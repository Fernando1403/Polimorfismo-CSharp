//Pedindo informacoes
using Polimorfismo.model;
using System.Globalization;

Console.WriteLine("Digite o nome: ");
string nome = Console.ReadLine();

Console.WriteLine("Digite o cpf: ");
string cpf = Console.ReadLine();

Console.WriteLine("Digite o celular: ");
string celular = Console.ReadLine();

Console.WriteLine("Digite a data da ultima compra: (dd/mm/yyyy");
string inputData = Console.ReadLine();

if (DateOnly.TryParseExact(inputData, 
                            "dd/MM/yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateOnly dataUltCompra))
{
    Cliente cli = new Cliente();
    cli.Cadastrar(nome, cpf, celular, dataUltCompra);
    Console.WriteLine(cli.ExibirInformacoes);
}

/*Pessoa p = new Pessoa();
p.Cadastrar(nome, cpf, celular);

Console.WriteLine(p.ExibirInformacoes());*/