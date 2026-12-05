
using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontos;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }

    public void Iniciar()
    {
        int opcao = 0;

        while (opcao != 8)
        {
            Console.WriteLine("\n===== GERENCIADOR DE METAS ETERNAS =====");
            ExibirInfoJogador();

            Console.WriteLine("\n1. Listar nomes das metas");
            Console.WriteLine("2. Listar detalhes das metas");
            Console.WriteLine("3. Criar nova meta");
            Console.WriteLine("4. Registrar evento");
            Console.WriteLine("5. Salvar metas");
            Console.WriteLine("6. Carregar metas");
            Console.WriteLine("7. Ver pontuação e nível");
            Console.WriteLine("8. Sair");

            Console.Write("\nEscolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Digite uma opção válida.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    ListarNomesDasMetas();
                    break;

                case 2:
                    ListarDetalhesDasMetas();
                    break;

                case 3:
                    CriarMeta();
                    break;

                case 4:
                    RegistrarEvento();
                    break;

                case 5:
                    SalvarMetas();
                    break;

                case 6:
                    CarregarMetas();
                    break;

                case 7:
                    ExibirInfoJogador();
                    break;

                case 8:
                    Console.WriteLine("Obrigado por utilizar o programa!");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    public void ExibirInfoJogador()
    {
        int nivel = (_pontos / 500) + 1;

        Console.WriteLine($"\nPontuação atual: {_pontos}");
        Console.WriteLine($"Nível do jogador: {nivel}");
    }

    public void ListarNomesDasMetas()
    {
        Console.WriteLine("\n===== NOMES DAS METAS =====");

        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].Nome}");
        }
    }

    public void ListarDetalhesDasMetas()
    {
        Console.WriteLine("\n===== DETALHES DAS METAS =====");

        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        foreach (Meta meta in _metas)
        {
            Console.WriteLine(meta.ObterDetalhesEmTexto());
        }
    }

    public void CriarMeta()
    {
        Console.WriteLine("\n===== CRIAR NOVA META =====");

        Console.WriteLine("1. Meta simples");
        Console.WriteLine("2. Meta eterna");
        Console.WriteLine("3. Meta de lista de tarefas");

        Console.Write("Escolha o tipo: ");

        if (!int.TryParse(Console.ReadLine(), out int tipo) ||
            tipo < 1 || tipo > 3)
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        Console.Write("Nome da meta: ");
        string nome = Console.ReadLine() ?? "";

        Console.Write("Descrição: ");
        string descricao = Console.ReadLine() ?? "";

        int pontos = LerInteiro("Pontos por evento: ");

        if (tipo == 1)
        {
            _metas.Add(
                new MetaSimples(nome, descricao, pontos)
            );
        }
        else if (tipo == 2)
        {
            _metas.Add(
                new MetaEterna(nome, descricao, pontos)
            );
        }
        else
        {
            int total = LerInteiro("Quantas vezes deseja concluir? ");
            int bonus = LerInteiro("Qual será o bônus final? ");

            if (total <= 0)
            {
                Console.WriteLine("A quantidade deve ser maior que zero.");
                return;
            }

            _metas.Add(
                new MetaDeListaDeTarefas(
                    nome, descricao, pontos, total, bonus
                )
            );
        }

        Console.WriteLine("Meta criada com sucesso!");
    }

    public void RegistrarEvento()
    {
        ListarDetalhesDasMetas();

        if (_metas.Count == 0)
        {
            return;
        }

        Console.Write("\nDigite o número da meta realizada: ");

        if (!int.TryParse(Console.ReadLine(), out int numero) ||
            numero < 1 || numero > _metas.Count)
        {
            Console.WriteLine("Número inválido.");
            return;
        }

        Meta meta = _metas[numero - 1];

        int pontosGanhos = meta.RegistrarEvento();

        _pontos += pontosGanhos;

        if (pontosGanhos > 0)
        {
            Console.WriteLine($"\nParabéns! Você ganhou {pontosGanhos} pontos.");
        }
        else
        {
            Console.WriteLine("\nEssa meta já foi concluída.");
        }

        ExibirInfoJogador();
    }

    public void SalvarMetas()
    {
        string arquivo = "metas.txt";

        using (StreamWriter escritor = new StreamWriter(arquivo))
        {
            escritor.WriteLine($"PONTOS|{_pontos}");

            foreach (Meta meta in _metas)
            {
                escritor.WriteLine(meta.ObterRepresentacaoEmTexto());
            }
        }

        Console.WriteLine("Metas e pontuação salvas com sucesso!");
    }

    public void CarregarMetas()
    {
        string arquivo = "metas.txt";

        if (!File.Exists(arquivo))
        {
            Console.WriteLine("Arquivo de metas não encontrado.");
            return;
        }

        _metas.Clear();
        _pontos = 0;

        string[] linhas = File.ReadAllLines(arquivo);

        foreach (string linha in linhas)
        {
            string[] partes = linha.Split('|');

            if (partes[0] == "PONTOS")
            {
                _pontos = int.Parse(partes[1]);
            }
            else if (partes[0] == "Simples")
            {
                _metas.Add(new MetaSimples(
                    Meta.Decodificar(partes[1]),
                    Meta.Decodificar(partes[2]),
                    int.Parse(partes[3]),
                    bool.Parse(partes[4])
                ));
            }
            else if (partes[0] == "Eterna")
            {
                _metas.Add(new MetaEterna(
                    Meta.Decodificar(partes[1]),
                    Meta.Decodificar(partes[2]),
                    int.Parse(partes[3])
                ));
            }
            else if (partes[0] == "Lista")
            {
                _metas.Add(new MetaDeListaDeTarefas(
                    Meta.Decodificar(partes[1]),
                    Meta.Decodificar(partes[2]),
                    int.Parse(partes[3]),
                    int.Parse(partes[4]),
                    int.Parse(partes[5]),
                    int.Parse(partes[6])
                ));
            }
        }

        Console.WriteLine("Metas e pontuação carregadas com sucesso!");
    }

    private int LerInteiro(string mensagem)
    {
        int valor;

        while (true)
        {
            Console.Write(mensagem);

            if (int.TryParse(Console.ReadLine(), out valor) && valor >= 0)
            {
                return valor;
            }

            Console.WriteLine("Digite um número inteiro válido.");
        }
    }
}
