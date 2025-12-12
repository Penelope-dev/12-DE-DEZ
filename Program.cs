// LOOP - C#

// 01. 

// int numero = 1;

// while (numero != 0)
// {
//     Console.WriteLine("digite o primeiro numero");
//     int n1 = int.Parse(Console.ReadLine());

//     Console.WriteLine("digite o segundo numero");
//     int n2 = int.Parse(Console.ReadLine());

//     int soma = n1 + n2;

//         Console.WriteLine("nenhum numero foi digitado");

//         Console.WriteLine($"A soma dos numeros é {soma}");
// }

// ----------------------------------------------------------------

// 02. 

// string senha = "";

// while (senha != "1234")
// {
//     Console.WriteLine("digite sua senha: ");
//     senha = Console.ReadLine();

//     if (senha != "1234")
//     {
//         Console.WriteLine("senha incorreta!");
//     }
// }

// Console.WriteLine("bem-vindo!");

// ----------------------------------------------------------------

// 03. 

// int num = 50;

// while (num >= 0)
// {
//     Console.WriteLine(num);
//     num--;
// }

// ----------------------------------------------------------------


// ARRAY C#

// 04. 

// Console.WriteLine("quantos alunos há na sala?");
// int alunos = int.Parse(Console.ReadLine());

// double[] notas = new double[alunos];

// for (int i = 0; i < alunos; i++)
// {
//     Console.WriteLine($"Digite a {i + 1}ª nota: ");
//     notas[i] = double.Parse(Console.ReadLine());
// }

// Console.WriteLine("Notas que foram digitadas: ");
// for (int i = 0; i < notas.Length; i++)
// {
//     Console.WriteLine($"Aluno {i + 1}: {notas[i]}");
// }

// double maiorNota = notas[0];
// double menorNota = notas[0];
// double somaNota = 0;


// for (int i = 0; i < alunos; i++)
// {
//     if (notas[i] > maiorNota)
//     {
//         maiorNota = notas[i];
//     }

//     if (notas[i] < menorNota)
//     {
//         menorNota = notas[i];
//     }

//     somaNota += notas[i];
// }

// double media = somaNota / alunos;

// double acimadaMedia = 0;

// for (int i = 0; i < alunos; i++)
// {
//     if (notas[i] > media)
//     {
//         acimadaMedia++;
//     }
// }

// Console.WriteLine("resultados finais: ");
// Console.WriteLine($"maior nota: {maiorNota}");
// Console.WriteLine($"menor nota: {menorNota}");
// Console.WriteLine($"media da turma: {media}");
// Console.WriteLine($"acima da media: {acimadaMedia}");

// ----------------------------------------------------------------

// HTML, CSS E JAVASCRIPT - esta questao teve pesquisa!

// 05. 

// ----------------------------------------------------------------

// 06. Classe e Lista em C# - ajuda com pesquisa
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Produto> produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "Camiseta", Preco = 50, Estoque = 10 },
            new Produto { Id = 2, Nome = "Calça", Preco = 120, Estoque = 5 },
            new Produto { Id = 3, Nome = "Sapato", Preco = 200, Estoque = 8 }
        };

        int opcao = 0;

        while (opcao != 6)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1 - Listar produtos");
            Console.WriteLine("2 - Adicionar produto");
            Console.WriteLine("3 - Buscar por nome");
            Console.WriteLine("4 - Aumentar estoque");
            Console.WriteLine("5 - Diminuir estoque");
            Console.WriteLine("6 - Sair");
            Console.Write("Escolha: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    foreach (var p in produtos)
                    {
                        p.ExibirInformacoes();
                    }
                    break;

                case 2:
                    Produto novo = new Produto();

                    Console.Write("ID: ");
                    novo.Id = int.Parse(Console.ReadLine());

                    Console.Write("Nome: ");
                    novo.Nome = Console.ReadLine();

                    Console.Write("Preço: ");
                    novo.Preco = double.Parse(Console.ReadLine());

                    Console.Write("Estoque: ");
                    novo.Estoque = int.Parse(Console.ReadLine());

                    produtos.Add(novo);

                    Console.WriteLine("Produto adicionado!");
                    break;

                case 3:
                    Console.Write("Digite o nome para buscar: ");
                    string busca = Console.ReadLine().ToLower();

                    foreach (var p in produtos)
                    {
                        if (p.Nome.ToLower().Contains(busca))
                        {
                            p.ExibirInformacoes();
                        }
                    }
                    break;

                case 4:
                    Console.Write("Informe o ID: ");
                    int idAumentar = int.Parse(Console.ReadLine());

                    Console.Write("Quantidade: ");
                    int qtdAdd = int.Parse(Console.ReadLine());

                    foreach (var p in produtos)
                    {
                        if (p.Id == idAumentar)
                        {
                            p.AdicionarEstoque(qtdAdd);
                            Console.WriteLine("Estoque atualizado!");
                        }
                    }
                    break;

                case 5:
                    Console.Write("Informe o ID: ");
                    int idDiminuir = int.Parse(Console.ReadLine());

                    Console.Write("Quantidade: ");
                    int qtdRem = int.Parse(Console.ReadLine());

                    foreach (var p in produtos)
                    {
                        if (p.Id == idDiminuir)
                        {
                            p.RemoverEstoque(qtdRem);
                        }
                    }
                    break;

                case 6:
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}
