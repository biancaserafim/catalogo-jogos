using System;
using System.IO;

namespace BibliotecaSimples
{
    class Jogo
    {
        public string titulo;
        public string console;
        public int ano;
        public double ranking;
        public Emprestimo emprestimo = new Emprestimo();
    }

    class Program
    {
        static void Main()
        {
            string arquivo = "jogos.txt";
            Jogo[] jogos;

            if (File.Exists(arquivo))
            {
                jogos = CarregarJogos(arquivo);
            }
            else
            {
                Console.Write("Quantos jogos deseja cadastrar? ");
                int n = int.Parse(Console.ReadLine());
                jogos = new Jogo[n];

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"\nJogo {i + 1}:");
                    jogos[i] = new Jogo();
                    Console.Write("Título: ");
                    jogos[i].titulo = Console.ReadLine();
                    Console.Write("Console: ");
                    jogos[i].console = Console.ReadLine();
                    Console.Write("Ano: ");
                    jogos[i].ano = int.Parse(Console.ReadLine());
                    Console.Write("Ranking: ");
                    jogos[i].ranking = double.Parse(Console.ReadLine());
                }
                SalvarJogos(jogos, arquivo);
            }

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1 - Buscar por título");
                Console.WriteLine("2 - Listar por console");
                Console.WriteLine("3 - Emprestar jogo");
                Console.WriteLine("4 - Devolver jogo");
                Console.WriteLine("5 - Listar jogos emprestados");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Título do jogo: ");
                        BuscarPorTitulo(jogos, Console.ReadLine());
                        break;
                    case "2":
                        Console.Write("Console: ");
                        ListarPorConsole(jogos, Console.ReadLine());
                        break;
                    case "3":
                        Console.Write("Título para empréstimo: ");
                        string tEmp = Console.ReadLine();
                        Console.Write("Nome da pessoa: ");
                        string nEmp = Console.ReadLine();
                        EmprestarJogo(jogos, tEmp, nEmp);
                        SalvarJogos(jogos, arquivo);
                        break;
                    case "4":
                        Console.Write("Título para devolução: ");
                        DevolverJogo(jogos, Console.ReadLine());
                        SalvarJogos(jogos, arquivo);
                        break;
                    case "5":
                        ListarEmprestados(jogos);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        static void SalvarJogos(Jogo[] jogos, string arquivo)
        {
            string[] linhas = new string[jogos.Length];
            for (int i = 0; i < jogos.Length; i++)
            {
                linhas[i] = $"{jogos[i].titulo}|{jogos[i].console}|{jogos[i].ano}|{jogos[i].ranking}|{jogos[i].emprestimo.emprestado}|{jogos[i].emprestimo.nomePessoa}|{jogos[i].emprestimo.data}";
            }
            File.WriteAllLines(arquivo, linhas);
        }

        static Jogo[] CarregarJogos(string arquivo)
        {
            string[] linhas = File.ReadAllLines(arquivo);
            Jogo[] jogos = new Jogo[linhas.Length];

            for (int i = 0; i < linhas.Length; i++)
            {
                string[] partes = linhas[i].Split('|');
                jogos[i] = new Jogo
                {
                    titulo = partes[0],
                    console = partes[1],
                    ano = int.Parse(partes[2]),
                    ranking = double.Parse(partes[3]),
                    emprestimo = new Emprestimo()
                    {
                        emprestado = partes[4].Length > 0 ? char.Parse(partes[4]) : 'N',
                        nomePessoa = partes[5],
                        data = partes[6].Length > 0 ? DateTime.Parse(partes[6]) : DateTime.MinValue
                    }
                };
            }

            return jogos;
        }

        static void BuscarPorTitulo(Jogo[] jogos, string titulo)
        {
            bool encontrado = false;
            foreach (var j in jogos)
            {
                if (j.titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                {
                    string status = j.emprestimo.emprestado == 'S'
                        ? $"Emprestado para {j.emprestimo.nomePessoa} em {j.emprestimo.data}"
                        : "Disponível";
                    Console.WriteLine($"{j.titulo} ({j.console}, {j.ano}) - Ranking: {j.ranking} - {status}");
                    encontrado = true;
                }
            }
            if (!encontrado) Console.WriteLine("Jogo não encontrado!");
        }

        static void ListarPorConsole(Jogo[] jogos, string console)
        {
            bool encontrado = false;
            foreach (var j in jogos)
            {
                if (j.console.Equals(console, StringComparison.OrdinalIgnoreCase))
                {
                    string status = j.emprestimo.emprestado == 'S'
                        ? $"Emprestado para {j.emprestimo.nomePessoa} em {j.emprestimo.data}"
                        : "Disponível";
                    Console.WriteLine($"{j.titulo} ({j.console}, {j.ano}) - Ranking: {j.ranking} - {status}");
                    encontrado = true;
                }
            }
            if (!encontrado) Console.WriteLine("Nenhum jogo encontrado para este console!");
        }

        static void EmprestarJogo(Jogo[] jogos, string titulo, string nomePessoa)
        {
            foreach (var j in jogos)
            {
                if (j.titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                {
                    if (j.emprestimo.emprestado == 'N')
                    {
                        j.emprestimo.emprestado = 'S';
                        j.emprestimo.nomePessoa = nomePessoa;
                        j.emprestimo.data = DateTime.Now;
                        Console.WriteLine($"Jogo '{titulo}' emprestado para {nomePessoa}");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Jogo já está emprestado!");
                        return;
                    }
                }
            }
            Console.WriteLine("Jogo não encontrado!");
        }

        static void DevolverJogo(Jogo[] jogos, string titulo)
        {
            foreach (var j in jogos)
            {
                if (j.titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                {
                    if (j.emprestimo.emprestado == 'S')
                    {
                        j.emprestimo.emprestado = 'N';
                        j.emprestimo.nomePessoa = "";
                        j.emprestimo.data = DateTime.MinValue;
                        Console.WriteLine($"Jogo '{titulo}' devolvido!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Jogo não está emprestado!");
                        return;
                    }
                }
            }
            Console.WriteLine("Jogo não encontrado!");
        }

        static void ListarEmprestados(Jogo[] jogos)
        {
            bool encontrado = false;
            foreach (var j in jogos)
            {
                if (j.emprestimo.emprestado == 'S')
                {
                    Console.WriteLine($"{j.titulo} - Emprestado para {j.emprestimo.nomePessoa} em {j.emprestimo.data}");
                    encontrado = true;
                }
            }
            if (!encontrado) Console.WriteLine("Nenhum jogo emprestado!");
        }
    }
}
