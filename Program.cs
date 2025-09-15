using System.Globalization;
using ModeloProduto;
using Newtonsoft.Json;



string caminhoArquivo = File.ReadAllText("Arquivos/produto.json");

List<Produto> produtos = JsonConvert.DeserializeObject<List<Produto>>(caminhoArquivo)!;

foreach (var produto in produtos)
{
    Console.WriteLine($"ID: {produto.Id}");
    Console.WriteLine($"Nome: {produto.Nome}");
    Console.WriteLine($"Descrição: {produto.Descricao}");
    Console.WriteLine($"Valor: {produto.Valor.ToString("C", new CultureInfo("pt-BR"))}");
    Console.WriteLine($"Quantidade: {produto.Quantidade}");
    Console.WriteLine("------------------------------");
}