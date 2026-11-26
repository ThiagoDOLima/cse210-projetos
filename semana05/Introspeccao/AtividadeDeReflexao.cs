using System;
using System.Collections.Generic;

public class AtividadeDeReflexao : Atividade
{
    private List<string> _reflexoes;
    private List<string> _perguntas;

    public AtividadeDeReflexao()
    {
        _nome = "Reflexão";
        _descricao = "Esta atividade ajudará você a refletir sobre momentos da sua vida em que demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que tem.";

        _reflexoes = new List<string>
        {
            "Pense em uma ocasião em que você defendeu alguém.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém que precisava.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };

        _perguntas = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já havia feito algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando tudo terminou?",
            "O que você aprendeu sobre si mesmo com essa experiência?"
        };
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        ExibirReflexoes();
        ExibirPerguntas();

        ExibirMensagemFinal();
    }

    // No diagrama retorna ': string'
    public string ObterReflexoesAleatorias()
    {
        Random random = new Random();
        int indice = random.Next(_reflexoes.Count);
        return _reflexoes[indice];
    }

    // No diagrama retorna ': string'
    public string ObterPerguntasAleatorias()
    {
        Random random = new Random();
        int indice = random.Next(_perguntas.Count);
        return _perguntas[indice];
    }

    // No diagrama é ': void'
    public void ExibirReflexoes()
    {
        Console.WriteLine();
        Console.WriteLine("Considere a seguinte situação:");
        Console.WriteLine();
        Console.WriteLine($" --- {ObterReflexoesAleatorias()} --- ");
        Console.WriteLine();
        Console.WriteLine("Quando tiver algo em mente, pressione Enter para continuar.");
        Console.ReadLine();
    }

    // No diagrama é ': void'
    public void ExibirPerguntas()
    {
        Console.WriteLine("Agora pondere sobre cada uma das seguintes perguntas relacionadas a essa experiência.");
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.Clear();

        DateTime fim = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < fim)
        {
            Console.Write($"> {ObterPerguntasAleatorias()} ");
            ExibirProgresso(10);
            Console.WriteLine();
        }
    }
}
