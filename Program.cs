using System;
using System.Collections.Generic;
using System.Linq;

//Software para cadastrar filmes e séries
//List<string> filmes = new List<string>();
Dictionary<string, (string genero, List<int> notas)> filmes
    = new Dictionary<string, (string, List<int>)>();
void BoasVindas()
{
    Console.WriteLine(@"
╭━━━┳━━┳━╮╱╭┳━━━┳━━━━┳━━━┳━━━┳━━━┳╮╭━╮
┃╭━╮┣┫┣┫┃╰╮┃┃╭━━┫╭╮╭╮┃╭━╮┃╭━╮┃╭━╮┃┃┃╭╯
┃┃╱╰╯┃┃┃╭╮╰╯┃╰━━╋╯┃┃╰┫╰━╯┃┃╱┃┃┃╱╰┫╰╯╯
┃┃╱╭╮┃┃┃┃╰╮┃┃╭━━╯╱┃┃╱┃╭╮╭┫╰━╯┃┃╱╭┫╭╮┃
┃╰━╯┣┫┣┫┃╱┃┃┃╰━━╮╱┃┃╱┃┃┃╰┫╭━╮┃╰━╯┃┃┃╰╮
╰━━━┻━━┻╯╱╰━┻━━━╯╱╰╯╱╰╯╰━┻╯╱╰┻━━━┻╯╰━╯");
    Console.WriteLine("Bem-vindo ao cadastro de filmes e séries!");
    Console.WriteLine("=========================================");
}

void Menu()
{
    Console.WriteLine("Escolha uma opção:");
    Console.WriteLine("1 - Para registrar um filme");
    Console.WriteLine("2 - Para listar filmes");
    Console.WriteLine("3 - Para avaliar um filme");
    Console.WriteLine("4 - Para exibir a média das avaliações");
    Console.WriteLine("0 - Sair");
    Console.Write("\nDigite a opção desejada: ");
    string opcao = Console.ReadLine() ?? "0";
    if (!int.TryParse(opcao, out int opcaoEscolhida))
    {
        Console.WriteLine("Opção inválida. Tente novamente.");
        Menu();
        return;
    }

    switch (opcaoEscolhida)
    {
        case 1:
            RegistrarFilme();
            break;
        case 2:
            ExibirFilmes();
            break;
        case 3:
            AvaliarFilme();
            break;
        case 4:
            ExibirMedia();
            break;
        case 0:
            Console.WriteLine("Saindo...");
            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            Menu();
            break;
    }
}

void RegistrarFilme()
{
    Console.Write("Digite o nome do filme: ");
    string nomeFilme = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nomeFilme))
    {
        Console.WriteLine("Nome inválido.");
        Menu();
        return;
    }

    if (filmes.ContainsKey(nomeFilme))
    {
        Console.WriteLine("Filme já cadastrado.");
        Menu();
        return;
    }

    Console.Write("Digite o gênero do filme: ");
    string generoFilme = Console.ReadLine() ?? "";

    // Agora armazenamos o gênero + lista de notas
    filmes.Add(nomeFilme, (generoFilme, new List<int>()));

    Console.WriteLine("Filme cadastrado com sucesso!");
    Menu();
}

void ExibirFilmes()
{
    Console.WriteLine("Filmes cadastrados:");
    Console.WriteLine("=====================");

    foreach (var kv in filmes)
    {
        string nome = kv.Key;
        string genero = kv.Value.genero;

        Console.WriteLine($"Nome do Filme: {nome} - Gênero: {genero}");
    }

    Menu();
}

void AvaliarFilme()
{
    if (filmes.Count == 0)
    {
        Console.WriteLine("Nenhum filme cadastrado.");
        Menu();
        return;
    }

    Console.WriteLine("Qual filme deseja avaliar? Informe o número:");
    for (int i = 0; i < filmes.Count; i++)
    {
        Console.WriteLine($"{i + 1} - {filmes.Keys.ElementAt(i)}");
    }

    if (!int.TryParse(Console.ReadLine(), out int escolha) || escolha < 1 || escolha > filmes.Count)
    {
        Console.WriteLine("Escolha inválida.");
        Menu();
        return;
    }

    Console.Write("Digite a nota (0-10): ");
    if (!int.TryParse(Console.ReadLine(), out int avaliacao) || avaliacao < 0 || avaliacao > 10)
    {
        Console.WriteLine("Avaliação inválida.");
        Menu();
        return;
    }

    // Descobre a chave do filme escolhido
    var chave = filmes.Keys.ElementAt(escolha - 1);

    // Pega a tupla atual
    var dados = filmes[chave];

    // Adiciona a nota na lista de notas
    dados.notas.Add(avaliacao);

    // Reatribui ao dicionário (necessário para atualizar a tupla)
    filmes[chave] = dados;

    Console.WriteLine("Avaliação registrada.");
    Menu();
}

void ExibirMedia()
{
    if (filmes.Count == 0)
    {
        Console.WriteLine("Nenhum filme cadastrado.");
        Menu();
        return;
    }

    Console.WriteLine("Médias de avaliações:");
    Console.WriteLine("=====================");

    foreach (var kv in filmes)
    {
        var notas = kv.Value.notas;
        double media = notas.Count == 0 ? 0 : notas.Average();

        Console.WriteLine($"{kv.Key} - Média: {media:F1} ({notas.Count} avaliações)");
    }

    Menu();
}

BoasVindas();
Menu();