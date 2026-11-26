using System;
using System.Collections.Generic;
using System.Threading;

public class Atividade
{
    protected string _nome;
    protected string _descricao;
    protected int _duracao;

    public Atividade()
    {
        _nome = "";
        _descricao = "";
        _duracao = 0;
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();
        
        Console.WriteLine($"==== Bem-vindo à atividade de {_nome}. ====");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red; // Muda a letra para vermelho
        Console.WriteLine(_descricao);
        Console.WriteLine();
        Console.ResetColor(); // Volta a cor do texto ao padrão do terminal
        Console.Write("Quantos segundos você gostaria que durasse esta sessão? ");
        _duracao = int.Parse(Console.ReadLine());

        Console.Clear();
        Console.WriteLine("Prepare-se...");
        ExibirProgresso(5);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Muito bem!!");
        ExibirProgresso(3);
        Console.WriteLine($"Você concluiu mais {_duracao} segundos da atividade de {_nome}.");
        ExibirProgresso(5);
    }

    public void ExibirProgresso(int segundos)
    {
        List<string> animacao = new List<string> { "|", "/", "-", "\\" };
        DateTime fim = DateTime.Now.AddSeconds(segundos);
        int i = 0;

        while (DateTime.Now < fim)
        {
            Console.Write(animacao[i]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i = (i + 1) % animacao.Count;
        }
    }

    public void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}
