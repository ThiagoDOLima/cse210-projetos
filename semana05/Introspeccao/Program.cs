using System;

class Program
{
    static void Main(string[] args)
    {
        string opcao = "";

        while (opcao != "4")
        {
            Console.Clear();
            Console.WriteLine("++++ Menu de Opções: ++++");
            Console.WriteLine("1. Iniciar a atividade de respiração");
            Console.WriteLine("2. Iniciar a atividade de reflexão");
            Console.WriteLine("3. Iniciar a atividade de listagem");
            Console.WriteLine("4. Sair");

            Console.Write("Selecione uma das opções do menu: ");
            opcao = Console.ReadLine() ?? "";

            switch (opcao)
            {
                case "1":
                    AtividadeDeRespiracao respiracao = new AtividadeDeRespiracao();
                    respiracao.Executar();
                    break;

                case "2":
                    AtividadeDeReflexao reflexao = new AtividadeDeReflexao();
                    reflexao.Executar();
                    break;

                case "3":
                    AtividadeDeListagem listagem = new AtividadeDeListagem();
                    listagem.Executar();
                    break;

                case "4":
                    Console.WriteLine("Obrigado por utilizar o programa!");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    Thread.Sleep(1500); // Pausa rápida para o usuário ler o aviso antes de limpar a tela
                    break;
            }
        }
    }
}
