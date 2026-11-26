using System;
using System.Collections.Generic;

public class AtividadeDeListagem : Atividade
{
    private int _contador;
    private List<string> _perguntas;

    public AtividadeDeListagem()
    {
        _nome = "Listagem";
        _descricao = "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo você listar o máximo de coisas que puder em uma determinada área.";
        _contador = 0;

        _perguntas = new List<string>
        {
            "Quem são as pessoas que você aprecia?",
            "Quais são seus pontos fortes pessoais?",
            "Quem são as pessoas que você ajudou esta semana?",
            "Quando você sentiu paz ou inspiração neste mês?",
            "Quem são alguns de seus heróis pessoais?"
        };
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine();
        Console.WriteLine("Liste o máximo de respostas que puder para a seguinte pergunta:");
        ObterPerguntaAleatoria();
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.WriteLine();

        List<string> respostas = ObterListaDoUsuario();
        _contador = respostas.Count;

        Console.WriteLine($"Você listou {_contador} itens!");

        ExibirMensagemFinal();
    }

    // No diagrama é ': void', então este método sorteia e já imprime na tela
    public void ObterPerguntaAleatoria()
    {
        Random random = new Random();
        int indice = random.Next(_perguntas.Count);
        Console.WriteLine($" --- {_perguntas[indice]} --- ");
    }

    // No diagrama é ': List<string>', então retorna a lista digitada
    public List<string> ObterListaDoUsuario()
    {
        List<string> lista = new List<string>();
        DateTime fim = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < fim)
        {
            Console.Write("> ");
            string entrada = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entrada))
            {
                lista.Add(entrada);
            }
        }

        return lista;
    }
}
